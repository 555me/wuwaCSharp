using System;
using Aki.Config;
using AkiClient.Game.Aki.Character.Input.Blueprints;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Gamepad;
using CSharpScript.Game.Module.SeamlessTravel;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Typing;
using UnrealEngine;

public class CharacterGlideComponent : EntityComponent, IMoveDebugToggle
{
	private enum ESoarUpDownState
	{
		Down,
		Normal,
		Up
	}

	private const float FLYING_GRAVITY = 15f;

	private const float FLYING_FRICTION = 0.1f;

	private const float FLYING_DECELERATION = 0.068f;

	private const float FLYING_ACCELERATOR = 55f;

	private const float FLYING_MAX_SPEED = 650f;

	private const float FLYING_MAX_FALLING_SPEED = 250f;

	private const long ROAM_EFFECT_BUFF_ID = 613670000L;

	private const int DETECT_VOXEL_DOWN_OFFSET = 2500;

	public const string SOAR_CONFIG_BASE_PATH = "/Game/Aki/Data/Fight/Movement/DA_SoarConfigBase.DA_SoarConfigBase";

	public const string SOAR_CAMERA_SHAKE_PATH = "/Game/Aki/Character/Role/Common/Data/CameraShake/Camera/NCS_Role_Soar.NCS_Role_Soar_C";

	public const string SOAR_CAMERA_SHAKE_CURVE_PATH = "/Game/Aki/Character/Role/Common/Data/CameraShake/Camera/CameraShake_Curve.CameraShake_Curve";

	public const string SOAR_AUTO_FLIGHT_PATH = "/Game/Aki/Character/Input/DataAsset/DA_CameraDrivenAutoFlightData.DA_CameraDrivenAutoFlightData";

	public const int SOAR_CAMERA_SHAKE_SPEED_THRESHOLD = 1000;

	public const int SOAR_CAMERA_SHAKE_SPEED_THRESHOLD_MAX = 3000;

	private const float COS_45 = 0.70710677f;

	private const float SOAR_MAX_DELTA = 1f / 30f;

	private const int SOAR_MAX_ITER = 4;

