using System;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.CombatMessage;
using UnrealEngine;

public class CharacterDivingComponent : EntityComponent, IMoveDebugToggle
{
	private const int MIN_DIVING_WATER_DEPTH = 500;

	private const float EXIT_DIVING_WATER_DEPTH_RATIO = 1.2f;

	private const float AUTO_ENTER_DIVING_IMMERSION_RATIO = 1.5f;

	private const float DETECT_FAILED = -1f;

	private const long ENTER_DIVING_BY_INPUT_BUFF_ID = 7000000900L;

	private const long DIVING_STATE_BUFF_ID = 7000000902L;

	private const int ENTER_DIVING_DIVE_DOWN_TIME = 1000;

	private const float DIVE_DOWN_EXIT_IMMERSION_RATIO = 0.6f;

	private const float DROPPING_EXIT_IMMERSION_RATIO = 1f;

	private const float SPLASH_IMMERSION_RATIO = 1f;

	private const string EMERGE_SPLASH_EFFECT_PATH = "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_Swim_ShuiHua.DA_Fx_Group_Swim_ShuiHua";

	private const string EMERGE_SCREEN_EFFECT_PATH = "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_ShuiDi_Screen.DA_Fx_Group_ShuiDi_Screen";

	private const string ENTER_DIVING_SPLASH_EFFECT_PATH = "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_Swim_Boom_Burst.DA_Fx_Group_Swim_Boom_Burst";

	private const int ENTER_DIVING_SPLASH_MAX_DEPTH = 500;

	private const string ENTER_DIVING_FORCE_FEEDBACK_PATH = "/Game/Aki/Character/BaseCharacter/Data/MovementSettings/Diving/NCS_Diving_Enter.NCS_Diving_Enter_C";

	private const string EMERGE_FORCE_FEEDBACK_PATH = "/Game/Aki/Character/BaseCharacter/Data/MovementSettings/Diving/NCS_Diving_Exit.NCS_Diving_Exit_C";

	private const string ENTER_DIVING_FAIL_TIP_TEXT_ID = "Flying_Tip_002";

	protected CharacterActorComponent? ActorComp;

	protected CharacterMoveComponent? MoveComponent;

	protected CharacterInputComponent? InputComponent;

	private UKuroCustomMovementDiving? DivingExtension;

	private float DiveDownTimeLeft;

	private bool DropEnterDivingTipShown;

	private int WaterDetectFrame = -1;

	private FVectorDouble WaterDetectLocation = FVectorDouble.ZeroVector;

	private double CachedWaterSurfaceDeltaZ;

	private float CachedWaterDepthRatio = -1f;

	private float CachedImmersionRatio = -1f;

	private float LastImmersionRatio = -1f;

	private FTransformDouble SplashTransform = new FTransformDouble();

	private UClass? EnterDivingForceFeedbackClass;

	private UClass? EmergeForceFeedbackClass;

	private static readonly int AllowDivingTagId = GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.准用潜水"];

	private static readonly int DisableDivingTagId = GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.禁用潜水"];

	private int? DisableTagHandle;

	private static readonly int ForceDivingTagId = GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.强制潜水"];

