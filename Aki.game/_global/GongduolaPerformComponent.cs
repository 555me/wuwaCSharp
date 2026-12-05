using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Data.Level.Vehicle;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.LevelGamePlay.Common;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GongduolaPerformComponent : VehiclePerformComponent
{
	private const float IMPACT_ANIM_TIME = 1000f;

	private const float BORN_FIX_DOWN_WATER_DETECT_DIST = 200f;

	private const float BORN_FIX_UP_WATER_DETECT_DIST = 200f;

	private const string UP_WATERMOVE_MONTAGE_PATH = "/Game/Aki/Character/NPC/AlienNPC/Level_B/SB1Gongduola3/BaseAnim/AM_Waterfall.AM_Waterfall";

	private const string DOWN_WATERMOVE_MONTAGE_PATH = "/Game/Aki/Character/NPC/AlienNPC/Level_B/SB1Gongduola3/BaseAnim/AM_Waterfall_Down.AM_Waterfall_Down";

	private const string DYNAMIC_GRAVITY_WATERMOVE_MONTAGE_PATH = "/Game/Aki/Character/NPC/AlienNPC/Level_B/SB1Gongduola3/BaseAnim/AM_Waterfall_GravityFlip.AM_Waterfall_GravityFlip";

	private const string PROFILE_DETECT_WATER = "VehiclePerformComponent_SimpleWaterTrace";

	protected UeVehicleMovementTickManageComponent? UeMovementMgr;

	public TimerHandle? ImpactTimerHandle;

	public bool IsSprint;

	public bool IsInSprintStartAction;

	public bool IsEnterSprint;

	public float SprintStopSpeedSquared;

	public float SprintCd;

	public int SprintUsableCount;

	protected bool IsForbidInputSprint;

	protected bool SkipUsableChange;

	protected float SprintEclapseTime;

	protected float SprintDuration;

	protected bool CanForceInput = true;

	protected List<float> SprintCdArray = new List<float>();

	protected ITagTask? EnterSprintTagListenTask;

	public bool IsWaterfallMove;

	public int WaterfallSplineId;

	public Vector WaterfallDirect = Vector.Create();

	public Vector WaterfallGravity = Vector.Create();

	public bool IsWaterfallDynamicGravity;

	public bool IsWaterfallHide;

	protected bool IsWaterfallMoveDown;

	protected UAnimMontage? UpWaterfallMontage;

	protected UAnimMontage? DownWaterfallMontage;

	protected UAnimMontage? DynamicGravityWaterfallMontage;

	protected int WaterfallUiDisableHandle;

	protected UTraceSphereElement? WaterTrace;

	protected int UeMovementDisableHandle;

	public float CollisionStrength;

	public float CollisionDirection;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedPostActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedAfterTickInternal => true;

	protected override bool OnStart()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		if (!base.OnStart())
		{
			return false;
		}
		UeMovementMgr = ((EntityComponent)this).Entity.GetComponent<UeVehicleMovementTickManageComponent>();
		if ((int)VehicleType == 1)
		{
			CanBeenManipulated = false;
			UeVehicleMovementTickManageComponent? ueMovementMgr = UeMovementMgr;
			if (ueMovementMgr != null)
			{
				((EntityComponent)ueMovementMgr).Disable("城区贡多拉默认关闭移动组件");
			}
		}
		EnterSprintTagListenTask = TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["载具.贡多拉.移动.冲刺.开始动作"], EnterSprintTagListenTaskCallback);
		InitWaterfallMoveMontage();
		InitWaterTraceElement();
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.TeleportChangeLocation, OnTeleport);
		return true;
	}

	protected override void OnActivate()
	{
		((AKuroBaseVehicle)ActorComp.Actor).VehicleMovementComponent.SetMovementMode((EKuroVehicleMovementMode)2, (byte)0);
		FixBornLocation(null, "贡多拉出生位置修正");
		LastActorRotation.DeepCopy(ActorComp.ActorRotationProxy);
		base.OnActivate();
	}

	protected override void OnTick(float delta)
	{
		base.OnTick(delta);
		UpdateSprintState(delta);
		UpdateSprintCoolDown(delta);
	}

	protected override bool OnEnd()
	{
		RemoveVehicleTagListeners();
		if (EnterSprintTagListenTask != null)
		{
			EnterSprintTagListenTask.EndTask();
		}
		EnterSprintTagListenTask = null;
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.TeleportChangeLocation, OnTeleport);
		return base.OnEnd();
	}

	protected override bool InitVehicleConfig()
	{
		BP_VehicleConfig_C bP_VehicleConfig_C = LoadVehicleConfigAsset();
		if (bP_VehicleConfig_C == null || !((UnrealObject)bP_VehicleConfig_C).IsValid())
		{
			return false;
		}
		Config = new GongduolaConfig(((EntityComponent)this).Entity, bP_VehicleConfig_C as BP_GongduolaConfig_C);
		ConfigInternal = Config.DeepCopy();
		return Config.Init();
	}

	public override void RefreshMoveConfigFromVehicleConfig()
	{
		if (!(Config is GongduolaConfig))
		{
			return;
		}
		VehicleActorComponent? actorComp = ActorComp;
		UKuroVehicleMovementComponent val = ((actorComp != null) ? ((AKuroBaseVehicle)actorComp.Actor).VehicleMovementComponent : null);
		if (val != null)
		{
			if (IsSprint)
			{
				((GongduolaConfig)Config).SetSprintStateMoveConfig(val);
			}
			else
			{
				((GongduolaConfig)Config).SetBaseStateMoveConfig(val);
			}
		}
	}

	protected override bool EnterConditionCheck(Entity entity, int seat, bool log = true)
	{
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		if (!base.EnterConditionCheck(entity, seat, log))
		{
			return false;
		}
		if (IsWaterfallMove)
		{
			if (log)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("P_PbDataId", component?.GetPbDataId());
				buffer[1] = ("V_PbDataId", CreatureData?.GetPbDataId());
				buffer[2] = ("Seat", seat);
				instance.Error((ELogModule)243, (ELogAuthor)51, "[EnterConditionCheck] 攀瀑期间无法主动进入载具", (ReadOnlySpan<(string, object)>)buffer);
			}
			return false;
		}
		return true;
	}

	protected override bool LeaveConditionCheck(Entity entity, bool log = true)
	{
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		if (!base.LeaveConditionCheck(entity, log))
		{
			return false;
		}
		BaseTagComponent? tagComp = TagComp;
		if (tagComp != null && tagComp.HasTag(GameplayTagDefine.EGameplayTagId["载具.贡多拉.移动.冲刺.开始动作"]))
		{
			if (log)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("P_PbDataId", component?.GetPbDataId());
				buffer[1] = ("V_PbDataId", CreatureData?.GetPbDataId());
				instance.Error((ELogModule)243, (ELogAuthor)51, "[EnterConditionCheck] 冲刺开始动作期间无法触发离开", (ReadOnlySpan<(string, object)>)buffer);
			}
			return false;
		}
		if (IsWaterfallMove)
		{
			if (log)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("P_PbDataId", component?.GetPbDataId());
				buffer2[1] = ("V_PbDataId", CreatureData?.GetPbDataId());
				instance2.Error((ELogModule)243, (ELogAuthor)51, "[EnterConditionCheck] 攀瀑期间无法主动离开", (ReadOnlySpan<(string, object)>)buffer2);
			}
			return false;
		}
		return true;
	}

	public override bool CheckIfCanLeave()
	{
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj;
		if (baseCharacter == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
			obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		}
		Entity val = (Entity)obj;
		if (val == null)
		{
			return false;
		}
		return LeaveConditionCheck(val, log: false);
	}

	public override bool CheckIfCanSprint()
	{
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj;
		if (baseCharacter == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
			obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		}
		Entity val = (Entity)obj;
		if (val == null)
		{
			return false;
		}
		VehiclePassengerInfo valueOrDefault = PassengerInfoMap.GetValueOrDefault(((ObjectBase)val).Id);
		if (valueOrDefault == null || !valueOrDefault.IsDriver)
		{
			return false;
		}
		BaseTagComponent? tagComp = TagComp;
		if (tagComp != null && tagComp.HasTag(GameplayTagDefine.EGameplayTagId["载具.贡多拉.逻辑.禁止冲刺"]))
		{
			return false;
		}
		if (SprintUsableCount <= 0)
		{
			return false;
		}
		if (IsForbidInputSprint)
		{
			return false;
		}
		return true;
	}

	public override bool CheckIfCanRiderSharing()
	{
		if (GameModeModel.Instance.IsMulti)
		{
			return false;
		}
		BaseTagComponent? tagComp = TagComp;
		if (tagComp != null && tagComp.HasTag(GameplayTagDefine.EGameplayTagId["载具.逻辑.禁止共乘"]))
		{
			return false;
		}
		return base.CheckIfCanRiderSharing();
	}

	public override void AddVehicleTagListeners()
	{
		if (VehicleTagListeners != null)
		{
			return;
		}
		VehicleTagListeners = new List<ITagTask>();
		int[] array = new int[2]
		{
			GameplayTagDefine.EGameplayTagId["载具.贡多拉.移动.冲刺.开始动作"],
			GameplayTagDefine.EGameplayTagId["载具.贡多拉.攀瀑"]
		};
		bool flag = TagComp?.HasAnyTag((IEnumerable<int>)array) ?? false;
		RefreshCanLeaveTag(!flag);
		int[] array2 = array;
		foreach (int value in array2)
		{
			ITagTask tagTask = TagComp?.ListenForTagAddOrRemove(value, OnJumpSkillEnableChanged);
			if (tagTask != null)
			{
				VehicleTagListeners.Add(tagTask);
			}
		}
		array2 = new int[1] { GameplayTagDefine.EGameplayTagId["载具.贡多拉.逻辑.禁止冲刺"] };
		foreach (int value2 in array2)
		{
			ITagTask tagTask2 = TagComp?.ListenForTagAddOrRemove(value2, OnSprintSkillEnableChanged);
			if (tagTask2 != null)
			{
				VehicleTagListeners.Add(tagTask2);
			}
		}
		array2 = new int[1] { GameplayTagDefine.EGameplayTagId["载具.逻辑.禁止共乘"] };
		foreach (int value3 in array2)
		{
			ITagTask tagTask3 = TagComp?.ListenForTagAddOrRemove(value3, OnRiderSharingEnableChanged);
			if (tagTask3 != null)
			{
				VehicleTagListeners.Add(tagTask3);
			}
		}
	}

	public override void RemoveVehicleTagListeners()
	{
		if (VehicleTagListeners == null)
		{
			return;
		}
		foreach (ITagTask vehicleTagListener in VehicleTagListeners)
		{
			vehicleTagListener.EndTask();
		}
		VehicleTagListeners = null;
	}

	private void OnJumpSkillEnableChanged(int tagId, bool tagExist)
	{
		bool flag = CheckIfCanLeave();
		RefreshCanLeaveTag(flag);
		EventSystem.Instance.Emit(EEventName.OnVehicleSkillEnableChanged, flag, EInputAction.跳跃);
	}

	private void RefreshCanLeaveTag(bool canLeave)
	{
		if (canLeave)
		{
			TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["载具.贡多拉.逻辑.弹射可用"]);
		}
		else
		{
			TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["载具.贡多拉.逻辑.弹射可用"]);
		}
	}

	private void OnSprintSkillEnableChanged(int tagId, bool tagExist)
	{
		EventSystem.Instance.Emit(EEventName.OnVehicleSkillEnableChanged, CheckIfCanSprint(), EInputAction.闪避);
	}

	private void OnRiderSharingEnableChanged(int tagId, bool tagExist)
	{
		EventSystem.Instance.Emit(EEventName.OnVehicleSkillEnableChanged, CheckIfCanRiderSharing(), EInputAction.技能1);
	}

	protected override void InitVehicleMovementFeature(IMovementVehicleFeature config)
	{
		CanBeenManipulated = false;
		if (config.MoveSpline.HasValue && config.MoveSpline.Value != 0)
		{
			MoveComp?.MoveAlongPath(new IMoveVehicleConfig
			{
				SplineId = config.MoveSpline.Value,
				StartFromNearest = true
			});
		}
	}

	protected override void OnEnterHitCollision(UPrimitiveComponent? hitComp, AActor? otherActor, UPrimitiveComponent? otherComp, FVector normalImpulse, FHitResult hitResult)
	{
		CalculateImpactStrengthAndDirection(otherActor, otherComp, hitResult);
		BeginCollisionPerform();
	}

	protected void CalculateImpactStrengthAndDirection(AActor? otherActor, UPrimitiveComponent? otherComp, FHitResult hitResult)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Vector tmpVector = TmpVector1;
		Vector tmpVector2 = TmpVector2;
		FVector_NetQuantizeNormal impactNormal = hitResult.ImpactNormal;
		tmpVector.FromUeVector(ref impactNormal);
		tmpVector2.Reset();
		if (otherComp != null)
		{
			FVector componentVelocity = ((USceneComponent)otherComp).GetComponentVelocity();
			tmpVector2.FromUeVector(ref componentVelocity);
		}
		tmpVector2.Subtraction(ActorComp.ActorVelocityProxy, CollisionVelocity);
		Vector tmpVector3 = TmpVector1;
		FVector_NetQuantize impactPoint = hitResult.ImpactPoint;
		tmpVector3.FromUeVector(ref impactPoint);
		Vector tmpVector4 = TmpVector2;
		impactPoint = hitResult.Location;
		tmpVector4.FromUeVector(ref impactPoint);
		TmpVector1.SubtractionEqual(TmpVector2);
		TmpVector1.GetSafeNormal2D(TmpVector2, 9.99999993922529E-09);
		double num = Vector.DotProduct(TmpVector2, ActorComp.ActorForwardProxy);
		double num2 = Vector.DotProduct(CollisionVelocity, ActorComp.ActorForwardProxy);
		double num3 = Vector.DotProduct(TmpVector2, ActorComp.ActorRightProxy);
		double num4 = Vector.DotProduct(CollisionVelocity, ActorComp.ActorRightProxy);
		double num5 = Math.Max((0.0 - num) * num2, 0.0);
		double num6 = Math.Max((0.0 - num3) * num4, 0.0);
		CollisionStrength = (float)(num5 + num6);
		double num7 = Math.Acos(TmpVector2.CosineAngle2D(ActorComp.ActorForwardProxy, 9.999999747378752E-05)) * 57.295780181884766;
		CollisionDirection = (float)num7 * (float)Math.Sign(TmpVector2.DotProduct(ActorComp.ActorRightProxy));
	}

	protected void BeginCollisionPerform(float animTime = 1000f)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		IsBeingImpacted = true;
		MoveComp?.EnableUeMovementTick("载具受到碰撞");
		if (ImpactTimerHandle != null)
		{
			TimerSystem.Instance.Remove(ImpactTimerHandle);
		}
		ImpactTimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			IsBeingImpacted = false;
			CollisionStrength = 0f;
			CollisionDirection = 0f;
			ImpactTimerHandle = null;
		}), animTime, (Stat)null, (string)null, true, 1f);
	}

	public virtual bool TryEnterSprint(bool fromEvent = false)
	{
		BaseTagComponent? tagComp = TagComp;
		if (tagComp != null && tagComp.HasTag(GameplayTagDefine.EGameplayTagId["载具.贡多拉.逻辑.禁止冲刺"]))
		{
			return false;
		}
		if (IsInSprintStartAction)
		{
			return false;
		}
		if (ActorComp.InputDirectProxy.X < 0.0)
		{
			return false;
		}
		if (!fromEvent)
		{
			if (SprintUsableCount <= 0)
			{
				return false;
			}
			if (IsForbidInputSprint)
			{
				return false;
			}
		}
		IsEnterSprint = true;
		SkipUsableChange |= fromEvent;
		return true;
	}

	protected void EnterSprintTagListenTaskCallback(int tagId, bool bTagExists)
	{
		if (bTagExists)
		{
			StartSprint();
		}
		else
		{
			IsInSprintStartAction = false;
		}
	}

	public void StartSprint()
	{
		if (!IsSprint)
		{
			TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["载具.行为状态.动作状态.冲刺"]);
		}
		GongduolaConfig gongduolaConfig = (GongduolaConfig)Config;
		gongduolaConfig.SetSprintStateMoveConfig(((AKuroBaseVehicle)ActorComp.Actor).VehicleMovementComponent);
		IsSprint = true;
		IsInSprintStartAction = true;
		CanForceInput = true;
		SprintDuration = gongduolaConfig.SprintDuration + SprintEclapseTime;
		if (!SkipUsableChange)
		{
			SprintUsableCount--;
			SprintCdArray.Add(0f);
		}
		SkipUsableChange = false;
		TmpVector1.DeepCopy(ActorComp.ActorForwardProxy);
		TmpVector1.MultiplyEqual((double)Math.Max(gongduolaConfig.SprintExceedLimitSpeed, gongduolaConfig.SprintMaxSpeed));
		MoveComp.SetForceSpeed((IVector)(object)TmpVector1);
		UKuroVehicleMovementComponent vehicleMovementComponent = ((AKuroBaseVehicle)ActorComp.Actor).VehicleMovementComponent;
		if (vehicleMovementComponent != null)
		{
			vehicleMovementComponent.IgnoreMoveFriction(gongduolaConfig.SprintExceedLimitDuration * 0.001f);
		}
		EventSystem.Instance.Emit(EEventName.OnVehicleSkillUsableCountChanged, 0, SprintUsableCount);
	}

	public void EndSprint()
	{
		((GongduolaConfig)Config).SetBaseStateMoveConfig(((AKuroBaseVehicle)ActorComp.Actor).VehicleMovementComponent);
		IsSprint = false;
		SprintDuration = 0f;
		SprintEclapseTime = 0f;
		TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["载具.行为状态.动作状态.冲刺"]);
	}

	protected void UpdateSprintState(float deltaTime)
	{
		if (!IsSprint)
		{
			return;
		}
		SprintEclapseTime += deltaTime;
		if (SprintEclapseTime >= SprintDuration)
		{
			EndSprint();
			return;
		}
		GetVehicleVelocity(TmpVector1);
		if (!IsInSprintStartAction && TmpVector1.SizeSquared2D() < (double)SprintStopSpeedSquared)
		{
			EndSprint();
			return;
		}
		GongduolaConfig gongduolaConfig = (GongduolaConfig)Config;
		float num = gongduolaConfig.SprintDuration - SprintDuration + SprintEclapseTime;
		if (CanForceInput && num < gongduolaConfig.SprintForceInputDuration)
		{
			BaseTagComponent? tagComp = TagComp;
			if ((tagComp == null || !tagComp.HasTag(GameplayTagDefine.EGameplayTagId["载具.贡多拉.移动.冲刺.开始冲刺"])) && ActorComp.InputDirectProxy.X < 0.0)
			{
				CanForceInput = false;
				return;
			}
			TmpVector1.Set(1.0, ActorComp.InputDirectProxy.Y, 0.0);
			ActorComp.SetInputDirect((IVector)(object)TmpVector1, clearGravityDirect: false, EInputDirectSpace.Relative);
		}
	}

	protected void UpdateSprintCoolDown(float deltaTime)
	{
		GongduolaConfig gongduolaConfig = (GongduolaConfig)Config;
		if (SprintCd == 0f)
		{
			SprintUsableCount = gongduolaConfig.SprintMaxUsableCount;
		}
		else
		{
			if (SprintCdArray.Count == 0)
			{
				return;
			}
			int i = 0;
			float num = deltaTime;
			for (; i < SprintCdArray.Count; i++)
			{
				if (!(num > 0f))
				{
					break;
				}
				SprintCdArray[i] += num;
				if (SprintCdArray[i] < SprintCd)
				{
					break;
				}
				num -= SprintCd - SprintCdArray[i];
			}
			if (i > 0)
			{
				SprintCdArray.RemoveRange(0, i);
				SprintUsableCount += i;
				SprintUsableCount = MathUtils.Instance.Clamp(SprintUsableCount, 0, gongduolaConfig.SprintMaxUsableCount);
				EventSystem.Instance.Emit(EEventName.OnVehicleSkillUsableCountChanged, 0, SprintUsableCount);
			}
		}
	}

	public bool IsSprintSkillInCd()
	{
		GongduolaConfig gongduolaConfig = (GongduolaConfig)Config;
		return SprintUsableCount != gongduolaConfig.SprintMaxUsableCount;
	}

	public int GetSprintSkillUsableCount()
	{
		return SprintUsableCount;
	}

	public (float, float) GetSprintSkillRemainingCd()
	{
		if (SprintCdArray.Count > 0)
		{
			return ((float)((double)(SprintCd - SprintCdArray[0]) * TimeUtil.Instance.Millisecond), (float)((double)SprintCd * TimeUtil.Instance.Millisecond));
		}
		return (0f, 0f);
	}

	public void SetEnableInputSprint(bool enable)
	{
		if (IsForbidInputSprint == enable)
		{
			IsForbidInputSprint = !enable;
			EventSystem.Instance.Emit(EEventName.OnVehicleSkillEnableChanged, CheckIfCanSprint(), EInputAction.闪避);
		}
	}

	public bool TryEnterWaterfallMove(IWaterfallMoveParams parameters)
	{
		BaseTagComponent? tagComp = TagComp;
		if (tagComp != null && tagComp.HasTag(GameplayTagDefine.EGameplayTagId["载具.贡多拉.逻辑.禁止攀瀑"]))
		{
			return false;
		}
		if (IsWaterfallMove)
		{
			return false;
		}
		SetWaterfallConfig(parameters);
		UAnimMontage? watefallMontage = GetWatefallMontage();
		if (watefallMontage == null || !((UnrealObject)watefallMontage).IsValid())
		{
			ResetWaterfallConfig();
			return false;
		}
		StartWaterfallMove(parameters);
		return true;
	}

	public void StartWaterfallMove(IWaterfallMoveParams parameters)
	{
		IsWaterfallMove = true;
		TagComp.AddTag(GameplayTagDefine.EGameplayTagId["载具.贡多拉.攀瀑"]);
		TagComp.AddTag(GameplayTagDefine.EGameplayTagId["载具.贡多拉.攀瀑.攀瀑一阶段"]);
		AnimComp.Play(GetWatefallMontage(), OnWaterfallMontageEnd);
		MoveComp.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
		((AKuroBaseVehicle)ActorComp.Actor).VehicleMovementComponent.ForbidGravityDirectMove = true;
		((AKuroBaseVehicle)ActorComp.Actor).VehicleMovementComponent.bSafetyDepthCheck = false;
		ActorComp.SetCollisionEnable(enable: false, "贡多拉攀瀑开始");
		WaterfallUiDisableHandle = BattleUiControl.Instance.SetBattleViewInvisible();
		InputDistributeController.Instance.RefreshInputTag();
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnWaterfallMoveBegin);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
		buffer[1] = ("SplineId", parameters.SplineId);
		buffer[2] = ("IsMoveDown", IsWaterfallMoveDown);
		buffer[3] = ("Direct", parameters.Direct);
		instance.Info((ELogModule)243, (ELogAuthor)51, "贡多拉攀瀑开始", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void OnWaterfallMoveBeginEnd()
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected Obj, but got Unknown
		if (IsWaterfallMove)
		{
			TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["载具.贡多拉.攀瀑.攀瀑二阶段"]);
			TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["载具.贡多拉.攀瀑.攀瀑三阶段"]);
			Vector val = (IsWaterfallDynamicGravity ? WaterfallGravity : ActorComp?.ActorGravityDirectProxy);
			((EntityComponent)this).Entity.GetComponent<VehicleGravityComponent>()?.SetGravityDirectForVehicle(0, (IVector)(object)val);
			val.UnaryNegation(TmpVector1);
			MathUtils.Instance.LookRotationUpFirst(WaterfallDirect, TmpVector1, (object)TmpRotator);
			ActorComp.SetActorRotation(TmpRotator.ToUeRotator(), "攀瀑三阶段设置旋转", sweep: false);
			MoveComp.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
			AnimComp.ConsumeRootMotion();
			AnimComp.PlayFromEnd(GetWatefallMontage());
			AnimComp.StartForceDisableAnimOptimization(EForceDisableAnimOptimization.SpecialAction, enableAutoCancel: false);
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				WaterfallHideVehicleAndPassenger(isHide: false, "贡多拉攀瀑出水");
			}), (Stat)null, (string)null);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ActorComp.CreatureData.GetPbDataId());
			buffer[1] = ("SplineId", WaterfallSplineId);
			buffer[2] = ("Passengers", PassengerInfoMap);
			buffer[3] = ("Direct", WaterfallDirect);
			instance.Info((ELogModule)243, (ELogAuthor)51, "贡多拉攀瀑进入三阶段", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void EndWaterfallMove()
	{
		if (IsWaterfallMove)
		{
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnWaterfallMoveEnd);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			buffer[1] = ("SplineId", WaterfallSplineId);
			buffer[2] = ("IsMoveDown", IsWaterfallMoveDown);
			buffer[3] = ("Direct", WaterfallDirect);
			instance.Info((ELogModule)243, (ELogAuthor)51, "贡多拉攀瀑结束", (ReadOnlySpan<(string, object)>)buffer);
			IsWaterfallMove = false;
			IsWaterfallMoveDown = false;
			ResetWaterfallConfig();
			TagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["载具.贡多拉.攀瀑"]);
			AnimComp.RemoveOnMontageEnded(OnWaterfallMontageEnd);
			WaterfallHideVehicleAndPassenger(isHide: false, "贡多拉攀瀑结束保底");
			InputDistributeController.Instance.RefreshInputTag();
			BattleUiControl.Instance.SetBattleViewVisible(WaterfallUiDisableHandle);
			AnimComp.CancelForceDisableAnimOptimization(EForceDisableAnimOptimization.SpecialAction);
			WaterfallUiDisableHandle = 0;
			ActorComp.SetCollisionEnable(enable: true, "贡多拉攀瀑结束");
			((AKuroBaseVehicle)ActorComp.Actor).VehicleMovementComponent.ForbidGravityDirectMove = false;
			((AKuroBaseVehicle)ActorComp.Actor).VehicleMovementComponent.bSafetyDepthCheck = true;
		}
	}

	public void ForceEndWaterfallMove()
	{
		if (!IsWaterfallMove)
		{
			return;
		}
		MoveComp?.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
		AnimComp?.ConsumeRootMotion();
		AnimComp?.RemoveOnMontageEnded(OnWaterfallMontageEnd);
		VehicleAnimationComponent? animComp = AnimComp;
		if (animComp != null)
		{
			UAnimInstance? mainAnimInstance = animComp.MainAnimInstance;
			if (mainAnimInstance != null)
			{
				mainAnimInstance.Montage_Stop(0.1f, GetWatefallMontage());
			}
		}
		MoveComp?.StopMove();
		EndWaterfallMove();
	}

	public void WaterfallHideVehicleAndPassenger(bool isHide, string reason)
	{
		if (IsWaterfallHide == isHide)
		{
			return;
		}
		IsWaterfallHide = isHide;
		CreatureController.Instance.SetActorVisible(((EntityComponent)this).Entity, !isHide, collision: false, movable: true, reason);
		if (IsHidePassenger)
		{
			return;
		}
		foreach (VehiclePassengerInfo value in PassengerInfoMap.Values)
		{
			if (value.PassengerEntity != null)
			{
				CreatureController.Instance.SetActorVisible(value.PassengerEntity, !isHide, !isHide, movable: true, reason);
			}
		}
	}

	protected void OnWaterfallMontageEnd(UAnimMontage? montage, bool bInterrupted)
	{
		if (montage != GetWatefallMontage())
		{
			Log.Instance.Info((ELogModule)243, (ELogAuthor)51, "攀瀑被外部打断，触发保底", default(ReadOnlySpan<(string, object)>));
			EndWaterfallMove();
		}
	}

	public bool CheckIsWaterfallMoveDown(int splineId)
	{
		GameSplineComponent gameSplineComponent = new GameSplineComponent(splineId);
		if (!gameSplineComponent.Initialize())
		{
			return false;
		}
		int numberOfSplinePoints = gameSplineComponent.GetNumberOfSplinePoints();
		Vector worldLocationAtSplinePoint = gameSplineComponent.GetWorldLocationAtSplinePoint(0);
		gameSplineComponent.GetWorldLocationAtSplinePoint(numberOfSplinePoints - 1).Subtraction(worldLocationAtSplinePoint, TmpVector1);
		return GravityUtils.Instance.GetZnInGravityForActor(ActorComp, TmpVector1) < 0.0;
	}

	protected UAnimMontage? GetWatefallMontage()
	{
		if (IsWaterfallDynamicGravity)
		{
			return DynamicGravityWaterfallMontage;
		}
		if (IsWaterfallMoveDown)
		{
			return DownWaterfallMontage;
		}
		return UpWaterfallMontage;
	}

	protected void InitWaterfallMoveMontage()
	{
		ResourceSystem.Instance.LoadAsync<UAnimMontage>("/Game/Aki/Character/NPC/AlienNPC/Level_B/SB1Gongduola3/BaseAnim/AM_Waterfall.AM_Waterfall", (Action<UAnimMontage, string>)((UAnimMontage? asset, string _) =>
		{
			if (asset == null || !((UnrealObject)asset).IsValid())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
				buffer[1] = ("Path", "/Game/Aki/Character/NPC/AlienNPC/Level_B/SB1Gongduola3/BaseAnim/AM_Waterfall.AM_Waterfall");
				instance.Error((ELogModule)243, (ELogAuthor)51, "加载向上攀瀑Montage失败", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				UpWaterfallMontage = asset;
			}
		}), 100, "js_undefined");
		ResourceSystem.Instance.LoadAsync<UAnimMontage>("/Game/Aki/Character/NPC/AlienNPC/Level_B/SB1Gongduola3/BaseAnim/AM_Waterfall_Down.AM_Waterfall_Down", (Action<UAnimMontage, string>)((UAnimMontage? asset, string _) =>
		{
			if (asset == null || !((UnrealObject)asset).IsValid())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
				buffer[1] = ("Path", "/Game/Aki/Character/NPC/AlienNPC/Level_B/SB1Gongduola3/BaseAnim/AM_Waterfall_Down.AM_Waterfall_Down");
				instance.Error((ELogModule)243, (ELogAuthor)51, "加载向下攀瀑Montage失败", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				DownWaterfallMontage = asset;
			}
		}), 100, "js_undefined");
		ResourceSystem.Instance.LoadAsync<UAnimMontage>("/Game/Aki/Character/NPC/AlienNPC/Level_B/SB1Gongduola3/BaseAnim/AM_Waterfall_GravityFlip.AM_Waterfall_GravityFlip", (Action<UAnimMontage, string>)((UAnimMontage? asset, string _) =>
		{
			if (asset == null || !((UnrealObject)asset).IsValid())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
				buffer[1] = ("Path", "/Game/Aki/Character/NPC/AlienNPC/Level_B/SB1Gongduola3/BaseAnim/AM_Waterfall_GravityFlip.AM_Waterfall_GravityFlip");
				instance.Error((ELogModule)243, (ELogAuthor)51, "加载异重力攀瀑Montage失败", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				DynamicGravityWaterfallMontage = asset;
			}
		}), 100, "js_undefined");
	}

	protected void SetWaterfallConfig(IWaterfallMoveParams config)
	{
		WaterfallSplineId = config.SplineId;
		WaterfallDirect.DeepCopy(config.Direct);
		WaterfallGravity.DeepCopy(config.ChangeGravity ?? Vector.ZeroVectorProxy);
		IsWaterfallDynamicGravity = config.ChangeGravity != null;
		IsWaterfallMoveDown = config.ChangeGravity == null && CheckIsWaterfallMoveDown(config.SplineId);
	}

	protected void ResetWaterfallConfig()
	{
		WaterfallSplineId = 0;
		WaterfallDirect.Reset();
		WaterfallGravity.Reset();
		IsWaterfallDynamicGravity = false;
	}

	protected override void LeaveVehiclePerform(VehiclePassengerInfo info)
	{
		base.LeaveVehiclePerform(info);
		if (IsWaterfallHide && info.PassengerEntity != null)
		{
			CreatureController.Instance.SetActorVisible(info.PassengerEntity, visible: true, collision: true, movable: true, "攀瀑过程中离开载具");
		}
	}

	public override void HandlePendingDestroy()
	{
		IsPendingDestroy = true;
		string text = "/Game/Aki/Character/NPC/AlienNPC/Level_B/SB1Gongduola3/BaseAnim/AM_Idle_End.AM_Idle_End";
		ResourceSystem.Instance.LoadAsync<UAnimMontage>(text, (Action<UAnimMontage, string>)((UAnimMontage? asset, string _) =>
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected Obj, but got Unknown
			if (asset == null || !((UnrealObject)asset).IsValid())
			{
				CreatureController.Instance.DelayRemoveEntityFinished(((EntityComponent)this).Entity);
			}
			else
			{
				float num = ((UAnimSequenceBase)asset).SequenceLength * 1000f;
				AnimComp?.PlayOnce(asset);
				TimerSystem.Instance.Delay((TTimerAction)((float num2) =>
				{
					CreatureController.Instance.DelayRemoveEntityFinished(((EntityComponent)this).Entity);
				}), num, (Stat)null, (string)null, true, 1f);
			}
		}), 100, "js_undefined");
	}

	protected override void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		EventSystem.Instance.RemoveWithTarget<ERemoveEntityType, EntityHandle>(EntityHandle, EEventName.RemoveEntity, OnRemoveEntity);
		EntityHandle = null;
		if (IsWaterfallMove)
		{
			EndWaterfallMove();
		}
		foreach (VehiclePassengerInfo value in PassengerInfoMap.Values)
		{
			Entity? passengerEntity = value.PassengerEntity;
			if (passengerEntity != null && ((ObjectBase)passengerEntity).Valid)
			{
				Leave(value.PassengerEntity);
			}
		}
	}

	protected void InitWaterTraceElement()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		WaterTrace = new UTraceSphereElement();
		((UTraceBaseElement)WaterTrace).WorldContextObject = (UObject)(object)ActorComp.Actor;
		WaterTrace.Radius = 1f;
		((UTraceBaseElement)WaterTrace).bIgnoreSelf = true;
		((UTraceBaseElement)WaterTrace).bIsSingle = false;
		((UTraceBaseElement)WaterTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Water);
	}

	protected bool DetectWaterSurface(Vector start, Vector end, Vector outSurfacePos)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)WaterTrace, (IVector)(object)start);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)WaterTrace, (IVector)(object)end);
		if (TraceElementCommon.Instance.SphereTrace(WaterTrace, "VehiclePerformComponent_SimpleWaterTrace") && ((UTraceBaseElement)WaterTrace).HitResult.bBlockingHit)
		{
			int hitCount = ((UTraceBaseElement)WaterTrace).HitResult.GetHitCount();
			for (int i = 0; i < hitCount; i++)
			{
				if (!((double)Math.Abs(((UTraceBaseElement)WaterTrace).HitResult.PenetrationDepthArray.Get(i)) > 0.0001) && ((UTraceBaseElement)WaterTrace).HitResult.Actors.Get(i).IsValid(false, false))
				{
					TraceElementCommon.Instance.GetHitLocation(((UTraceBaseElement)WaterTrace).HitResult, i, (IVector)(object)outSurfacePos);
					return true;
				}
			}
		}
		return false;
	}

	public void GetBuoyancyBalancePosition(Vector waterSurfacePos, Vector output)
	{
		GetNormalizedBuoyancyBalanceOffset(TmpVector3);
		ActorComp.ActorQuatProxy.RotateVector(TmpVector3, TmpVector2);
		waterSurfacePos.Addition(TmpVector2, output);
	}

	public void GetNormalizedBuoyancyBalanceOffset(Vector output)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		float z = ((AKuroBaseVehicle)ActorComp.Actor).VehicleMovementComponent.VehicleShapeBounds.BoxExtent.Z;
		output.Reset();
		output.Z = z - 2f * z * ((AKuroBaseVehicle)ActorComp.Actor).VehicleMovementComponent.BuoyancyBalanceRatio;
		Vector tmpVector = TmpVector2;
		FVector vehicleShapeBoundsOffset = ((AKuroBaseVehicle)ActorComp.Actor).VehicleMovementComponent.VehicleShapeBoundsOffset;
		tmpVector.FromUeVector(ref vehicleShapeBoundsOffset);
		output.SubtractionEqual(TmpVector2);
	}

	public override void FixBornLocation(Vector? target = null, string context = "FixBornLocation")
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp != null)
		{
			Vector tmpVector = TmpVector1;
			FVector vehicleShapeBoundsOffset = ((AKuroBaseVehicle)ActorComp.Actor).VehicleMovementComponent.VehicleShapeBoundsOffset;
			tmpVector.FromUeVector(ref vehicleShapeBoundsOffset);
			Vector tmpVector2 = TmpVector3;
			ActorComp.ActorQuatProxy.RotateVector(tmpVector, tmpVector2);
			tmpVector2.AdditionEqual(target ?? ActorComp.ActorLocationProxy);
			float z = ((AKuroBaseVehicle)ActorComp.Actor).VehicleMovementComponent.VehicleShapeBounds.BoxExtent.Z;
			Vector tmpVector3 = TmpVector1;
			Vector tmpVector4 = TmpVector2;
			tmpVector3.Set(tmpVector2.X, tmpVector2.Y, tmpVector2.Z + (double)z);
			tmpVector4.Set(tmpVector2.X, tmpVector2.Y, tmpVector2.Z - (double)z - 200.0);
			bool flag = DetectWaterSurface(tmpVector3, tmpVector4, TmpVector4);
			if (!flag)
			{
				tmpVector3.Set(tmpVector2.X, tmpVector2.Y, tmpVector2.Z + (double)z + 200.0);
				tmpVector4.Set(tmpVector2.X, tmpVector2.Y, tmpVector2.Z - (double)z);
				flag = DetectWaterSurface(tmpVector3, tmpVector4, TmpVector4);
			}
			if (flag)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray8<(string, object)> buffer = default;
				buffer[0] = ("CreatureDataId", ActorComp.CreatureData.GetCreatureDataId());
				buffer[1] = ("PbDataId", ActorComp.CreatureData.GetPbDataId());
				buffer[2] = ("K2_GetActorLocation", ((AActor)ActorComp.Actor).D_K2_GetActorLocation());
				buffer[3] = ("ActorLocationProxy", tmpVector2);
				buffer[4] = ("InitLocation", ActorComp.CreatureData.GetInitLocation());
				buffer[5] = ("射线开始位置", tmpVector3);
				buffer[6] = ("射线结束位置", tmpVector4);
				buffer[7] = ("Context", context);
				instance.Info((ELogModule)9, (ELogAuthor)3, "[GongduolaPerformComp.FixBornLocation] 贡多拉水面修正:前", (ReadOnlySpan<(string, object)>)buffer);
				GetBuoyancyBalancePosition(TmpVector4, TmpVector1);
				ActorComp.SetActorLocation(TmpVector1.ToUeVector(false), context, sweep: false);
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
				buffer2[0] = ("CreatureDataId", ActorComp.CreatureData.GetCreatureDataId());
				buffer2[1] = ("PbDataId", ActorComp.CreatureData.GetPbDataId());
				buffer2[2] = ("K2_GetActorLocation", ((AActor)ActorComp.Actor).D_K2_GetActorLocation());
				buffer2[3] = ("Context", context);
				instance2.Info((ELogModule)243, (ELogAuthor)51, "[GongduolaPerformComp.FixBornLocation] 贡多拉水面修正:后", (ReadOnlySpan<(string, object)>)buffer2);
			}
		}
	}

	protected void OnTeleport()
	{
		ForceEndWaterfallMove();
	}

	public override void GetVehicleVelocity(Vector output)
	{
		if (ActorComp != null)
		{
			if (CanBeenManipulated)
			{
				output.DeepCopy(ActorComp.ActorVelocityProxy);
			}
			else
			{
				output.DeepCopy(ActorComp.SimulatedVelocity);
			}
		}
	}

	public bool GetDrivedVehicleSeatLocalRot(int seat, Rotator outRot)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		VehicleActorComponent? actorComp = ActorComp;
		Nullable val;
		if (actorComp == null)
		{
			val = null;
		}
		else
		{
			USkeletalMeshComponent? skeletalMesh = actorComp.SkeletalMesh;
			val = ((skeletalMesh != null) ? new Nullable(((USceneComponent)skeletalMesh).GetSocketRotation(VehicleInfoDefines.GetSeatSocketName(seat))) : ((Nullable)null));
		}
		Nullable val2 = val;
		if (!val2.HasValue)
		{
			return false;
		}
		VehicleMoveComponent? moveComp = MoveComp;
		FRotator value;
		if (moveComp != null && moveComp.IsStandardGravity)
		{
			value = val2.Value;
			outRot.FromUeRotator(ref value);
			return true;
		}
		Rotator tmpRotator = TmpRotator;
		value = val2.Value;
		tmpRotator.FromUeRotator(ref value);
		GravityUtils.Instance.GetBaseQuatInGravityForActor(ActorComp, TmpQuat1);
		TmpQuat1.Inverse(TmpQuat2);
		GravityUtils.Instance.GetRotInInverseQuat(TmpRotator, TmpQuat2, outRot);
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		GongduolaPerformComponent gongduolaPerformComponent = (GongduolaPerformComponent)(object)componentTemplate;
		if (gongduolaPerformComponent.UeMovementMgr == null)
		{
			UeMovementMgr = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UeMovementMgr), "UeMovementMgr"))
		{
			return false;
		}
		if (gongduolaPerformComponent.ImpactTimerHandle == null)
		{
			ImpactTimerHandle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ImpactTimerHandle), "ImpactTimerHandle"))
		{
			return false;
		}
		IsSprint = gongduolaPerformComponent.IsSprint;
		IsInSprintStartAction = gongduolaPerformComponent.IsInSprintStartAction;
		IsEnterSprint = gongduolaPerformComponent.IsEnterSprint;
		SprintStopSpeedSquared = gongduolaPerformComponent.SprintStopSpeedSquared;
		SprintCd = gongduolaPerformComponent.SprintCd;
		SprintUsableCount = gongduolaPerformComponent.SprintUsableCount;
		IsForbidInputSprint = gongduolaPerformComponent.IsForbidInputSprint;
		SkipUsableChange = gongduolaPerformComponent.SkipUsableChange;
		SprintEclapseTime = gongduolaPerformComponent.SprintEclapseTime;
		SprintDuration = gongduolaPerformComponent.SprintDuration;
		CanForceInput = gongduolaPerformComponent.CanForceInput;
		if (gongduolaPerformComponent.SprintCdArray == null)
		{
			SprintCdArray = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SprintCdArray), "SprintCdArray"))
		{
			return false;
		}
		if (gongduolaPerformComponent.EnterSprintTagListenTask == null)
		{
			EnterSprintTagListenTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EnterSprintTagListenTask), "EnterSprintTagListenTask"))
		{
			return false;
		}
		IsWaterfallMove = gongduolaPerformComponent.IsWaterfallMove;
		WaterfallSplineId = gongduolaPerformComponent.WaterfallSplineId;
		if (gongduolaPerformComponent.WaterfallDirect == null)
		{
			WaterfallDirect = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WaterfallDirect), "WaterfallDirect"))
		{
			return false;
		}
		if (gongduolaPerformComponent.WaterfallGravity == null)
		{
			WaterfallGravity = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WaterfallGravity), "WaterfallGravity"))
		{
			return false;
		}
		IsWaterfallDynamicGravity = gongduolaPerformComponent.IsWaterfallDynamicGravity;
		IsWaterfallHide = gongduolaPerformComponent.IsWaterfallHide;
		IsWaterfallMoveDown = gongduolaPerformComponent.IsWaterfallMoveDown;
		if (gongduolaPerformComponent.UpWaterfallMontage == null)
		{
			UpWaterfallMontage = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UpWaterfallMontage), "UpWaterfallMontage"))
		{
			return false;
		}
		if (gongduolaPerformComponent.DownWaterfallMontage == null)
		{
			DownWaterfallMontage = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DownWaterfallMontage), "DownWaterfallMontage"))
		{
			return false;
		}
		if (gongduolaPerformComponent.DynamicGravityWaterfallMontage == null)
		{
			DynamicGravityWaterfallMontage = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DynamicGravityWaterfallMontage), "DynamicGravityWaterfallMontage"))
		{
			return false;
		}
		WaterfallUiDisableHandle = gongduolaPerformComponent.WaterfallUiDisableHandle;
		if (gongduolaPerformComponent.WaterTrace == null)
		{
			WaterTrace = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WaterTrace), "WaterTrace"))
		{
			return false;
		}
		UeMovementDisableHandle = gongduolaPerformComponent.UeMovementDisableHandle;
		CollisionStrength = gongduolaPerformComponent.CollisionStrength;
		CollisionDirection = gongduolaPerformComponent.CollisionDirection;
		return true;
	}
}