	private const float SOAR_TURN_SPEED_SQR_THRESHOLD = 10000f;

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor redColor = new FLinearColor(1f, 0f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor greenColor = new FLinearColor(0f, 1f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor blueColor = new FLinearColor(0f, 0f, 1f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor yellowColor = new FLinearColor(1f, 1f, 0f, 1f);

	private CharacterActorComponent? ActorComp;

	private CharacterMoveComponent? MoveComponent;

	private CharacterWeaponComponent? WeaponComponent;

	private BaseTagComponent? TagComponent;

	private CharacterAnimationComponent? AnimComp;

	private CharacterSplineMoveComponent? SplineMoveComp;

	private ITagTask? OnAscentInWindTask;

	private ITagTask? OnAscentBoostSpecTask;

	private bool SoarBoostOnNormal;

	private bool SoarBoostOnSpec;

	private bool SoarBoostOnInternal;

	private bool DebugLog;

	private bool DebugDraw;

	public bool SoarBalanceOn;

	private double LastNotHitTime;

	private SoarConfigParams? SoarConfigParams;

	public ESoarType CurrentSoarType;

	private float OffsetNormalAngle;

	private float OffsetTurnAngle;

	private readonly Vector CurrentSoarNormal = Vector.Create();

	private readonly Quat CurrentSoarQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Vector TmpInputDirect = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector2 = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Rotator TmpRotator = Rotator.Create();

	[StaticVariableRuleIgnore]
	private static readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	[StaticVariableRuleIgnore]
	private static readonly Quat TmpQuat2 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private const string XaBoostShakePath = "/Game/Aki/Character/Role/Common/Data/GamePadShake/ABP_GamePlay/FF_BaseAnim_XA_Shake.FF_BaseAnim_XA_Shake";

	[StaticVariableRuleIgnore]
	private static readonly Nullable XaBoostShakeTag = FNameUtil.GetDynamicFName("CharacterGlide.XaBoostShake");

	private UKuroForceFeedbackEffect? XaBoostShakeAsset;

	private bool HasSoarExploreIconTag;

	private bool InSoarSplineMoveInternal;

	protected bool JustEnterSoarSplineMove;

	private readonly Vector SoarSplineTargetDirect = Vector.Create();

	private bool EnableAutoFlightInternal;

	private ESoarUpDownState SoarUpDownStateInternal = ESoarUpDownState.Normal;

	public bool SoarBoostOn => SoarBoostOnInternal;

	private bool InSoarSplineMove
	{
		get
		{
			return InSoarSplineMoveInternal;
		}
		set
		{
			if (InSoarSplineMoveInternal == value)
			{
				return;
			}
			InSoarSplineMoveInternal = value;
			if (value)
			{
				JustEnterSoarSplineMove = true;
				CurrentSoarNormal.CrossProduct(ActorComp.ActorForwardProxy, SoarSplineTargetDirect);
				SoarSplineTargetDirect.CrossProductEqual(CurrentSoarNormal);
				if (!SoarSplineTargetDirect.Normalize(9.99999993922529E-09))
				{
					SoarSplineTargetDirect.DeepCopy(ActorComp.ActorForwardProxy);
				}
				TmpRotator.Set(0f, OffsetTurnAngle, 0f);
				TmpRotator.Quaternion(TmpQuat);
				ActorComp.ActorQuatProxy.Multiply(TmpQuat, TmpQuat);
				ActorComp.ActorQuatProxy.Inverse(TmpQuat2);
				TmpQuat2.RotateVector(SoarSplineTargetDirect, SoarSplineTargetDirect);
				TmpQuat.RotateVector(SoarSplineTargetDirect, SoarSplineTargetDirect);
				TagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.XA.风道中"]);
			}
			else
			{
				CurrentSoarQuat.RotateVector(Vector.UpVectorProxy, CurrentSoarNormal);
				OffsetNormalAngle = 0f;
				ActorComp.ActorQuatProxy.Inverse(TmpQuat2);
				TmpQuat2.RotateVector(SoarSplineTargetDirect, TmpVector);
				OffsetTurnAngle = (float)Math.Atan2(TmpVector.Y, TmpVector.X) * 57.29578f;
				TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.XA.风道中"]);
			}
			RefreshEnableAutoFlight();
		}
	}

	private bool EnableAutoFlight
	{
		get
		{
			return EnableAutoFlightInternal;
		}
		set
		{
			if (EnableAutoFlightInternal == value)
			{
				return;
			}
			EnableAutoFlightInternal = value;
			if (value)
			{
				BP_CameraDrivenAutoFlightData_C loadedAsset = ResourceSystem.Instance.GetLoadedAsset<BP_CameraDrivenAutoFlightData_C>("/Game/Aki/Character/Input/DataAsset/DA_CameraDrivenAutoFlightData.DA_CameraDrivenAutoFlightData");
				if (loadedAsset != null)
				{
					((EntityComponent)this).Entity.GetComponent<CharacterInputComponent>()?.TurnOnCameraDrivenAutoFlightMode(loadedAsset);
				}
			}
			else
			{
				((EntityComponent)this).Entity.GetComponent<CharacterInputComponent>()?.TurnOffCameraDrivenAutoFlightMode();
			}
		}
	}

	private ESoarUpDownState SoarUpDownState
	{
		get
		{
			return SoarUpDownStateInternal;
		}
		set
		{
			if (SoarUpDownStateInternal == value)
			{
				return;
			}
			if (TagComponent != null)
			{
				if (SoarUpDownStateInternal == ESoarUpDownState.Up)
				{
					TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.XA.向上运动"]);
				}
				else if (SoarUpDownStateInternal == ESoarUpDownState.Down)
				{
					TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.XA.向下运动"]);
				}
				switch (value)
				{
				case ESoarUpDownState.Up:
					TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.XA.向上运动"]);
					break;
				case ESoarUpDownState.Down:
					TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.XA.向下运动"]);
					break;
				}
			}
			SoarUpDownStateInternal = value;
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public void SetMoveDebug(bool debugLog, bool debugDraw)
	{
		DebugLog = debugLog;
		DebugDraw = debugDraw;
	}

	public void RefreshSoarBoost()
	{
		bool flag = (SoarBoostOnNormal || SoarBoostOnSpec) && TagComponent != null && TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.XA"]);
		if (SoarBoostOnInternal != flag)
		{
			SoarBoostOnInternal = flag;
			if (SoarBoostOnInternal)
			{
				TagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.XA.冲刺"]);
			}
			else
			{
				TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.XA.冲刺"]);
			}
		}
	}

	private void OnPositionStateChanged(ECharPositionState oldMoveState, ECharPositionState newMoveState)
	{
		RefreshSoarBoost();
		RefreshEnableAutoFlight();
		RefreshSoarExploreIcon();
	}

	private void OnMoveStateChanged(ECharMoveState oldMoveState, ECharMoveState newMoveState)
	{
		if (newMoveState == ECharMoveState.Soar)
		{
			ActorComp.ClearInput();
			CalculateSoarQuat();
			CurrentSoarQuat.RotateVector(Vector.UpVectorProxy, CurrentSoarNormal);
			SoarBoostOnNormal = false;
			SoarBalanceOn = false;
			InSoarSplineMove = false;
			SoarUpDownState = ESoarUpDownState.Normal;
			OffsetNormalAngle = 0f;
			OffsetTurnAngle = 0f;
			RefreshSoarMaterialEffect();
			TagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.XA.冲刺可用"]);
			FKuroPerfSightHelper.BeginExtTag("Soar");
		}
		if (oldMoveState == ECharMoveState.Soar)
		{
			FKuroPerfSightHelper.EndExtTag("Soar");
			RefreshSoarMaterialEffect();
		}
		RefreshSoarBoost();
		RefreshEnableAutoFlight();
	}

	private void RefreshEnableAutoFlight()
	{
		EnableAutoFlight = !InSoarSplineMove && TagComponent != null && TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.XA"]);
	}

	private void ReceiveGlideEvent(float deltaSeconds)
	{
		if (SeamlessTravelModel.Instance.GetIsKeepingCurrentMovementMode() || TeleportModel.Instance.GetIsKeepingCurrentMovementMode())
		{
			return;
		}
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.滑翔禁止"]))
		{
			ExitGlideState();
			return;
		}
		BaseTagComponent? tagComponent2 = TagComponent;
		if (tagComponent2 != null && tagComponent2.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为改变.滑翔无重力"]))
		{
			MoveComponent.CharacterMovement.KuroFlying(deltaSeconds, 0f, 0.1f, 0.068f, 55f, 650f, 250f);
		}
		else
		{
			MoveComponent.CharacterMovement.KuroFlying(deltaSeconds, 15f, 0.1f, 0.068f, 55f, 650f, 250f);
		}
	}

	private void ReceiveSoarEvent(float deltaSeconds)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Invalid comparison between Unknown and I4
		if (SeamlessTravelModel.Instance.GetIsKeepingCurrentMovementMode() || TeleportModel.Instance.GetIsKeepingCurrentMovementMode())
		{
			return;
		}
		if (!CheckSoarAllowed().Item1)
		{
			BaseTagComponent? tagComponent = TagComponent;
			if ((tagComponent != null && tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.滑翔禁止"])) || FormationAttributeController.Instance.GetValue(EFormationAttributeId.Strength) <= 10f)
			{
				ExitSoarState((EMovementMode)3);
				return;
			}
			ScrollingTipsController.Instance.ShowTipsByTextId("Flying_Tip_001");
			EnterGlideState();
			return;
		}
		InSoarSplineMove = SplineMoveComp != null && ((EntityComponent)SplineMoveComp).Active && (int)SplineMoveComp.CurrentSplineMoveType == 3;
		BaseTagComponent? tagComponent2 = TagComponent;
		if (tagComponent2 != null && tagComponent2.HasTag(GameplayTagDefine.EGameplayTagId["关卡.翱翔.翱翔玩法速度迭代调整"]))
		{
			int num = 0;
			float num2 = 0f;
			if (deltaSeconds > 2f / 15f)
			{
				num2 = 1f / 30f;
				num = 4;
			}
			else
			{
				num = (int)Math.Ceiling(deltaSeconds / (1f / 30f));
				num2 = deltaSeconds / (float)num;
			}
			for (int i = 0; i < num; i++)
			{
				SoarMove(num2);
			}
		}
		else
		{
			SoarMove(Math.Min(deltaSeconds, 1f / 30f));
		}
		float num3 = (float)Math.Asin(GravityUtils.Instance.GetZnInGravityForActor(ActorComp, ActorComp.ActorVelocityProxy) / ActorComp.ActorVelocityProxy.Size()) * 57.29578f;
		if (num3 > (float)(ConfigCommonParamById.GetIntConfig("SoarUpwardThreshold") ?? 30))
		{
			SoarUpDownState = ESoarUpDownState.Up;
		}
		else if (num3 > (float)(ConfigCommonParamById.GetIntConfig("SoarDownwardThreshold") ?? (-45)))
		{
			SoarUpDownState = ESoarUpDownState.Normal;
		}
		else
		{
			SoarUpDownState = ESoarUpDownState.Down;
		}
	}

	public (bool, string?) CheckSoarAllowed()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected Obj, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		if (!FunctionModel.Instance.IsOpen(EFunctionType.Soar))
		{
			return (false, "翱翔功能未开启");
		}
		if (FunctionModel.Instance.IsLimit(10026010))
		{
			return (false, "翱翔功能被限制");
		}
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent == null || !tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.准用翱翔"]))
		{
			return (false, "缺少准用Tag");
		}
		BaseTagComponent? tagComponent2 = TagComponent;
		if (tagComponent2 != null && tagComponent2.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.禁用翱翔"]))
		{
			return (false, "持有禁用Tag");
		}
		if (WorldModel.Instance.IsEnableEnvironmentDetecting && GameModeModel.Instance.UseWorldPartition)
		{
			UWorld world = GlobalData.World;
			FKuroVoxelInfo outVoxelInfo = new FKuroVoxelInfo();
			int errorCode = 0;
			if (world != null && ActorComp != null && VoxelUtils.TryGetVoxelInfo(world, ActorComp.ActorLocation, ref outVoxelInfo, ref errorCode, ActorComp.ScaledHalfHeight + 2500f))
			{
				byte envType = outVoxelInfo.EnvType;
				if (envType == 0 || envType == 2 || envType == 1 || envType == 3)
				{
					return (false, "检测到封闭或过渡区域");
				}
			}
		}
		return (true, null);
	}

	private void SoarMove(float deltaSeconds)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		if (ActorComp == null || MoveComponent == null)
		{
			return;
		}
		_ = DebugLog;
		UCharacterMovementComponent characterMovement = MoveComponent.CharacterMovement;
		if (characterMovement == null)
		{
			return;
		}
		CalculateSoarQuat();
		EMoveHitType val = (EMoveHitType)0;
		val = (InSoarSplineMove ? SoarMoveSpline(deltaSeconds, characterMovement) : SoarMoveNormal(deltaSeconds, characterMovement));
		ActorComp.ResetAllCachedTime();
		if ((int)val != 1)
		{
			if ((int)val == 2)
			{
				ExitSoarState((EMovementMode)1);
			}
			else
			{
				LastNotHitTime = Time.Instance.Now;
			}
		}
		else if (LastNotHitTime + (double)SoarConfigParams.SoarHitWallExitTimeLength < Time.Instance.Now)
		{
			ExitSoarState((EMovementMode)3);
		}
	}

	protected void OnStateInherit(Entity other, bool notInheritMoveAndAnim)
	{
		if (other != null && ((ObjectBase)other).Valid)
		{
			CharacterGlideComponent component = other.GetComponent<CharacterGlideComponent>();
			if (component != null && ((EntityComponent)component).Valid && !notInheritMoveAndAnim)
			{
				CurrentSoarNormal.DeepCopy(component.CurrentSoarNormal);
				CurrentSoarQuat.DeepCopy(component.CurrentSoarQuat);
				OffsetNormalAngle = component.OffsetNormalAngle;
				OffsetTurnAngle = component.OffsetTurnAngle;
				LastNotHitTime = component.LastNotHitTime;
				CurrentSoarType = component.CurrentSoarType;
				component.CurrentSoarType = ESoarType.Normal;
				RefreshSoarExploreIcon();
			}
		}
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		MoveComponent = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		WeaponComponent = ((EntityComponent)this).Entity.GetComponent<CharacterWeaponComponent>();
		TagComponent = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		AnimComp = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		SplineMoveComp = ((EntityComponent)this).Entity.GetComponent<CharacterSplineMoveComponent>();
		SoarConfigParams = global::SoarConfigParams.SoarConfigBase;
		MoveComponent?.RegisterDebugToggle(this);
		EventSystem.Instance.AddWithTarget<ECharMoveState, ECharMoveState>(((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, OnMoveStateChanged);
		EventSystem.Instance.AddWithTarget<ECharPositionState, ECharPositionState>(((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, OnPositionStateChanged);
		EventSystem.Instance.AddWithTarget<float>(((EntityComponent)this).Entity, EEventName.CustomMoveGlide, ReceiveGlideEvent);
		EventSystem.Instance.AddWithTarget<float>(((EntityComponent)this).Entity, EEventName.CustomMoveSoar, ReceiveSoarEvent);
		EventSystem.Instance.Add(EEventName.OnChangeSelectedExploreId, (Action)RefreshSoarExploreIcon);
		RefreshSoarExploreIcon();
		OnAscentInWindTask = TagComponent?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.滑翔.在风场中"], OnAscentInWind);
		OnAscentBoostSpecTask = TagComponent?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.强制冲刺.翱翔"], OnAscentBoostSpec);
		EventSystem.Instance.AddWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
		return true;
	}

	protected override bool OnEnd()
	{
		MoveComponent?.UnregisterDebugToggle(this);
		EventSystem.Instance.RemoveWithTarget<ECharMoveState, ECharMoveState>(((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, OnMoveStateChanged);
		EventSystem.Instance.RemoveWithTarget<ECharPositionState, ECharPositionState>(((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, OnPositionStateChanged);
		EventSystem.Instance.RemoveWithTarget<float>(((EntityComponent)this).Entity, EEventName.CustomMoveGlide, ReceiveGlideEvent);
		EventSystem.Instance.RemoveWithTarget<float>(((EntityComponent)this).Entity, EEventName.CustomMoveSoar, ReceiveSoarEvent);
		EventSystem.Instance.Remove(EEventName.OnChangeSelectedExploreId, (Action)RefreshSoarExploreIcon);
		OnAscentInWindTask?.EndTask();
		OnAscentInWindTask = null;
		OnAscentBoostSpecTask?.EndTask();
		OnAscentBoostSpecTask = null;
		EventSystem.Instance.RemoveWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
		XaBoostShakeAsset = null;
		return true;
	}

	private void OnAscentInWind(int tagId, bool tagExist)
	{
		WeaponComponent?.SetParaglidingIsAscent(tagExist);
	}

	private void OnAscentBoostSpec(int tagId, bool tagExist)
	{
		SoarBoostOnSpec = tagExist;
		RefreshSoarBoost();
	}

	public void EnterGlideState(string context = "CharacterGlideComponent")
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)6,
			CustomMode = 2,
			Context = context
		});
	}

	public void ExitGlideState(string context = "CharacterGlideComponent")
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)3,
			CustomMode = 0,
			Context = context
		});
	}

	public void EnterSoarState(string context = "CharacterGlideComponent")
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)86, (ELogAuthor)6, "EnterSoarState", new ReadOnlySpan<(string, object)>(("Entity", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
		ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)6,
			CustomMode = 7,
			Context = context
		});
	}

	public void ExitSoarState(EMovementMode newMovement = (EMovementMode)3, string context = "CharacterGlideComponent")
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Entity", ((ObjectBase)((EntityComponent)this).Entity).Id);
		buffer[1] = ("NewMovementMode", newMovement);
		instance.Info((ELogModule)86, (ELogAuthor)6, "ExitSoarState", (ReadOnlySpan<(string, object)>)buffer);
		SwitchCurrentSoarType(ESoarType.Normal);
		ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = newMovement,
			CustomMode = 0,
			Context = context
		});
	}