	private static readonly int SwimToDivingTagId = GameplayTagDefine.EGameplayTagId["行为状态.动作状态.正常潜水.游泳切潜水"];

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpDirection = Vector.Create(0.0, 0.0, 0.0);

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpDirection2 = Vector.Create(0.0, 0.0, 0.0);

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterActorComponent>();
		MoveComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterMoveComponent>();
		InputComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterInputComponent>();
		CharacterMoveComponent? moveComponent = MoveComponent;
		object obj;
		if (moveComponent == null)
		{
			obj = null;
		}
		else
		{
			UCharacterMovementComponent? characterMovement = moveComponent.CharacterMovement;
			obj = ((characterMovement != null) ? characterMovement.KuroRegisterCustomMovementExtension((byte)18, TSubclassOf<UKuroCustomMovementExtension>.op_Implicit(UKuroCustomMovementDiving.StaticClass()), false) : null);
		}
		DivingExtension = (UKuroCustomMovementDiving?)((obj is UKuroCustomMovementDiving) ? obj : null);
		DivingExtension.bIgnoreRootMotion = true;
		MoveComponent?.RegisterDebugToggle(this);
		EventSystem.Instance.AddWithTarget<int, EMovementMode, EMovementMode, byte, byte>(((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, OnMovementModeChanged);
		EventSystem.Instance.AddWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
		BaseTagComponent component = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		component?.AddTagAddOrRemoveListener(AllowDivingTagId, OnDivingPermissionTagChanged);
		component?.AddTagAddOrRemoveListener(DisableDivingTagId, OnDivingPermissionTagChanged);
		RefreshDisableByTag();
		component?.AddTagAddOrRemoveListener(ForceDivingTagId, OnForceDivingTagChanged);
		if (component != null && component.HasTag(ForceDivingTagId))
		{
			TryEnterDivingInternal();
		}
		return true;
	}

	protected override bool OnEnd()
	{
		MoveComponent?.UnregisterDebugToggle(this);
		EventSystem.Instance.RemoveWithTarget<int, EMovementMode, EMovementMode, byte, byte>(((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, OnMovementModeChanged);
		EventSystem.Instance.RemoveWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
		BaseTagComponent component = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		component?.RemoveTagAddOrRemoveListener(AllowDivingTagId, OnDivingPermissionTagChanged);
		component?.RemoveTagAddOrRemoveListener(DisableDivingTagId, OnDivingPermissionTagChanged);
		component?.RemoveTagAddOrRemoveListener(ForceDivingTagId, OnForceDivingTagChanged);
		if (DisableTagHandle.HasValue)
		{
			((EntityComponent)this).Enable(DisableTagHandle, "[CharacterDivingComponent]组件结束");
			DisableTagHandle = null;
		}
		EndDiveDown();
		DropEnterDivingTipShown = false;
		ActorComp = null;
		MoveComponent = null;
		InputComponent = null;
		return true;
	}

	public void SetMoveDebug(bool debugLog, bool debugDraw)
	{
		UKuroCustomMovementDiving? divingExtension = DivingExtension;
		if (divingExtension != null && ((UnrealObject)divingExtension).IsValid())
		{
			DivingExtension.bDebugLog = debugLog;
			DivingExtension.bDebugDraw = debugDraw;
		}
	}

	protected override void OnActivate()
	{
		CharacterConfigComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterConfigComponent>();
		if (component != null && DivingExtension != null)
		{
			string customMovementDataTablePath = CharacterConfigComponent.GetCustomMovementDataTablePath(MoveComponent, (EKuroCustomMovementMode)18);
			if (string.IsNullOrEmpty(customMovementDataTablePath))
			{
				Log.Instance.Warn((ELogModule)85, (ELogAuthor)6, "[CharacterDivingComponent] CustomMovmentDataTable 无效，仅初始化 ConfigHelper", default(ReadOnlySpan<(string, object)>));
			}
			component.RegisterConfig(DivingExtension.DivingConfigHelper, (UObject?)(object)DivingExtension, customMovementDataTablePath);
		}
	}

	private bool CheckEnterDivingByDropInput()
	{
		CharacterInputComponent? inputComponent = InputComponent;
		if (inputComponent == null || !inputComponent.IsDropPressing)
		{
			DropEnterDivingTipShown = false;
			return false;
		}
		BaseUnifiedStateComponent component = ((EntityComponent)this).Entity.GetComponent<BaseUnifiedStateComponent>();
		if (component == null || component.PositionState != ECharPositionState.Water)
		{
			return false;
		}
		if (!IsForceDiving() && !IsWaterEnoughToDive())
		{
			ShowEnterDivingFailTip();
			return false;
		}
		if (!TryEnterDivingInternal())
		{
			ShowEnterDivingFailTip();
			return false;
		}
		AddDivingBuff(7000000900L, "[CharacterDivingComponent]玩家主动进入潜水");
		return true;
	}

	private void ShowEnterDivingFailTip()
	{
		if (!DropEnterDivingTipShown)
		{
			DropEnterDivingTipShown = true;
			ScrollingTipsController.Instance.ShowTipsByTextId("Flying_Tip_002");
		}
	}

	private void AddDivingBuff(long buffId, string reason)
	{
		BaseBuffComponent component = ((EntityComponent)this).Entity.GetComponent<BaseBuffComponent>();
		component?.AddBuff(buffId, new AddBuffParam
		{
			InstigatorId = component.CreatureDataId,
			Reason = reason
		});
	}

	private void RemoveDivingBuff(long buffId, string reason)
	{
		((EntityComponent)this).Entity.GetComponent<BaseBuffComponent>()?.RemoveBuff(buffId, -1, reason, CombatMessageModel.Instance.GenMessageId());
	}

	private void OnMovementModeChanged(int charId, EMovementMode prevMovementMode, EMovementMode newMovementMode, byte prevCustomMode, byte newCustomMode)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		NotifyUnderwaterStateChanged();
		bool flag = (int)prevMovementMode == 6 && prevCustomMode == 18;
		bool flag2 = (int)newMovementMode == 6 && newCustomMode == 18;
		if (flag2 != flag)
		{
			if (flag2)
			{
				OnEnterDiving();
			}
			else
			{
				RemoveDivingBuff(7000000902L, "[CharacterDivingComponent]脱离潜水");
			}
		}
	}

	private void OnEnterDiving()
	{
		AddDivingBuff(7000000902L, "[CharacterDivingComponent]切入潜水");
		((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>()?.StopAllSkills("CharacterDivingComponent.OnEnterDiving");
	}

	private void OnStateInherit(Entity oldEntity, bool notInheritMoveAndAnim)
	{
		if (!notInheritMoveAndAnim && ((ObjectBase)oldEntity).Valid && DivingExtension != null)
		{
			UKuroCustomMovementDiving val = oldEntity.GetComponent<CharacterDivingComponent>()?.DivingExtension;
			if (val != null && ((UnrealObject)val).IsValid())
			{
				DivingExtension.SetPitch(val.GetCurrentPitch(), val.GetTargetPitchFirst());
				DivingExtension.SetOffsetYawFirst(val.GetOffsetYawFirst());
			}
		}
	}

	protected bool TryEnterDivingInternal(bool setDiveDownTime = true)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null || !actorComp.IsMoveAutonomousProxy)
		{
			return false;
		}
		if (IsDisabledByTag())
		{
			return false;
		}
		BaseTagComponent component = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		if (component != null && component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.正常潜水"]))
		{
			return false;
		}
		if (!IsForceDiving())
		{
			RefreshWaterDetect();
			if (!IsWaterEnoughToDive())
			{
				return false;
			}
		}
		Log.Instance.Info((ELogModule)85, (ELogAuthor)6, "[CharacterDivingComponent] 进入潜水", default(ReadOnlySpan<(string, object)>));
		ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)6,
			CustomMode = 18,
			Context = "[CharacterDivingComponent.TryEnterDivingInternal]"
		});
		ClearUpwardVelocity();
		if (setDiveDownTime)
		{
			DiveDownTimeLeft = 1000f;
			component?.AddTag(SwimToDivingTagId);
		}
		return true;
	}

	private void ClearUpwardVelocity()
	{
		if (ActorComp != null && !(GravityUtils.Instance.GetZnInGravityForActor(ActorComp, ActorComp.ActorVelocityProxy) <= 0.0))
		{
			Vector tmpDirection = TmpDirection2;
			tmpDirection.DeepCopy(ActorComp.ActorVelocityProxy);
			GravityUtils.Instance.SetZnInGravityForActor(ActorComp, tmpDirection, 0.0);
			ActorComp.SetActorVelocity(tmpDirection);
		}
	}

	private bool IsWaterEnoughToDive()
	{
		if (CachedWaterDepthRatio < 0f)
		{
			return false;
		}
		float num = ActorComp?.DefaultHalfHeight ?? 0f;
		if (CachedWaterDepthRatio * num * 2f < 500f)
		{
			return false;
		}
		return CachedImmersionRatio >= 0.6f;
	}

	private void RefreshWaterDetect()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble point = ActorComp?.ActorLocation ?? FVectorDouble.ZeroVector;
		if (WaterDetectFrame != Time.Instance.Frame || !(WaterDetectLocation == point))
		{
			WaterDetectFrame = Time.Instance.Frame;
			WaterDetectLocation = point;
			CachedWaterSurfaceDeltaZ = 0.0;
			CachedWaterDepthRatio = -1f;
			CachedImmersionRatio = -1f;
			float num = ActorComp?.DefaultHalfHeight ?? 0f;
			if (!(num <= 0f) && WaterUtils.TryGetWaterSurfaceAndBottomDeltaZ(in point, out var surfaceDeltaZ, out var bottomDeltaZ, out var _))
			{
				float num2 = num * 2f;
				CachedWaterSurfaceDeltaZ = surfaceDeltaZ;
				CachedWaterDepthRatio = (float)((surfaceDeltaZ - bottomDeltaZ) / (double)num2);
				CachedImmersionRatio = (float)((surfaceDeltaZ + (double)num) / (double)num2);
			}
		}
	}

	private void CheckImmersionSplash()
	{
		float lastImmersionRatio = LastImmersionRatio;
		LastImmersionRatio = CachedImmersionRatio;
		if (lastImmersionRatio < 0f || CachedImmersionRatio < 0f)
		{
			return;
		}
		bool flag = lastImmersionRatio >= 1f;
		bool flag2 = CachedImmersionRatio >= 1f;
		if (flag != flag2)
		{
			if (flag2)
			{
				PlayEnterDivingSplash();
				PlayWaterForceFeedback("/Game/Aki/Character/BaseCharacter/Data/MovementSettings/Diving/NCS_Diving_Enter.NCS_Diving_Enter_C", ref EnterDivingForceFeedbackClass);
			}
			else
			{
				PlayEmergeSplash();
				PlayWaterForceFeedback("/Game/Aki/Character/BaseCharacter/Data/MovementSettings/Diving/NCS_Diving_Exit.NCS_Diving_Exit_C", ref EmergeForceFeedbackClass);
			}
		}
	}

	private void PlayWaterForceFeedback(string path, ref UClass? cache)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsInGamepad())
		{
			if (cache == null)
			{
				cache = ResourceSystem.Instance.Load<UClass>(path, "js_undefined");
			}
			if (cache == null)
			{
				Log.Instance.Warn((ELogModule)85, (ELogAuthor)6, "[CharacterDivingComponent] 加载出入水手柄震动资产失败", new ReadOnlySpan<(string, object)>(("path", (object)path)));
			}
			else
			{
				CameraController.Instance.PlayForceFeedbackFromCameraShake(TSubclassOf<UCameraShakeBase>.op_Implicit(cache));
			}
		}
	}

	private void PlayEmergeSplash()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble actorLocation = ActorComp.ActorLocation;
		ref FTransformDouble splashTransform = ref SplashTransform;
		FVectorDouble val = new FVectorDouble(actorLocation.X, actorLocation.Y, WaterDetectLocation.Z + CachedWaterSurfaceDeltaZ);
		splashTransform.SetLocation(ref val);
		EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)GlobalData.World, new Nullable(SplashTransform), "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_Swim_ShuiHua.DA_Fx_Group_Swim_ShuiHua", "[CharacterDivingComponent.PlayEmergeSplash]", new EffectContext(null, (UObject?)(object)ActorComp.Actor));
		EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)GlobalData.World, new Nullable(SplashTransform), "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_ShuiDi_Screen.DA_Fx_Group_ShuiDi_Screen", "[CharacterDivingComponent.PlayEmergeSplash(Screen)]", new EffectContext(null, (UObject?)(object)ActorComp.Actor));
	}

	private void PlayEnterDivingSplash()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble actorLocation = ActorComp.ActorLocation;
		if (!(CachedWaterSurfaceDeltaZ > 500.0))
		{
			ref FTransformDouble splashTransform = ref SplashTransform;
			FVectorDouble val = new FVectorDouble(actorLocation.X, actorLocation.Y, WaterDetectLocation.Z + CachedWaterSurfaceDeltaZ);
			splashTransform.SetLocation(ref val);
			EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)GlobalData.World, new Nullable(SplashTransform), "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_Swim_Boom_Burst.DA_Fx_Group_Swim_Boom_Burst", "[CharacterDivingComponent.PlayEnterDivingSplash]", new EffectContext(null, (UObject?)(object)ActorComp.Actor));
		}
	}

	public void ExitDiving()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)85, (ELogAuthor)6, "[CharacterDivingComponent] 退出潜水，切回游泳", default(ReadOnlySpan<(string, object)>));
		EndDiveDown();
		ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)6,
			CustomMode = 1,
			Context = "[CharacterDivingComponent.ExitDiving]"
		});
	}

	private void EndDiveDown()
	{
		DiveDownTimeLeft = 0f;
		((EntityComponent)this).Entity.GetComponent<BaseTagComponent>()?.RemoveTag(SwimToDivingTagId);
	}

	private void OnDivingPermissionTagChanged(int tagId, bool tagExist)
	{
		RefreshDisableByTag();
	}

	private void RefreshDisableByTag()
	{
		BaseTagComponent component = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		if (component == null || !component.HasTag(AllowDivingTagId) || component.HasTag(DisableDivingTagId))
		{
			if (IsDivingMode())
			{
				ExitDiving();
			}
			if (!DisableTagHandle.HasValue)
			{
				DisableTagHandle = ((EntityComponent)this).Disable("[CharacterDivingComponent]不满足潜水准入Tag条件");
			}
		}
		else if (DisableTagHandle.HasValue)
		{
			((EntityComponent)this).Enable(DisableTagHandle, "[CharacterDivingComponent]已满足潜水准入Tag条件");
			DisableTagHandle = null;
		}
	}

	private void OnForceDivingTagChanged(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			TryEnterDivingInternal();
		}
	}

	private bool IsForceDiving()
	{
		return ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>()?.HasTag(ForceDivingTagId) ?? false;
	}

	private bool IsDisabledByTag()
	{
		return DisableTagHandle.HasValue;
	}

	protected override void OnTick(float deltaTime)
	{
		if (!IsDivingMode())
		{
			CharacterActorComponent? actorComp = ActorComp;
			if (actorComp != null && actorComp.IsMoveAutonomousProxy)
			{
				RefreshWaterDetect();
				CheckImmersionSplash();
				if (!CheckEnterDivingByDropInput())
				{
					CheckAutoEnterDiving();
				}
			}
			return;
		}
		if (DiveDownTimeLeft > 0f)
		{
			DiveDownTimeLeft -= deltaTime;
			if (DiveDownTimeLeft <= 0f)
			{
				EndDiveDown();
			}
		}
		if (!IsForceDiving())
		{
			RefreshWaterDetect();
			CheckImmersionSplash();
			if (CheckExitByWaterDepth())
			{
				return;
			}
		}
		RefreshInput();
	}

	private void CheckAutoEnterDiving()
	{
		if (!(CachedImmersionRatio < 1.5f))
		{
			Log.Instance.Info((ELogModule)85, (ELogAuthor)6, "[CharacterDivingComponent] 浸没过深，自动进入潜水", new ReadOnlySpan<(string, object)>(("当前浸没比值：", (object)CachedImmersionRatio)));
			TryEnterDivingInternal(setDiveDownTime: false);
		}
	}

	private bool CheckExitByWaterDepth()
	{
		float num;
		if (DiveDownTimeLeft > 0f)
		{
			num = 0.6f;
		}
		else
		{
			num = (InputComponent.IsDropPressing ? 1f : 1.2f);
		}
		if (CachedImmersionRatio >= num)
		{
			return false;
		}
		ExitDiving();
		return true;
	}

	private void RefreshInput()
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		if (DivingExtension == null)
		{
			return;
		}
		Vector tmpDirection = TmpDirection;
		tmpDirection.DeepCopy(ActorComp.InputDirectProxy);
		double num = 0.0;
		if (DiveDownTimeLeft > 0f)
		{
			num = -1.0;
		}
		else
		{
			if (InputComponent.IsJumpPressing)
			{
				num++;
			}
			if (InputComponent.IsDropPressing)
			{
				num--;
			}
		}
		FVector val;
		FQuat val2;
		if (num == 0.0)
		{
			UKuroCustomMovementDiving? divingExtension = DivingExtension;
			val = tmpDirection.ToUeVectorOld();
			divingExtension.SetDirectionInput(ref val);
			UKuroCustomMovementDiving? divingExtension2 = DivingExtension;
			val2 = ActorComp.InputQuatProxy.ToUeQuat();
			divingExtension2.SetFacingInput(ref val2);
			return;
		}
		GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, tmpDirection);
		double num2 = Math.Max(tmpDirection.Size(), Math.Abs(num));
		float num3 = 1f;
		if (num > 0.0)
		{
			num3 = DivingExtension.AscendInputMultiplier;
		}
		else if (num < 0.0)
		{
			num3 = DivingExtension.DescendInputMultiplier;
		}
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, tmpDirection, num * (double)num3);
		if (tmpDirection.Normalize(9.99999993922529E-09))
		{
			tmpDirection.MultiplyEqual(num2);
		}
		UKuroCustomMovementDiving? divingExtension3 = DivingExtension;
		val = tmpDirection.ToUeVectorOld();
		divingExtension3.SetDirectionInput(ref val);
		UKuroCustomMovementDiving? divingExtension4 = DivingExtension;
		val2 = ActorComp.InputQuatProxy.ToUeQuat();
		divingExtension4.SetFacingInput(ref val2);
	}

	public bool IsDivingMode()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		UCharacterMovementComponent val = MoveComponent?.CharacterMovement;
		if (val == null)
		{
			return false;
		}
		if (val.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6))
		{
			return val.CustomMovementMode == 18;
		}
		return false;
	}

	public FVector GetDivingInput()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		UKuroCustomMovementDiving? divingExtension = DivingExtension;
		if (divingExtension == null)
		{
			return FVector.ZeroVector;
		}
		return divingExtension.GetDirectionInput();
	}

	internal bool TryGetUnderwaterState(out bool underwater)
	{
		if (MoveComponent?.CharacterMovement == null)
		{
			underwater = false;
			return false;
		}
		underwater = IsDivingMode();
		return true;
	}

	private void NotifyUnderwaterStateChanged()
	{
		if (TryGetUnderwaterState(out var underwater))
		{
			((EntityComponent)this).Entity.GetComponent<BaseAudioComponent>()?.OnUnderwaterStateChanged(underwater);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterDivingComponent characterDivingComponent = (CharacterDivingComponent)(object)componentTemplate;
		if (characterDivingComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterDivingComponent.MoveComponent == null)
		{
			MoveComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComponent), "MoveComponent"))
		{
			return false;
		}
		if (characterDivingComponent.InputComponent == null)
		{
			InputComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputComponent), "InputComponent"))
		{
			return false;
		}
		if (characterDivingComponent.DivingExtension == null)
		{
			DivingExtension = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DivingExtension), "DivingExtension"))
		{
			return false;
		}
		DiveDownTimeLeft = characterDivingComponent.DiveDownTimeLeft;
		DropEnterDivingTipShown = characterDivingComponent.DropEnterDivingTipShown;
		WaterDetectFrame = characterDivingComponent.WaterDetectFrame;
		WaterDetectLocation = characterDivingComponent.WaterDetectLocation;
		CachedWaterSurfaceDeltaZ = characterDivingComponent.CachedWaterSurfaceDeltaZ;
		CachedWaterDepthRatio = characterDivingComponent.CachedWaterDepthRatio;
		CachedImmersionRatio = characterDivingComponent.CachedImmersionRatio;
		LastImmersionRatio = characterDivingComponent.LastImmersionRatio;
		SplashTransform = characterDivingComponent.SplashTransform;
		if (characterDivingComponent.EnterDivingForceFeedbackClass == null)
		{
			EnterDivingForceFeedbackClass = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EnterDivingForceFeedbackClass), "EnterDivingForceFeedbackClass"))
		{
			return false;
		}
		if (characterDivingComponent.EmergeForceFeedbackClass == null)
		{
			EmergeForceFeedbackClass = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EmergeForceFeedbackClass), "EmergeForceFeedbackClass"))
		{
			return false;
		}
		DisableTagHandle = characterDivingComponent.DisableTagHandle;
		return true;
	}

	public CharacterDivingComponent()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
	}
}