	protected void CalculateSoarQuat()
	{
		if (ActorComp.ActorVelocityProxy.IsNearlyZero(9.999999747378752E-05))
		{
			CurrentSoarQuat.DeepCopy(ActorComp.ActorQuatProxy);
			return;
		}
		Vector tmpVector = TmpVector;
		tmpVector.DeepCopy(ActorComp.ActorVelocityProxy);
		Vector tmpVector2 = TmpVector2;
		tmpVector2.DeepCopy(ActorComp.ActorVelocityProxy);
		double num = GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, tmpVector2);
		if (tmpVector2.SizeSquared() < 10000.0)
		{
			TmpVector2.DeepCopy(ActorComp.ActorForwardProxy);
			if (num > 0.0)
			{
				TmpVector2.MultiplyEqual(-1.0);
			}
			MathUtils.Instance.LookRotationForwardFirst(tmpVector, TmpVector2, (object)CurrentSoarQuat);
		}
		else
		{
			MathUtils.Instance.LookRotationForwardFirst(tmpVector, (Vector)((ActorComp?.MoveComp != null) ? ((object)ActorComp.MoveComp.GravityUp) : ((object)Vector.UpVectorProxy)), (object)CurrentSoarQuat);
		}
	}

	private void SoarTurn(UCharacterMovementComponent characterMovement, float deltaSeconds)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		if (!MathUtils.Instance.IsNearlyZero((double)OffsetTurnAngle, (double?)null) && ActorComp != null)
		{
			float num = OffsetTurnAngle * (1f - (float)Math.Pow(1f - SoarConfigParams.SoarRotateLerp, deltaSeconds));
			TmpRotator.Set(0f, num, 0f);
			ActorComp.ActorQuatProxy.Inverse(TmpQuat);
			ActorComp.AddActorLocalRotation(TmpRotator.ToUeRotator());
			TmpQuat.RotateVector(CurrentSoarNormal, CurrentSoarNormal);
			ActorComp.ActorQuatProxy.RotateVector(CurrentSoarNormal, CurrentSoarNormal);
			TmpQuat.Multiply(CurrentSoarQuat, CurrentSoarQuat);
			ActorComp.ActorQuatProxy.Multiply(CurrentSoarQuat, CurrentSoarQuat);
			TmpQuat.RotateVector(ActorComp.ActorVelocityProxy, TmpVector);
			TmpVector.X = TmpVector.Size2D();
			TmpVector.Y = 0.0;
			ActorComp.ActorQuatProxy.RotateVector(TmpVector, TmpVector2);
			ActorComp.SetActorVelocity(TmpVector2);
			OffsetTurnAngle -= num;
			if (DebugDraw)
			{
				TmpRotator.Set(0f, OffsetTurnAngle, 0f);
				TmpRotator.Quaternion(TmpQuat);
				ActorComp.ActorQuatProxy.Multiply(TmpQuat, TmpQuat2);
				TmpQuat2.GetForwardVector(TmpVector);
				TmpVector.MultiplyEqual(100.0);
				TmpVector.AdditionEqual(ActorComp.ActorLocationProxy);
				UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)ActorComp.Actor, ActorComp.ActorLocation, TmpVector.ToUeVector(false), 100f, yellowColor, 0f, 10f);
			}
		}
	}

	private void SoarBoost(UCharacterMovementComponent characterMovement, float deltaSeconds)
	{
		Vector actorVelocityProxy = ActorComp.ActorVelocityProxy;
		double num = actorVelocityProxy.SizeSquared();
		if (!MathUtils.Instance.IsNearlyZero(num, (double?)null))
		{
			float num2 = (float)Math.Sqrt(num);
			float num3 = Math.Min(num2 + deltaSeconds * SoarConfigParams.SoarBoostAccel, (InSoarSplineMove && SplineMoveComp.CurrentSplineMoveParams.SoarSprintLimit > 0f) ? SplineMoveComp.CurrentSplineMoveParams.SoarSprintLimit : SoarConfigParams.SoarMaxSpeed);
			actorVelocityProxy.Multiply((double)(num3 / num2), TmpVector);
			_ = DebugLog;
			ActorComp.SetActorVelocity(TmpVector);
		}
	}

	private void BalanceVelocity(UCharacterMovementComponent characterMovement, float deltaSeconds)
	{
		if (ActorComp == null || ActorComp.InputDirectProxy.X > 0.0)
		{
			return;
		}
		float num = 0f;
		float num2 = 0f;
		bool flag = ActorComp.InputDirectProxy.X > (double)SoarConfigParams.SoarBalanceInputThreshold;
		if (flag)
		{
			num2 = SoarConfigParams.SoarBalanceSpeed2;
			num = SoarConfigParams.SoarBalanceSpeedThreshold2;
		}
		else
		{
			num2 = SoarConfigParams.SoarBalanceSpeed;
			num = SoarConfigParams.SoarBalanceSpeedThreshold;
		}
		Vector actorVelocityProxy = ActorComp.ActorVelocityProxy;
		double num3 = actorVelocityProxy.SizeSquared();
		if (!(num3 > (double)(num * num)))
		{
			if (flag)
			{
				TmpVector.DeepCopy(actorVelocityProxy);
				TmpVector.MultiplyEqual((double)(num2 / (float)Math.Sqrt(num3)));
			}
			else
			{
				ActorComp.ActorQuatProxy.RotateVector(SoarConfigParams.SoarBalanceVelocity, TmpVector);
			}
			TmpVector.SubtractionEqual(actorVelocityProxy);
			double num4 = TmpVector.SizeSquared();
			double num5 = Math.Abs(actorVelocityProxy.Size() - (double)num2);
			double num6 = MathUtils.Instance.RangeClamp(num5, 0.0, (double)SoarConfigParams.SoarBalanceAccelOffset, (double)SoarConfigParams.SoarBalanceAccelMin, (double)SoarConfigParams.SoarBalanceAccelMax);
			SoarBalanceOn = true;
			_ = DebugLog;
			if (num4 > num6 * num6 * (double)deltaSeconds * (double)deltaSeconds)
			{
				TmpVector.MultiplyEqual(num6 * (double)deltaSeconds / (double)(float)Math.Sqrt(num4));
			}
			TmpVector.AdditionEqual(actorVelocityProxy);
			ActorComp.SetActorVelocity(TmpVector);
		}
	}

	public void SetSoarBoostOn(bool on)
	{
		bool soarBoostOnNormal = SoarBoostOnNormal;
		SoarBoostOnNormal = on && TagComponent != null && !TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.禁用翱翔冲刺"]);
		RefreshSoarBoost();
		if (!soarBoostOnNormal && SoarBoostOnNormal)
		{
			BaseTagComponent? tagComponent = TagComponent;
			if (tagComponent != null && tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.XA"]))
			{
				TryPlayXaBoostShake();
			}
		}
	}

	private void TryPlayXaBoostShake()
	{
		if (!Info.Instance.IsInGamepad())
		{
			return;
		}
		if (XaBoostShakeAsset == null)
		{
			XaBoostShakeAsset = ResourceSystem.Instance.Load<UKuroForceFeedbackEffect>("/Game/Aki/Character/Role/Common/Data/GamePadShake/ABP_GamePlay/FF_BaseAnim_XA_Shake.FF_BaseAnim_XA_Shake", "js_undefined");
			if (XaBoostShakeAsset == null)
			{
				Log.Instance.Warn((ELogModule)85, (ELogAuthor)104, "Failed to load XaBoostShakeAsset", default(ReadOnlySpan<(string, object)>));
				return;
			}
		}
		GamepadController.Instance.PlayKuroForceFeedback(XaBoostShakeAsset, XaBoostShakeTag, bLooping: false, bIgnoreTimeDilation: false, bPlayWhilePaused: false, "XaBoost");
	}

	private void UpdateSoarNormalWithoutInput(float deltaSeconds, UCharacterMovementComponent characterMovement)
	{
		if (ActorComp != null)
		{
			float num = (float)Math.Pow(1f - (SoarBoostOnNormal ? SoarConfigParams.SoarBoostNormalLerp : SoarConfigParams.SoarNormalLerp), deltaSeconds);
			OffsetNormalAngle *= num;
			ActorComp.ActorQuatProxy.Inverse(TmpQuat);
			TmpQuat.RotateVector(CurrentSoarNormal, TmpVector);
			float num2 = (float)Math.Atan2(Math.Sqrt(MathUtils.Instance.Square(TmpVector.Z) + MathUtils.Instance.Square(TmpVector.Y)), TmpVector.X) * 57.29578f;
			CurrentSoarQuat.RotateVector(Vector.UpVectorProxy, TmpVector);
			double y = TmpVector.DotProduct(ActorComp.ActorUpProxy);
			double x = TmpVector.DotProduct(ActorComp.ActorForwardProxy);
			float num3 = (float)Math.Atan2(y, x) * 57.29578f;
			float num4 = MathUtils.Instance.Clamp(num2, num3 - SoarConfigParams.SoarInputNormalAngleMax, num3 + SoarConfigParams.SoarInputNormalAngleMax);
			float num5 = MathUtils.Instance.InterpConstantTo(num4, SoarConfigParams.SoarPitchMin, deltaSeconds, SoarConfigParams.SoarNormalSpeedNoInput);
			_ = DebugLog;
			float num6 = num5 * ((float)Math.PI / 180f);
			TmpVector.X = (float)Math.Cos(num6);
			TmpVector.Y = 0.0;
			TmpVector.Z = (float)Math.Sin(num6);
			ActorComp.ActorQuatProxy.RotateVector(TmpVector, CurrentSoarNormal);
		}
	}

	private void UpdateSoarNormalWithInput(float deltaSeconds, UCharacterMovementComponent characterMovement, float currentSpeed)
	{
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp != null)
		{
			float num = MathUtils.Instance.RangeClamp(currentSpeed, SoarConfigParams.SoarSpeedThresholdMin, SoarConfigParams.SoarSpeedThresholdMax, SoarConfigParams.SoarInputNormalAngleMin, SoarConfigParams.SoarInputNormalAngleMax);
			ActorComp.ActorQuatProxy.Inverse(TmpQuat);
			TmpQuat.RotateVector(CurrentSoarNormal, TmpVector);
			float num2 = (float)Math.Atan2(TmpVector.Z, TmpVector.X) * 57.29578f;
			CurrentSoarQuat.RotateVector(Vector.UpVectorProxy, TmpVector2);
			TmpQuat.RotateVector(TmpVector2, TmpVector);
			float num3 = (float)Math.Atan2(TmpVector.Z, TmpVector.X) * 57.29578f;
			double num4 = (0.0 - TmpInputDirect.X) * (double)num + (double)num3;
			_ = DebugLog;
			double num5 = num4 - (double)(num2 + OffsetNormalAngle);
			float num6 = (SoarBoostOnNormal ? SoarConfigParams.SoarBoostNormalSpeed : SoarConfigParams.SoarNormalSpeed) * deltaSeconds;
			if (Math.Abs(num5) < (double)num6)
			{
				OffsetNormalAngle += (float)num5;
			}
			else
			{
				OffsetNormalAngle += (float)Math.Sign(num5) * num6;
			}
			float num7 = (float)Math.Pow(1f - (SoarBoostOnNormal ? SoarConfigParams.SoarBoostNormalLerp : SoarConfigParams.SoarNormalLerp), deltaSeconds);
			float num8 = MathUtils.Instance.Clamp(num2 + OffsetNormalAngle * (1f - num7), SoarConfigParams.SoarPitchMin, SoarConfigParams.SoarPitchMax);
			OffsetNormalAngle *= num7;
			float num9 = num8 * ((float)Math.PI / 180f);
			TmpVector.X = (float)Math.Cos(num9);
			TmpVector.Y = 0.0;
			TmpVector.Z = (float)Math.Sin(num9);
			ActorComp.ActorQuatProxy.RotateVector(TmpVector, CurrentSoarNormal);
			if (DebugDraw)
			{
				TmpVector.X = (float)Math.Cos((num8 + OffsetNormalAngle) * ((float)Math.PI / 180f)) * 100f;
				TmpVector.Y = 0.0;
				TmpVector.Z = (float)Math.Sin((num8 + OffsetNormalAngle) * ((float)Math.PI / 180f)) * 100f;
				ActorComp.ActorQuatProxy.RotateVector(TmpVector, TmpVector2);
				TmpVector2.AdditionEqual(ActorComp.ActorLocationProxy);
				UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)ActorComp.Actor, ActorComp.ActorLocation, TmpVector2.ToUeVector(false), 100f, blueColor, 0f, 10f);
			}
		}
	}

	private EMoveHitType SoarMoveNormal(float deltaSeconds, UCharacterMovementComponent characterMovement)
	{
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp == null)
		{
			return (EMoveHitType)0;
		}
		SoarBalanceOn = false;
		bool num = AnimComp?.HasKuroRootMotion ?? false;
		double num2 = ActorComp.ActorVelocityProxy.Size();
		if (num)
		{
			CurrentSoarQuat.RotateVector(Vector.UpVectorProxy, CurrentSoarNormal);
			OffsetNormalAngle = 0f;
			OffsetTurnAngle = 0f;
		}
		else
		{
			TmpInputDirect.DeepCopy(ActorComp.InputDirectProxy);
			float num3 = (float)TmpInputDirect.SizeSquared2D();
			num3 = ((!(num3 > 1f)) ? ((float)Math.Sqrt(num3)) : 1f);
			TmpInputDirect.X = MathUtils.Instance.Clamp(TmpInputDirect.X / 0.7071067690849304, (double)(0f - num3), (double)num3);
			TmpInputDirect.Y = MathUtils.Instance.Clamp(TmpInputDirect.Y / 0.7071067690849304, (double)(0f - num3), (double)num3);
			if (MathUtils.Instance.IsNearlyZero(TmpInputDirect.X, (double?)null))
			{
				UpdateSoarNormalWithoutInput(deltaSeconds, characterMovement);
			}
			else
			{
				UpdateSoarNormalWithInput(deltaSeconds, characterMovement, (float)num2);
			}
			OffsetTurnAngle = (float)MathUtils.Instance.Clamp((double)OffsetTurnAngle + TmpInputDirect.Y * (double)SoarConfigParams.SoarRotateSpeed * (double)deltaSeconds, -90.0, 90.0);
			SoarTurn(characterMovement, deltaSeconds);
			if (SoarBoostOn)
			{
				SoarBoost(characterMovement, deltaSeconds);
			}
			else
			{
				BalanceVelocity(characterMovement, deltaSeconds);
			}
		}
		if (DebugDraw)
		{
			ActorComp.ActorLocationProxy.Addition(ActorComp.ActorVelocityProxy, TmpVector);
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)ActorComp.Actor, ActorComp.ActorLocation, TmpVector.ToUeVector(false), 100f, redColor, 0f, 10f);
			CurrentSoarNormal.Multiply(100.0, TmpVector);
			TmpVector.AdditionEqual(ActorComp.ActorLocationProxy);
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)ActorComp.Actor, ActorComp.ActorLocation, TmpVector.ToUeVector(false), 100f, greenColor, 0f, 10f);
		}
		if (DebugLog)
		{
			_ = ActorComp.ActorVelocityProxy;
		}
		MoveComponent.GravityDirect.Multiply((double)SoarConfigParams.SoarGravityValue, TmpVector);
		return UKuroMovementBPLibrary.KuroSoar(deltaSeconds, characterMovement, SoarConfigParams.SoarAirFriction, (float)MathUtils.Instance.RangeClamp(num2, (double)SoarConfigParams.SoarSpeedThresholdMin, (double)SoarConfigParams.SoarSpeedThresholdMax, (double)SoarConfigParams.SoarAerodynamicsMin, (double)SoarConfigParams.SoarAerodynamicsMax), TmpVector.ToUeVectorOld(), CurrentSoarNormal.ToUeVectorOld(), SoarConfigParams.SoarMaxSpeed);
	}

	private EMoveHitType SoarMoveSpline(float deltaSeconds, UCharacterMovementComponent characterMovement)
	{
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_060d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0617: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Unknown result type (might be due to invalid IL or missing references)
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent actorComp = ActorComp;
		CharacterSplineMoveComponent splineMoveComp = SplineMoveComp;
		bool flag = AnimComp?.HasKuroRootMotion ?? false;
		bool flag2 = !actorComp.InputDirectProxy.IsNearlyZero(9.999999747378752E-05);
		Vector actorVelocityProxy = actorComp.ActorVelocityProxy;
		double num = actorVelocityProxy.Size();
		SplineMoveParams currentSplineMoveParams = splineMoveComp.CurrentSplineMoveParams;
		if (currentSplineMoveParams.Spline == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("SplineId", currentSplineMoveParams.Id);
			instance.Error((ELogModule)85, (ELogAuthor)51, "[CharGlideComp][Soar] 无法获取风道轨道组件", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (flag || !flag2)
		{
			bool isPositiveMoving = splineMoveComp.IsPositiveMoving;
			float distanceAlongSplineAtSplineInputKey = currentSplineMoveParams.Spline.GetDistanceAlongSplineAtSplineInputKey(splineMoveComp.SplineTimeKey);
			int num2 = currentSplineMoveParams.Spline.GetNumberOfSplinePoints();
			if (!currentSplineMoveParams.Spline.IsClosedLoop())
			{
				num2--;
			}
			float num3 = currentSplineMoveParams.Spline.GetInputKeyAtDistanceAlongSpline(distanceAlongSplineAtSplineInputKey + (float)Math.Max(SoarConfigParams.SoarSplineMinSpeed, num) * (isPositiveMoving ? 0.5f : (-0.5f))) * (float)num2;
			Vector tmpVector = TmpVector;
			FVector directionAtSplineInputKey = currentSplineMoveParams.Spline.GetDirectionAtSplineInputKey(num3, (ESplineCoordinateSpace)1);
			tmpVector.FromUeVector(ref directionAtSplineInputKey);
			if (!isPositiveMoving)
			{
				TmpVector.MultiplyEqual(-1.0);
			}
			if (flag)
			{
				InterpSoarSplineTargetDirectPlanar(TmpVector, SoarConfigParams.SoarSplineRotateAngleSpeedWithoutInput * deltaSeconds);
			}
			else
			{
				MathUtils.Instance.SqInterpToVector(SoarSplineTargetDirect, TmpVector, SoarConfigParams.SoarSplineRotateAngleSpeedWithoutInput * deltaSeconds, SoarSplineTargetDirect);
			}
		}
		else
		{
			TmpVector.Set((double)SoarConfigParams.SoarSplineInputAngleCos, (double)SoarConfigParams.SoarSplineInputAngleSin * actorComp.InputDirectProxy.Y, (double)(0f - SoarConfigParams.SoarSplineInputAngleSin) * actorComp.InputDirectProxy.X);
			TmpVector.Normalize(9.99999993922529E-09);
			CurrentSoarQuat.RotateVector(TmpVector, TmpVector);
			ActorComp.ActorQuatProxy.Inverse(TmpQuat);
			TmpQuat.RotateVector(TmpVector, TmpVector2);
			if (TmpVector2.X < (double)SoarConfigParams.SoarSplineInputDirectMinX)
			{
				TmpVector2.X = SoarConfigParams.SoarSplineInputDirectMinX;
				float num4 = (float)TmpVector2.SizeSquared2D();
				if (num4 >= 1f)
				{
					TmpVector2.Y = (float)Math.Sign(TmpVector2.Y) * (float)Math.Sqrt(1.0 - TmpVector2.X * TmpVector2.X);
					TmpVector2.Z = 0.0;
				}
				else
				{
					TmpVector2.Z = (float)Math.Sign(TmpVector2.Z) * (float)Math.Sqrt(1f - num4);
				}
				ActorComp.ActorQuatProxy.RotateVector(TmpVector2, TmpVector);
			}
			MathUtils.Instance.SqInterpToVector(SoarSplineTargetDirect, TmpVector, SoarConfigParams.SoarSplineRotateAngleSpeedWithInput * deltaSeconds, SoarSplineTargetDirect);
		}
		MathUtils.Instance.SqLerpVector(actorVelocityProxy, SoarSplineTargetDirect, 1f - (float)Math.Pow(1f - SoarConfigParams.SoarSplineRotateLerp, deltaSeconds), TmpVector);
		actorComp.SetActorVelocity(TmpVector);
		MathUtils.Instance.LookRotationUpFirst(TmpVector, actorComp.MoveComp.GravityUp, (object)TmpQuat2);
		TmpQuat2.Rotator(TmpRotator);
		actorComp.SetActorRotation(TmpRotator.ToUeRotator(), "SoarSpline", sweep: false);
		actorVelocityProxy.Normalize(9.99999993922529E-09);
		float num5 = (float)Math.Acos(Math.Abs(MathUtils.Instance.Clamp(splineMoveComp.SplineDirection.DotProduct(actorVelocityProxy), -1.0, 1.0))) * 57.29578f;
		float num6 = (1f - num5 / 45f) * SoarConfigParams.SoarSplineAccel;
		double num7 = MathUtils.Instance.Clamp(num + (double)(num6 * deltaSeconds), (double)SoarConfigParams.SoarSplineMinSpeed, (double)((SoarBoostOn && currentSplineMoveParams.SoarSprintLimit > 0f) ? currentSplineMoveParams.SoarSprintLimit : currentSplineMoveParams.MaxSoarSplineSpeed));
		actorVelocityProxy.Multiply(num7, TmpVector);
		actorComp.SetActorVelocity(TmpVector);
		if ((double)deltaSeconds > 1E-08)
		{
			splineMoveComp.SplineLocation.Subtraction(actorComp.ActorLocationProxy, TmpVector);
			double num8 = TmpVector.Size();
			double num9 = MathUtils.Instance.RangeClamp(num8, (double)SoarConfigParams.SoarSplinePushCenterDistMin, (double)SoarConfigParams.SoarSplinePushCenterDistMax, (double)SoarConfigParams.SoarSplinePushCenterSpeedMin, (double)SoarConfigParams.SoarSplinePushCenterSpeedMax);
			TmpVector.MultiplyEqual((double)(float)Math.Min(1.0, num9 * (double)deltaSeconds / num8));
			actorComp.MoveComp.MoveCharacter(TmpVector, deltaSeconds, "Soar.Spline.Push");
		}
		if (SoarBoostOn)
		{
			SoarBoost(characterMovement, deltaSeconds);
		}
		if (DebugDraw)
		{
			Vector actorVelocityProxy2 = actorComp.ActorVelocityProxy;
			actorComp.ActorLocationProxy.Addition(actorVelocityProxy2, TmpVector);
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)actorComp.Actor, actorComp.ActorLocation, TmpVector.ToUeVector(false), 100f, redColor, 0f, 10f);
			SoarSplineTargetDirect.Multiply(100.0, TmpVector);
			TmpVector.AdditionEqual(actorComp.ActorLocationProxy);
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)actorComp.Actor, actorComp.ActorLocation, TmpVector.ToUeVector(false), 100f, blueColor, 0f, 10f);
		}
		if (DebugLog)
		{
			_ = actorComp.ActorVelocityProxy;
		}
		return UKuroMovementBPLibrary.KuroSoar(deltaSeconds, characterMovement, currentSplineMoveParams.SoarFriction, 0f, Vector.ZeroVector, Vector.ZeroVector, (SoarBoostOn && currentSplineMoveParams.SoarSprintLimit > 0f) ? currentSplineMoveParams.SoarSprintLimit : currentSplineMoveParams.MaxSoarSplineSpeed);
	}

	private void InterpSoarSplineTargetDirectPlanar(Vector targetDirect, float maxAngle)
	{
		Vector gravityUp = ActorComp.MoveComp.GravityUp;
		double num = gravityUp.DotProduct(targetDirect);
		Vector.VectorPlaneProject(targetDirect, gravityUp, TmpVector2);
		double num2 = TmpVector2.Size();
		bool flag = TmpVector2.Normalize(9.99999993922529E-09);
		Vector.VectorPlaneProject(SoarSplineTargetDirect, gravityUp, TmpVector);
		bool flag2 = TmpVector.Normalize(9.99999993922529E-09);
		if (flag & flag2)
		{
			MathUtils.Instance.SqInterpToVector(TmpVector, TmpVector2, maxAngle, TmpVector);
		}
		else if (flag)
		{
			TmpVector.DeepCopy(TmpVector2);
		}
		TmpVector.Multiply(num2, SoarSplineTargetDirect);
		gravityUp.Multiply(num, TmpVector2);
		SoarSplineTargetDirect.AdditionEqual(TmpVector2);
		SoarSplineTargetDirect.Normalize(9.99999993922529E-09);
	}

	public void SwitchCurrentSoarType(ESoarType newType)
	{
		if (CurrentSoarType != newType)
		{
			CurrentSoarType = newType;
			RefreshSoarMaterialEffect();
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.SoarTypeChange);
		}
	}

	private void RefreshSoarMaterialEffect()
	{
		ActorComp?.CreatureData?.GetPbDataId();
		CharacterBuffComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterBuffComponent>();
		CharacterUnifiedStateComponent component2 = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
		if (component2 != null && component2.MoveState == ECharMoveState.Soar && CurrentSoarType == ESoarType.Roam)
		{
			TagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.XA.遨游中"]);
			component?.AddBuff(613670000L, new AddBuffParam
			{
				InstigatorId = component.CreatureDataId,
				Reason = "CharGlideComp.RefreshSoarMaterialEffect"
			});
		}
		else
		{
			component?.RemoveBuff(613670000L, -1, "CharGlideComp.RefreshSoarMaterialEffect");
			TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.XA.遨游中"]);
		}
	}

	private void RefreshSoarExploreIcon()
	{
		ECharPositionState positionState = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>().PositionState;
		int num = RouletteModel.Instance.ResolveExploreSkillId(RouletteModel.Instance.CurrentExploreSkillId);
		bool flag = positionState == ECharPositionState.Ground && num == 1015;
		if (HasSoarExploreIconTag != flag)
		{
			HasSoarExploreIconTag = flag;
			if (flag)
			{
				TagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.弹射翱翔"]);
			}
			else
			{
				TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.弹射翱翔"]);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterGlideComponent characterGlideComponent = (CharacterGlideComponent)(object)componentTemplate;
		if (characterGlideComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterGlideComponent.MoveComponent == null)
		{
			MoveComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComponent), "MoveComponent"))
		{
			return false;
		}
		if (characterGlideComponent.WeaponComponent == null)
		{
			WeaponComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WeaponComponent), "WeaponComponent"))
		{
			return false;
		}
		if (characterGlideComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (characterGlideComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		if (characterGlideComponent.SplineMoveComp == null)
		{
			SplineMoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SplineMoveComp), "SplineMoveComp"))
		{
			return false;
		}
		if (characterGlideComponent.OnAscentInWindTask == null)
		{
			OnAscentInWindTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnAscentInWindTask), "OnAscentInWindTask"))
		{
			return false;
		}
		if (characterGlideComponent.OnAscentBoostSpecTask == null)
		{
			OnAscentBoostSpecTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnAscentBoostSpecTask), "OnAscentBoostSpecTask"))
		{
			return false;
		}
		SoarBoostOnNormal = characterGlideComponent.SoarBoostOnNormal;
		SoarBoostOnSpec = characterGlideComponent.SoarBoostOnSpec;
		SoarBoostOnInternal = characterGlideComponent.SoarBoostOnInternal;
		DebugLog = characterGlideComponent.DebugLog;
		DebugDraw = characterGlideComponent.DebugDraw;
		SoarBalanceOn = characterGlideComponent.SoarBalanceOn;
		LastNotHitTime = characterGlideComponent.LastNotHitTime;
		if (characterGlideComponent.SoarConfigParams == null)
		{
			SoarConfigParams = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SoarConfigParams), "SoarConfigParams"))
		{
			return false;
		}
		CurrentSoarType = characterGlideComponent.CurrentSoarType;
		OffsetNormalAngle = characterGlideComponent.OffsetNormalAngle;
		OffsetTurnAngle = characterGlideComponent.OffsetTurnAngle;
		if (characterGlideComponent.CurrentSoarNormal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentSoarNormal), "CurrentSoarNormal"))
		{
			return false;
		}
		if (characterGlideComponent.CurrentSoarQuat != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentSoarQuat), "CurrentSoarQuat"))
		{
			return false;
		}
		if (characterGlideComponent.TmpInputDirect != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpInputDirect), "TmpInputDirect"))
		{
			return false;
		}
		if (characterGlideComponent.XaBoostShakeAsset == null)
		{
			XaBoostShakeAsset = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)XaBoostShakeAsset), "XaBoostShakeAsset"))
		{
			return false;
		}
		HasSoarExploreIconTag = characterGlideComponent.HasSoarExploreIconTag;
		InSoarSplineMoveInternal = characterGlideComponent.InSoarSplineMoveInternal;
		JustEnterSoarSplineMove = characterGlideComponent.JustEnterSoarSplineMove;
		if (characterGlideComponent.SoarSplineTargetDirect != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SoarSplineTargetDirect), "SoarSplineTargetDirect"))
		{
			return false;
		}
		EnableAutoFlightInternal = characterGlideComponent.EnableAutoFlightInternal;
		SoarUpDownStateInternal = characterGlideComponent.SoarUpDownStateInternal;
		return true;
	}

	static CharacterGlideComponent()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
	}
}
