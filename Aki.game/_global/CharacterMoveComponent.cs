using System;
using System.Collections.Generic;
using System.Diagnostics;
using Aki.Config;
using Aki.Game.NewWorld.Character.Common.Component.Move;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using Google.Protobuf;
using UnrealEngine;

public class CharacterMoveComponent : BaseMoveComponent, IStaticVariableResetter
{
	private const int MIN_MOVE_SPEED = 20;

	private const float WHIRLPOOL_ARC_FACTOR = 4f;

	private const float GLIDING_CONTROL_OFFSET = 0.3f;

	public const int GLIDING_HEIGHT_THREDHOLD = 250;

	private const int MAX_IN_WATER_SPEED = 800;

	public const int GLIDE_STRENGTH_THREADHOLD = 10;

	private const int SQUARE_MAX_INHERIT_SPEED = 1000000;

	[StaticVariableRuleIgnore]
	private static readonly int[] cannotResponseInputTag;

	[StaticVariableRuleIgnore]
	private static readonly int[] predictMotionNeverCompensateTag;

	[StaticVariableRuleIgnore]
	private static readonly int[] predictMotionDisableTag;

	private const byte PREDICT_MOTION_NEVER_COMPENSATE_MASK = 4;

	private const byte PREDICT_MOTION_ENABLE_MASK = 1;

	private const int JUMP_FRAME_COUNT = 3;

	private const int SLIDE_JUMP_LERP_TIME = 100;

	private const int SLIDE_JUMP_SPEED = 900;

	private const float OVER_VELOCITY_PERCENT = 1.01f;

	private const float BASE_MOVE_INHERIT_TIME = 1.5f;

	private const int TRY_GLIDE_TIME = 500;

	private const int MAX_WALK_FLOOR_ANGLE = 55;

	private const int DEFAULT_MAX_STEP_HEIGHT = 45;

	private const float DEFAULT_STEP_UP_PERCENT = 0.08f;

	private const int DEFAULT_STEP_UP_STANDARD_SPEED = 400;

	private static bool EnableKuroAsyncRootMotionInternal;

	protected CharacterGlideComponent? GlideComp;

	protected CharacterSwimComponent? SwimComp;

	protected CharacterWalkOnWaterComponent? WalkOnWaterComp;

	protected CharacterFloatingComponent? FloatingComp;

	public ForceFallingSpeedCache? ForceFallingSpeedCache;

	protected CharacterSkillComponent? SkillComp;

	protected double LastGlidingControlTime;

	protected BaseAttributeComponent? AttributeComponent;

	protected BaseTagComponent? TagComponent;

	protected BaseDeathComponent? DeathComponent;

	protected int AirInertiaHandler;

	protected readonly List<ITagTask> CanResponseInputTasks = new List<ITagTask>();

	private readonly List<ITagTask> PredictMotionNeverCompensateTasks = new List<ITagTask>();

	private int PredictMotionNeverCompensateCount;

	private int PredictMotionNeverCompensateExtraCount;

	private readonly List<ITagTask> PredictMotionDisableTasks = new List<ITagTask>();

	private int PredictMotionDisableCount;

	private int PredictMotionDisableExtraCount;

	public double LastJumpTime;

	protected double TryGlideTime;

	private readonly WhirlpoolPoint WhirlpoolPoint = new WhirlpoolPoint();

	private bool IsKuroPlanarPhysWalkingEnableInternal;

	private bool IsKuroAsyncRootMotionEnable;

	private float OverrideMaxFallingSpeed;

	protected int GroundedFrame;

	[StaticVariableRuleIgnore]
	protected static readonly Vector TempVelocity;

	[StaticVariableRuleIgnore]
	private static readonly Vector WhirlpoolArcTmp;

	protected Transform? SlideTrans;

	private readonly Quat FacingOffsetStartQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat FacingOffsetStartInvQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat FacingOffsetTargetQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private int StepUpOffCount;

	protected float InitMaxStepHeight = 45f;

	protected float InitStepUpPercent = 0.08f;

	protected float InitStepUpStandardSpeed = 400f;

	private int PerfConditionCachedInstanceId = int.MinValue;

	private EDungeonSubType? PerfConditionCachedSubType;

	private float QuadrupedSpeedRatio = 1f;

	private float LastRequestedMaxSpeed;

	private bool HasRequestedMaxSpeed;

	private bool QuadrupedSpeedRefreshPending;

	[StaticVariableRuleIgnore]
	public static bool EnableKuroAsyncRootMotion
	{
		get
		{
			return EnableKuroAsyncRootMotionInternal;
		}
		set
		{
			EnableKuroAsyncRootMotionInternal = value;
		}
	}

	public override Type[] Dependencies => new Type[1] { typeof(CharacterActorComponent) };

	public float WalkSpeed => CurrentMovementSettings.WalkSpeed;

	public float RunSpeed => CurrentMovementSettings.RunSpeed;

	public float SprintSpeed => CurrentMovementSettings.SprintSpeed;

	public float SwimSpeed => CurrentMovementSettings.NormalSwimSpeed;

	public float FastSwimSpeed => CurrentMovementSettings.FastSwimSpeed;

	public bool IsKuroPlanarPhysWalkingEnable => IsKuroPlanarPhysWalkingEnableInternal;

	public float CharacterWeight => ((UnrealScriptStructProxy)(object)CreatureProperty != (UnrealScriptStructProxy)null) ? CreatureProperty.重量 : 0;

	public bool HasSwimmingBlock
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (CharacterMovement.CustomMovementMode == 1)
			{
				FVector val = CharacterMovement.Kuro_GetBlockDirectWhenMove();
				return val.SizeSquared() > 0f;
			}
			return false;
		}
	}

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	static CharacterMoveComponent()
	{
		cannotResponseInputTag = new int[4]
		{
			GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.被抓取"],
			GameplayTagDefine.EGameplayTagId["功能.功能制作.被击硬直时间"],
			GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"],
			GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.溺水"]
		};
		predictMotionNeverCompensateTag = new int[3]
		{
			GameplayTagDefine.EGameplayTagId["行为状态.位置状态.水中"],
			GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"],
			GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.逻辑.强制更新移动"]
		};
		predictMotionDisableTag = new int[1] { GameplayTagDefine.EGameplayTagId["角色.Common.地区运动状态.花苞抓握"] };
		TempVelocity = Vector.Create();
		WhirlpoolArcTmp = Vector.Create();
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public void SetForceFallingSpeed(FVector speed, int tagId)
	{
		ForceFallingSpeedCache.ForceFallingSpeed.FromUeVector(ref speed);
		double addZ = GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, ForceFallingSpeedCache.ForceFallingSpeed);
		TmpVector.Reset();
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TmpVector, addZ);
		SetForceSpeed((IVector)(object)TmpVector);
		ForceFallingSpeedCache.Tag = tagId;
		ForceFallingSpeedCache.HasForceFallingSpeed = true;
	}

	public override bool ConsumeForceFallingSpeed()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (!ForceFallingSpeedCache.HasForceFallingSpeed)
		{
			return false;
		}
		if (!TagComponent.HasTag(ForceFallingSpeedCache.Tag))
		{
			ForceFallingSpeedCache.HasForceFallingSpeed = false;
			return false;
		}
		if (!AnimComp.HasKuroRootMotion && CharacterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)3))
		{
			double znInGravityForActor = GravityUtils.Instance.GetZnInGravityForActor(ActorComp, ActorComp.ActorVelocityProxy);
			GravityUtils.Instance.SetZnInGravityForActor(ActorComp, ForceFallingSpeedCache.ForceFallingSpeed, (float)znInGravityForActor);
			SetForceSpeed((IVector)(object)ForceFallingSpeedCache.ForceFallingSpeed);
			ForceFallingSpeedCache.HasForceFallingSpeed = false;
			return true;
		}
		return false;
	}

	public void SetOverrideMaxFallingSpeed(float v)
	{
		OverrideMaxFallingSpeed = v;
	}

	public void ResetOverrideMaxFallingSpeed()
	{
		OverrideMaxFallingSpeed = 0f;
	}

	public override void SetMaxSpeed(float newSpeed)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Invalid comparison between Unknown and I4
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Invalid comparison between Unknown and I4
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Invalid comparison between Unknown and I4
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Invalid comparison between Unknown and I4
		LastRequestedMaxSpeed = newSpeed;
		HasRequestedMaxSpeed = true;
		if (OverrideMaxSpeed > 0f)
		{
			newSpeed = OverrideMaxSpeed;
		}
		float? num = AttributeComponent?.GetCurrentValue((EAttributeType)113);
		if (!num.HasValue || num.Value <= 0f)
		{
			num = 10000f;
		}
		num = num.Value / 10000f;
		EMovementMode val = TEnumAsByte<EMovementMode>.op_Implicit(CharacterMovement.MovementMode);
		if ((int)val == 5)
		{
			CharacterMovement.MaxFlySpeed = newSpeed * num.Value;
			return;
		}
		if ((int)val == 3)
		{
			CharacterMovement.MaxWalkSpeed = ((OverrideMaxFallingSpeed > 0f) ? OverrideMaxFallingSpeed : newSpeed) * num.Value;
			return;
		}
		float num2 = (((int)val == 1 || (int)val == 2) ? QuadrupedSpeedRatio : 1f);
		CharacterMovement.MaxWalkSpeed = newSpeed * num.Value * num2;
	}

	protected void OnLand()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		GroundedTimeUe = UGameplayStatics.GetGamePlayTimeSeconds((UObject)(object)ActorComp.Actor);
		GroundedFrame = Time.Instance.Frame;
		if ((int)TEnumAsByte<EKuroNetMode>.op_Implicit(AActor.GetKuroNetMode()) == 1 && ActorComp.IsAutonomousProxy)
		{
			EventSystem.Instance.Emit<Entity>(EEventName.EntityOnLandedPush, ((EntityComponent)this).Entity);
		}
	}

	protected override void OnPositionStateChanged(ECharPositionState oldPositionState, ECharPositionState newPositionState)
	{
		if (oldPositionState == ECharPositionState.Air)
		{
			IsFallingIntoWater = false;
			StopAddMove(AirInertiaHandler);
			AirInertiaHandler = 0;
			if (ActorComp.IsRoleAndCtrlByMe && newPositionState == ECharPositionState.Ground)
			{
				PlayerMotionRequest((MotionType)2);
			}
		}
		switch (newPositionState)
		{
		case ECharPositionState.Water:
		{
			VelocityVector.FromUeVector(ActorComp.ActorVelocityProxy);
			double num = VelocityVector.Size();
			if (num > 800.0)
			{
				VelocityVector.MultiplyEqual(800.0 / num);
				ActorComp?.SetActorVelocity(VelocityVector);
			}
			break;
		}
		case ECharPositionState.Ground:
			if (((EntityComponent)this).Entity.Active && ActorComp.IsAutonomousProxy)
			{
				((EntityComponent)this).Entity.GetComponent<CharacterDamageComponent>()?.FallInjure();
			}
			break;
		case ECharPositionState.Air:
			if (HasBaseMovement && !((ACharacter)ActorComp.Actor).BasedMovement.bRelativeRotation && DeltaBaseMovementSpeed.HasValue)
			{
				AirInertiaHandler = SetAddMoveWorld(DeltaBaseMovementSpeed, 1.5f, BaseMoveComponent.BaseMoveInheritCurve, AirInertiaHandler, null);
			}
			if (DeltaConveyBeltSpeed.HasValue)
			{
				AirInertiaHandler = SetAddMoveWorld(DeltaConveyBeltSpeed, 1.5f, BaseMoveComponent.BaseMoveInheritCurve, AirInertiaHandler, null);
			}
			break;
		case ECharPositionState.Climb:
			break;
		}
	}

	protected void OnStateInherit(Entity? other, bool notInheritMoveAndAnim)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		if (other == null || !((ObjectBase)other).Valid)
		{
			return;
		}
		CharacterMoveComponent component = other.GetComponent<CharacterMoveComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		CharacterInputComponent component2 = other.GetComponent<CharacterInputComponent>();
		CharacterInputComponent component3 = ((EntityComponent)this).Entity.GetComponent<CharacterInputComponent>();
		if (component2 != null && component3 != null)
		{
			InputContinuously autoMovingConfig = component2.GetAutoMovingConfig();
			if (autoMovingConfig.GetAutoMovingState())
			{
				component3.SetAutoMovingConfig(autoMovingConfig);
				autoMovingConfig.ResetAutoMovingState("切人");
			}
			component3.InputDirectSpace = component2.InputDirectSpace;
		}
		((EntityComponent)this).Entity.GetComponent<BaseGravityComponent>()?.SetGravityByPriority(0, (IVector)(object)component.GravityDirect, clearGround: true, -1f, withoutRotate: true);
		((UPawnMovementComponent)CharacterMovement).ConsumeInputVector();
		((UPawnMovementComponent)CharacterMovement).AddInputVector(((UPawnMovementComponent)component.CharacterMovement).GetLastInputVector(), true);
		ActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(component.ActorComp.InputDirectProxy));
		ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)component.ActorComp.InputFacingProxy));
		ActorComp.SetOverrideTurnSpeed(component.ActorComp.OverrideTurnSpeed);
		HasMoveInput = component.HasMoveInput;
		CharacterMovement.LastUpdateVelocity = component.GetLastUpdateVelocity();
		ActorComp.ResetCachedVelocityTime();
		component.ActorComp?.ClearInput(onlyMove: false, clearInputModel: false);
		component2?.ResetMoveVectorCache();
		if (!notInheritMoveAndAnim)
		{
			MoveInherit(component);
			TagInherit(other, component);
		}
	}

	protected void OnTeleportStart(bool b)
	{
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.CreatureData.IsRole() && IsMovingToLocation())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			instance.Warn((ELogModule)85, (ELogAuthor)43, "因传送打断当前移动,设置移动结果失败", (ReadOnlySpan<(string, object)>)buffer);
			StopMoveWithCallback(ELevelEventState.Failure, "CharacterMoveComponent.OnTeleportStart");
		}
	}

	private void MoveInherit(CharacterMoveComponent otherMoveComp)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		IsMoving = otherMoveComp.IsMoving;
		LastJumpTime = otherMoveComp.LastJumpTime;
		TempVelocity.DeepCopy(otherMoveComp.ActorComp.ActorVelocityProxy);
		double num = TempVelocity.SizeSquared();
		if (num > 1000000.0)
		{
			TempVelocity.MultiplyEqual((double)(float)Math.Sqrt(1000000.0 / num));
		}
		BaseTagComponent component = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		if (component == null || !component.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.切人不继承速度"]))
		{
			ForceSpeed.DeepCopy(TempVelocity);
			Speed = (float)Math.Sqrt(GravityUtils.Instance.GetPlanarSizeSquared2dForActor(ActorComp, ForceSpeed));
			ActorComp?.SetActorVelocity(ForceSpeed);
			CharacterMovement.LastUpdateVelocity = otherMoveComp.CharacterMovement.LastUpdateVelocity;
		}
		((EntityComponent)otherMoveComp).Entity.GetComponent<UeMovementTickManageComponent>()?.DumpVelocityCacheInfo("战斗换人");
		if (((ACharacter)otherMoveComp.ActorComp.Actor).BasedMovement.MovementBase == null)
		{
			((ACharacter)ActorComp.Actor).BasedMovement.MovementBase = null;
		}
		FFindFloorResult currentFloor = ((ACharacter)ActorComp.Actor).CharacterMovement.CurrentFloor;
		FFindFloorResult currentFloor2 = ((ACharacter)otherMoveComp.ActorComp.Actor).CharacterMovement.CurrentFloor;
		currentFloor.bBlockingHit = currentFloor2.bBlockingHit;
		currentFloor.bLineTrace = currentFloor2.bLineTrace;
		currentFloor.bWalkableFloor = currentFloor2.bWalkableFloor;
		currentFloor.FloorDist = currentFloor2.FloorDist;
		currentFloor.HitResult = currentFloor2.HitResult;
		currentFloor.LineDist = currentFloor2.LineDist;
		UKuroStaticLibrary.SetBaseAndSaveBaseLocation(CharacterMovement, otherMoveComp.CharacterMovement.GetMovementBase());
	}

	private void TagInherit(Entity other, CharacterMoveComponent otherMoveComp)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		BaseTagComponent component = other.GetComponent<BaseTagComponent>();
		CharacterUnifiedStateComponent component2 = other.GetComponent<CharacterUnifiedStateComponent>();
		if (otherMoveComp.CharacterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)0) || (component != null && component.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.幻象变身中"])))
		{
			ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)1,
				CustomMode = 0,
				Context = "[CharacterMoveComponent.OnStateInherit] MOVE_None"
			});
			return;
		}
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.不继承移动模式"]))
		{
			if (otherMoveComp.CharacterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)1))
			{
				ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = TEnumAsByte<EMovementMode>.op_Implicit(otherMoveComp.CharacterMovement.MovementMode),
					CustomMode = otherMoveComp.CharacterMovement.CustomMovementMode,
					Context = "[CharacterMoveComponent.OnStateInherit.]"
				});
			}
			else
			{
				ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)3,
					CustomMode = 0,
					Context = "[CharacterMoveComponent.OnStateInherit]"
				});
			}
		}
		else if (component2 != null && component2.PositionState == ECharPositionState.MechAllTerrain)
		{
			if (other.GetComponent<CharacterHoverComponent>() != null && other.GetComponent<CharacterJetFlightComponent>() != null)
			{
				ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = TEnumAsByte<EMovementMode>.op_Implicit(otherMoveComp.CharacterMovement.MovementMode),
					CustomMode = otherMoveComp.CharacterMovement.CustomMovementMode,
					Context = "[CharacterMoveComponent.OnStateInherit.MechAllTerrain]"
				});
			}
		}
		else
		{
			if (!(otherMoveComp.CharacterMovement.MovementMode != TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)5)))
			{
				return;
			}
			BaseUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
			if ((unifiedStateComponent == null || unifiedStateComponent.MoveState != ECharMoveState.Roll) && (component2 == null || component2.PositionState != ECharPositionState.Floating) && (component2 == null || component2.PositionState != ECharPositionState.Ride))
			{
				CharacterWalkOnWaterComponent? walkOnWaterComp = WalkOnWaterComp;
				if (walkOnWaterComp == null || !walkOnWaterComp.BlockMoveModeInherit(otherMoveComp.CharacterMovement))
				{
					ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
					{
						Mode = TEnumAsByte<EMovementMode>.op_Implicit(otherMoveComp.CharacterMovement.MovementMode),
						CustomMode = otherMoveComp.CharacterMovement.CustomMovementMode,
						Context = "[CharacterMoveComponent.OnStateInherit]"
					});
				}
			}
		}
	}

	protected void OnSprintTag(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			if (tagId == GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.闪避.前闪"])
			{
				PlayerMotionRequest((MotionType)0);
			}
			else if (tagId == GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.闪避.后闪"])
			{
				PlayerMotionRequest((MotionType)1);
			}
			else if (tagId == GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.闪避.空中前闪"])
			{
				PlayerMotionRequest((MotionType)4);
			}
			else if (tagId == GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.闪避.空中后闪"])
			{
				PlayerMotionRequest((MotionType)5);
			}
		}
	}

	protected void OnEnableWalkOnAirTag(int tagId, bool tagExist)
	{
		CharacterMovement.bKuroWalkOnAir = tagExist;
	}

	protected void OnPredictMotionNeverCompensateTagsChanged(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			PredictMotionNeverCompensateCount++;
		}
		else
		{
			PredictMotionNeverCompensateCount--;
		}
		ApplyPredictMotionNeverCompensate();
	}

	public void AddPredictMotionNeverCompensate()
	{
		PredictMotionNeverCompensateExtraCount++;
		ApplyPredictMotionNeverCompensate();
	}

	public void RemovePredictMotionNeverCompensate()
	{
		if (PredictMotionNeverCompensateExtraCount > 0)
		{
			PredictMotionNeverCompensateExtraCount--;
			ApplyPredictMotionNeverCompensate();
		}
	}

	private void ApplyPredictMotionNeverCompensate()
	{
		if (CharacterMovement != null)
		{
			byte kuroPredictMotionMask = CharacterMovement.KuroPredictMotionMask;
			CharacterMovement.KuroPredictMotionMask = ((PredictMotionNeverCompensateCount + PredictMotionNeverCompensateExtraCount > 0) ? ((byte)(kuroPredictMotionMask | 4)) : ((byte)(kuroPredictMotionMask & -5)));
		}
	}

	protected void OnPredictMotionDisableTagsChanged(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			PredictMotionDisableCount++;
		}
		else
		{
			PredictMotionDisableCount--;
		}
		ApplyPredictMotionDisable();
	}

	public void AddPredictMotionDisable()
	{
		PredictMotionDisableExtraCount++;
		ApplyPredictMotionDisable();
	}

	public void RemovePredictMotionDisable()
	{
		if (PredictMotionDisableExtraCount > 0)
		{
			PredictMotionDisableExtraCount--;
			ApplyPredictMotionDisable();
		}
	}

	private void ApplyPredictMotionDisable()
	{
		if (CharacterMovement != null)
		{
			byte kuroPredictMotionMask = CharacterMovement.KuroPredictMotionMask;
			CharacterMovement.KuroPredictMotionMask = ((PredictMotionDisableCount + PredictMotionDisableExtraCount > 0) ? ((byte)(kuroPredictMotionMask & -2)) : ((byte)(kuroPredictMotionMask | 1)));
		}
	}

	protected void OnVisionMorphBegin(EntityHandle? visionEntity, EntityHandle? roleEntity)
	{
		if ((roleEntity != null && roleEntity.Valid && roleEntity.Id == ((ObjectBase)((EntityComponent)this).Entity).Id) || (visionEntity != null && visionEntity.Valid && visionEntity.Id == ((ObjectBase)((EntityComponent)this).Entity).Id))
		{
			ResetPlanarPhysWalking();
		}
	}

	protected void OnVisionMorphEnd(EntityHandle? roleEntity, EntityHandle? visionEntity)
	{
		if ((roleEntity != null && roleEntity.Valid && roleEntity.Id == ((ObjectBase)((EntityComponent)this).Entity).Id) || (visionEntity != null && visionEntity.Valid && visionEntity.Id == ((ObjectBase)((EntityComponent)this).Entity).Id))
		{
			ResetPlanarPhysWalking();
		}
	}

	protected void OnTeleportComplete(TeleportContext? teleportContext)
	{
		ResetPlanarPhysWalking();
	}

	protected void OnWorldDone()
	{
		ResetPlanarPhysWalking();
	}

	protected void OnRoleGoUp()
	{
		ResetPlanarPhysWalking();
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		base.OnInitData(args);
		ForceFallingSpeedCache = new ForceFallingSpeedCache();
		return true;
	}

	protected override bool OnClear()
	{
		QuadrupedSpeedRatio = 1f;
		LastRequestedMaxSpeed = 0f;
		HasRequestedMaxSpeed = false;
		QuadrupedSpeedRefreshPending = false;
		base.OnClear();
		AnimComp?.ResetExtraBlendSpaceFacingRotation();
		if (JumpDelayTimer != null)
		{
			TimerSystem.Instance.Remove(JumpDelayTimer);
		}
		TempVelocity.Reset();
		MoveController?.Dispose();
		UnInitMovementData();
		return true;
	}

	protected override bool OnStart()
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		AccelerationLerpCurve = ResourceSystem.Instance.GetLoadedAsset<UCurveFloat>("/Game/Aki/Character/Role/Common/Data/Curves/CT_MoveFAcceleration.CT_MoveFAcceleration");
		UCurveFloat? accelerationLerpCurve = AccelerationLerpCurve;
		if (accelerationLerpCurve == null || !((UnrealObject)accelerationLerpCurve).IsValid())
		{
			PreloadModelNew.Instance.CommonAssetElement.PrintDebugInfo();
		}
		AccelerationLerpTime = 0f;
		AccelerationChangeMoveState = ECharMoveState.Other;
		CharacterActorComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return false;
		}
		IsHidden = false;
		ActorComp = component;
		CharacterMovement = ((ACharacter)component.Actor).CharacterMovement;
		Vector gravityDirectInternal = GravityDirectInternal;
		FVector val = CharacterMovement.Kuro_GetGravityDirect();
		gravityDirectInternal.FromUeVector(ref val);
		IsStandardGravityInternal = Math.Abs(GravityDirectInternal.Z + 1.0) < 1E-08;
		if (IsStandardGravityInternal)
		{
			GravityDirectInternal.Set(0.0, 0.0, -1.0);
		}
		GravityDirectInternal.UnaryNegation(GravityUpInternal);
		CharacterMovement.GravityScale = 2f;
		CharacterMovement.bRotationFollowBaseMovement = true;
		CharacterMovement.SetWalkableFloorAngle(55f);
		CharacterMovement.bEnablePhysicsInteraction = false;
		SetKuroPlanarPhysWalking(IsEnablePlanarPhysWalking());
		SetKuroAsyncRootMotion(IsEnableAsyncRootMotion());
		CharacterMovement.KuroPredictMotionMask = 1;
		AnimComp = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		GlideComp = ((EntityComponent)this).Entity.GetComponent<CharacterGlideComponent>();
		SwimComp = ((EntityComponent)this).Entity.GetComponent<CharacterSwimComponent>();
		WalkOnWaterComp = ((EntityComponent)this).Entity.GetComponent<CharacterWalkOnWaterComponent>();
		FloatingComp = ((EntityComponent)this).Entity.GetComponent<CharacterFloatingComponent>();
		AttributeComponent = ((EntityComponent)this).Entity.GetComponent<BaseAttributeComponent>();
		TagComponent = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		DeathComponent = ((EntityComponent)this).Entity.GetComponent<BaseDeathComponent>();
		UnifiedStateComponent = ((EntityComponent)this).Entity.GetComponent<BaseUnifiedStateComponent>();
		SkillComp = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>();
		CapsuleOffset = Vector.Create(0.0, 0.0, (double)(ActorComp.Radius - ActorComp.HalfHeight));
		InitCreatureProperty();
		InitStepUpParams();
		InitMovementData();
		if (ActorComp.Actor.DtBaseMovementSetting == null || (UnrealScriptStructProxy)(object)MovementData == (UnrealScriptStructProxy)null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)58, "以下BP_{Character}没有在蓝图中配置Dt_BaseMovementSetting找对应的蓝图负责人处理", new ReadOnlySpan<(string, object)>(("Character", (object)((UnrealUObject)ActorComp.Actor).GetName())));
		}
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, (Delegate)new Action<ECharMoveState, ECharMoveState>(OnMoveStateChange));
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, (Delegate)new Action<ECharPositionState, ECharPositionState>(OnPositionStateChange));
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharOnDirectionStateChanged, (Delegate)new Action<ECharDirectionState, ECharDirectionState>(OnDirectionStateChange));
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.CharOnLand, OnLand);
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, (Delegate)new Action<Entity, bool>(OnStateInherit));
		EventSystem.Instance.Add<bool>(EEventName.TeleportStart, OnTeleportStart);
		if (IsKuroPlanarPhysWalkingEnableInternal)
		{
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.VisionMorphBegin, (Delegate)new Action<EntityHandle, EntityHandle>(OnVisionMorphBegin));
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.VisionMorphEnd, (Delegate)new Action<EntityHandle, EntityHandle>(OnVisionMorphEnd));
			EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnRoleGoUp, OnRoleGoUp);
			EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
			EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		}
		IsStopInternal = false;
		InitBaseState();
		AttributeComponent?.AddListener((EAttributeType)113, OnSpeedRatioAttributeChanged);
		CannotResponseInputCount = 0;
		for (int i = 0; i < cannotResponseInputTag.Length; i++)
		{
			int num = cannotResponseInputTag[i];
			if (TagComponent != null)
			{
				if (TagComponent.HasTag(num))
				{
					CannotResponseInputCount++;
				}
				CanResponseInputTasks.Add(TagComponent.ListenForTagAddOrRemove(num, OnResponseInputTagsChanged));
			}
		}
		PredictMotionNeverCompensateCount = 0;
		for (int j = 0; j < predictMotionNeverCompensateTag.Length; j++)
		{
			int num2 = predictMotionNeverCompensateTag[j];
			if (TagComponent != null)
			{
				if (TagComponent.HasTag(num2))
				{
					PredictMotionNeverCompensateCount++;
				}
				PredictMotionNeverCompensateTasks.Add(TagComponent.ListenForTagAddOrRemove(num2, OnPredictMotionNeverCompensateTagsChanged));
			}
		}
		ApplyPredictMotionNeverCompensate();
		PredictMotionDisableCount = 0;
		for (int k = 0; k < predictMotionDisableTag.Length; k++)
		{
			int num3 = predictMotionDisableTag[k];
			if (TagComponent != null)
			{
				if (TagComponent.HasTag(num3))
				{
					PredictMotionDisableCount++;
				}
				PredictMotionDisableTasks.Add(TagComponent.ListenForTagAddOrRemove(num3, OnPredictMotionDisableTagsChanged));
			}
		}
		ApplyPredictMotionDisable();
		InitTraceInfo();
		TagComponent.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.闪避.前闪"], OnSprintTag);
		TagComponent.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.闪避.后闪"], OnSprintTag);
		TagComponent.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.闪避.空中前闪"], OnSprintTag);
		TagComponent.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.闪避.空中后闪"], OnSprintTag);
		TagComponent.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["功能.功能制作.开启空中步行状态"], OnEnableWalkOnAirTag);
		InitInputMoveLimit();
		return base.OnStart();
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, (Delegate)new Action<ECharMoveState, ECharMoveState>(OnMoveStateChange));
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, (Delegate)new Action<ECharPositionState, ECharPositionState>(OnPositionStateChange));
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharOnDirectionStateChanged, (Delegate)new Action<ECharDirectionState, ECharDirectionState>(OnDirectionStateChange));
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CharOnLand, OnLand);
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, (Delegate)new Action<Entity, bool>(OnStateInherit));
		if (IsKuroPlanarPhysWalkingEnableInternal)
		{
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.VisionMorphBegin, (Delegate)new Action<EntityHandle, EntityHandle>(OnVisionMorphBegin));
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.VisionMorphEnd, (Delegate)new Action<EntityHandle, EntityHandle>(OnVisionMorphEnd));
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnRoleGoUp, OnRoleGoUp);
			EventSystem.Instance.Remove(EEventName.TeleportComplete, (Delegate)new Action<TeleportContext>(OnTeleportComplete));
			EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		}
		EventSystem.Instance.Remove(EEventName.TeleportStart, (Delegate)new Action<bool>(OnTeleportStart));
		if (EventSystem.Instance.Has(EEventName.WorldDoneAndCloseLoading, InitHandlePbMoveToPoint))
		{
			EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)InitHandlePbMoveToPoint);
		}
		AttributeComponent?.RemoveListener((EAttributeType)113, OnSpeedRatioAttributeChanged);
		for (int i = 0; i < CanResponseInputTasks.Count; i++)
		{
			CanResponseInputTasks[i].EndTask();
		}
		CanResponseInputTasks.Clear();
		IsHidden = false;
		for (int j = 0; j < PredictMotionNeverCompensateTasks.Count; j++)
		{
			PredictMotionNeverCompensateTasks[j].EndTask();
		}
		PredictMotionNeverCompensateTasks.Clear();
		for (int k = 0; k < PredictMotionDisableTasks.Count; k++)
		{
			PredictMotionDisableTasks[k].EndTask();
		}
		PredictMotionDisableTasks.Clear();
		PredictMotionDisableCount = 0;
		PredictMotionDisableExtraCount = 0;
		PredictMotionNeverCompensateCount = 0;
		PredictMotionNeverCompensateExtraCount = 0;
		TagComponent.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.闪避.前闪"], OnSprintTag);
		TagComponent.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.闪避.后闪"], OnSprintTag);
		TagComponent.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.闪避.空中前闪"], OnSprintTag);
		TagComponent.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.闪避.空中后闪"], OnSprintTag);
		IsKuroPlanarPhysWalkingEnableInternal = false;
		return true;
	}

	protected override void OnActivate()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		OnMoveStateChange(ECharMoveState.Stand, ECharMoveState.Run);
		if (CharacterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)2))
		{
			ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)1,
				Context = "[CharacterMoveComponent.OnActivate]"
			});
		}
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		object obj;
		if (component == null)
		{
			obj = null;
		}
		else
		{
			CharacterMoveToPointConfig? pbMoveToPointConfig = component.PbMoveToPointConfig;
			obj = ((pbMoveToPointConfig != null) ? pbMoveToPointConfig.TargetPos : null);
		}
		if (obj != null)
		{
			if (GameModeModel.Instance.WorldDoneAndLoadingClosed)
			{
				InitHandlePbMoveToPoint();
			}
			else if (!EventSystem.Instance.Has(EEventName.WorldDoneAndCloseLoading, InitHandlePbMoveToPoint))
			{
				EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)InitHandlePbMoveToPoint);
			}
		}
	}

	private void InitHandlePbMoveToPoint()
	{
		if (EventSystem.Instance.Has(EEventName.WorldDoneAndCloseLoading, InitHandlePbMoveToPoint))
		{
			EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)InitHandlePbMoveToPoint);
		}
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		object obj;
		if (component == null)
		{
			obj = null;
		}
		else
		{
			CharacterMoveToPointConfig? pbMoveToPointConfig = component.PbMoveToPointConfig;
			obj = ((pbMoveToPointConfig != null) ? pbMoveToPointConfig.TargetPos : null);
		}
		if (obj != null)
		{
			LevelGeneralNetworks.HandleRecvCharacterMoveToPoint(((EntityComponent)this).Entity, component.PbMoveToPointConfig);
		}
	}

	protected override void OnDisable(string reason)
	{
		DeltaTimeSeconds = 0f;
		if (GetWhirlpoolEnable())
		{
			EndWhirlpool("实体Disable");
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		if ((double)delta < 1E-08)
		{
			return;
		}
		base.OnTick(delta);
		if (ActorComp == null || DeathComponent == null || (!WhirlpoolPoint.GetEnable() && DeathComponent.IsDead()))
		{
			return;
		}
		DeltaTimeSeconds = delta * 0.001f;
		MoveController?.UpdateMove(DeltaTimeSeconds);
		if (SpeedLockFrame > 0)
		{
			SpeedLockFrame--;
		}
		if (SpeedLockFrame == 0 && QuadrupedSpeedRefreshPending)
		{
			QuadrupedSpeedRefreshPending = false;
			if (HasRequestedMaxSpeed)
			{
				SetMaxSpeed(LastRequestedMaxSpeed);
			}
		}
		if (IsJump)
		{
			LastJumpTime = Time.Instance.PlayerWorldTime;
			JumpFrameCount--;
		}
		LerpMaxAcceleration();
		UpdateBaseMovement();
		if (IsSpecialMove)
		{
			return;
		}
		if (IsStopInternal)
		{
			Speed = 0f;
		}
		else
		{
			Speed = (float)Math.Sqrt(GravityUtils.Instance.GetPlanarSizeSquared2dForActor(ActorComp, ActorComp.ActorVelocityProxy));
		}
		IsMoving = Speed > 20f;
		if (!ActorComp.IsMoveAutonomousProxy)
		{
			if (CanResponseInput())
			{
				SetInfoVar();
				if (!UeTickManageDefine.EnabledFacingUpdateOnAddMove)
				{
					UpdateFacing();
				}
				CacheVar();
			}
			else
			{
				HasMoveInput = false;
			}
			return;
		}
		UpdateInputOrder();
		BaseUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
		if (unifiedStateComponent != null && ((EntityComponent)unifiedStateComponent).Valid && UnifiedStateComponent.PositionState == ECharPositionState.Air && UnifiedStateComponent.MoveState == ECharMoveState.Other && !AnimComp.HasKuroRootMotion)
		{
			float num = Math.Max(FallingHorizontalMaxSpeed, OverrideMaxFallingSpeed);
			if (Speed > num * 1.01f)
			{
				TempVelocity.DeepCopy(ActorComp.ActorVelocityProxy);
				double addZ = GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, TempVelocity);
				TempVelocity.MultiplyEqual((double)(num / Speed));
				if (TempVelocity.ContainsNaN())
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("velocity", TempVelocity);
					buffer[1] = ("speed", Speed);
					buffer[2] = ("max", num);
					instance.Error((ELogModule)85, (ELogAuthor)6, "Air Speed Limit has NaN", (ReadOnlySpan<(string, object)>)buffer);
				}
				GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TempVelocity, addZ);
				ActorComp.SetActorVelocity(TempVelocity);
				Speed = FallingHorizontalMaxSpeed;
			}
		}
		bool? flag = null;
		if (((EntityComponent)this).Entity.GetTickInterval() > 1)
		{
			CharacterAnimationComponent? animComp = AnimComp;
			if (animComp != null && ((EntityComponent)animComp).Valid && ActorComp.Owner.WasRecentlyRenderedOnScreen(0.2f))
			{
				flag = true;
			}
		}
		Nullable val = null;
		if (flag == true)
		{
			val = AnimComp.GetMeshTransform();
		}
		bool flag2 = false;
		if (CanResponseInput())
		{
			SetInfoVar();
			float pitch = ActorComp.ActorRotationProxy.Pitch;
			if (!UeTickManageDefine.EnabledFacingUpdateOnAddMove)
			{
				UpdateFacing();
			}
			flag2 = flag2 || pitch != ActorComp.ActorRotationProxy.Pitch;
			CacheVar();
		}
		else
		{
			HasMoveInput = false;
		}
		if (WhirlpoolPoint.GetEnable())
		{
			flag2 = UpdateInAreaWhirlpool();
			if (!WhirlpoolPoint.OnTick(DeltaTimeSeconds * (TimeScaleComp?.CurrentTimeScale ?? 1f)))
			{
				EndWhirlpool("时间到了");
			}
		}
		if ((flag == true) & flag2)
		{
			AnimComp.SetModelBuffer(val.Value, delta * CharacterModel.Instance.InverseSelfCenteredTimeDilation);
		}
		OnTickGravityScale();
		if (HasBaseMovement)
		{
			DeltaBaseMovementQuat.RotateVector(ActorComp.InputFacingProxy, TmpVector);
			ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)TmpVector), clearGravityDirect: true);
		}
		if (SundryModel.Instance.SceneCheckOn)
		{
			PrintAnimInstanceMovementInfo();
		}
		UpdateMoveChain();
		if (TryGlideTime != 0.0)
		{
			if (TrySetGlide())
			{
				TryGlideTime = 0.0;
			}
			TryGlideTime = (int)Math.Max(TryGlideTime - (double)delta, 0.0);
		}
	}

	protected override bool CalcHasMoveInput()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (base.CalcHasMoveInput())
		{
			return true;
		}
		UCharacterMovementComponent characterMovement = CharacterMovement;
		Nullable val = ((characterMovement != null) ? new Nullable(characterMovement.MovementMode) : ((Nullable)null));
		TEnumAsByte<EMovementMode> val2 = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6);
		if (!val.HasValue || val.GetValueOrDefault() != val2 || (characterMovement.CustomMovementMode != 18 && characterMovement.CustomMovementMode != 16))
		{
			return false;
		}
		CharacterInputComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterInputComponent>();
		return (component?.IsJumpPressing ?? false) ^ (component?.IsDropPressing ?? false);
	}

	protected bool ContainsTag(int tag)
	{
		return TagComponent?.HasTag(tag) ?? false;
	}

	public void JumpRelease()
	{
		BaseUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
		if (unifiedStateComponent != null && unifiedStateComponent.PositionState == ECharPositionState.Floating)
		{
			Entity entity = ((EntityComponent)this).Entity;
			if (entity != null)
			{
				entity.GetComponent<CharacterFloatingComponent>()?.JumpRelease();
			}
		}
		else
		{
			((ACharacter)ActorComp.Actor).StopJumping();
		}
	}

	protected bool JumpCheck()
	{
		if (!CanResponseInput() || ContainsTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止跳跃"]))
		{
			return false;
		}
		BaseUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
		if (unifiedStateComponent == null || unifiedStateComponent.PositionState != ECharPositionState.Ground)
		{
			BaseUnifiedStateComponent? unifiedStateComponent2 = UnifiedStateComponent;
			if (unifiedStateComponent2 == null)
			{
				return false;
			}
			return unifiedStateComponent2.PositionState == ECharPositionState.Ski;
		}
		return true;
	}

	public override bool CanJumpPress()
	{
		if (GroundedFrame > Time.Instance.Frame - 2)
		{
			return false;
		}
		CharacterSkillComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>();
		ECharPositionState? eCharPositionState = UnifiedStateComponent?.PositionState;
		ECharMoveState? eCharMoveState = UnifiedStateComponent?.MoveState;
		switch (eCharPositionState)
		{
		case ECharPositionState.Ground:
		case ECharPositionState.Climb:
		case ECharPositionState.Ski:
			if (component == null || !((EntityComponent)component).Valid || component.CheckJumpCanInterrupt())
			{
				return JumpCheck();
			}
			return false;
		case ECharPositionState.Air:
			if (eCharMoveState == ECharMoveState.Glide)
			{
				return Time.Instance.WorldTime - LastGlidingControlTime > 0.30000001192092896;
			}
			eCharMoveState.GetValueOrDefault();
			_ = 22;
			return true;
		case ECharPositionState.RailSlide:
		case ECharPositionState.Floating:
		case ECharPositionState.MechAllTerrain:
		case ECharPositionState.BudClimbing:
			return true;
		case ECharPositionState.Water:
			return eCharMoveState == ECharMoveState.Diving;
		default:
			return false;
		}
	}

	public override bool CanWalkPress()
	{
		BaseUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
		if (unifiedStateComponent == null)
		{
			return false;
		}
		return unifiedStateComponent.PositionState == ECharPositionState.Ground;
	}

	protected void LimitMaxSpeed()
	{
		VelocityVector.FromUeVector(ActorComp.ActorVelocityProxy);
		double num = VelocityVector.Size();
		float? num2 = CurrentMovementSettings?.SprintSpeed;
		if (num > (double?)num2)
		{
			VelocityVector.MultiplyEqual((double)num2.Value / num);
			ActorComp?.SetActorVelocity(VelocityVector);
		}
	}

	protected void OnJump()
	{
		CharacterAnimationComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		if (component != null && ((EntityComponent)component).Valid && component.MainAnimInstance != null)
		{
			component.MainAnimInstance.Montage_Stop(0f, (UAnimMontage)null);
		}
		JumpFrameCount = 3;
		AnimComp.OnJump();
		EventSystem.Instance.Emit(EEventName.OnCharJump, ((ObjectBase)((EntityComponent)this).Entity).Id);
	}

	public void OnDropPress()
	{
		BaseUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
		if (unifiedStateComponent != null && unifiedStateComponent.PositionState == ECharPositionState.Floating)
		{
			((EntityComponent)this).Entity.GetComponent<CharacterFloatingComponent>()?.CtrlPress();
		}
	}

	public void OnDropRelease()
	{
		BaseUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
		if (unifiedStateComponent != null && unifiedStateComponent.PositionState == ECharPositionState.Floating)
		{
			((EntityComponent)this).Entity.GetComponent<CharacterFloatingComponent>()?.CtrlRelease();
		}
	}

	public virtual void JumpPress()
	{
		if (CheckInHit() || !CanJumpPress())
		{
			return;
		}
		CharacterFloatingComponent? floatingComp = FloatingComp;
		if (floatingComp != null && floatingComp.IsFloating)
		{
			((EntityComponent)this).Entity.GetComponent<CharacterFloatingComponent>()?.JumpPressInAir();
			TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]);
			CharacterSkillComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>();
			if (component != null && ((EntityComponent)component).Valid && component.CurrentSkill != null)
			{
				component.StopGroup1Skill("悬浮跳跃打断技能");
			}
			OnJump();
			PlayerMotionRequest((MotionType)3);
			return;
		}
		ECharPositionState? eCharPositionState = UnifiedStateComponent?.PositionState;
		bool flag = eCharPositionState == ECharPositionState.Ground;
		bool flag2 = eCharPositionState == ECharPositionState.Climb;
		if (flag | flag2)
		{
			TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]);
			CharacterSkillComponent component2 = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>();
			if (component2 != null && ((EntityComponent)component2).Valid && component2.CurrentSkill != null)
			{
				component2.StopGroup1Skill("跳跃打断技能");
				LimitMaxSpeed();
			}
			OnJump();
			if (flag)
			{
				PlayerMotionRequest((MotionType)3);
			}
			return;
		}
		if (eCharPositionState == ECharPositionState.Air)
		{
			if (JumpPressInAir())
			{
				return;
			}
		}
		else if (eCharPositionState == ECharPositionState.Ski)
		{
			if (JumpPressInSki())
			{
				return;
			}
		}
		else if (eCharPositionState == ECharPositionState.RailSlide)
		{
			if (JumpPressInRailSlide())
			{
				return;
			}
		}
		else if (eCharPositionState == ECharPositionState.BudClimbing && JumpPressInBudClimbing())
		{
			return;
		}
		if (!TrySetGlide())
		{
			TryGlideTime = 500.0;
		}
	}

	protected bool CheckInHit()
	{
		if (TagComponent != null && (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击"]) || TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.被击硬直时间"])))
		{
			return true;
		}
		return false;
	}

	protected bool JumpPressInAir()
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		if (CheckInHit())
		{
			return false;
		}
		ECharMoveState? eCharMoveState = UnifiedStateComponent?.MoveState;
		if (eCharMoveState == ECharMoveState.Glide)
		{
			CharacterGlideComponent? glideComp = GlideComp;
			if (glideComp != null && ((EntityComponent)glideComp).Valid)
			{
				GlideComp.ExitGlideState("MoveComp");
				LastGlidingControlTime = Time.Instance.WorldTime;
			}
			return true;
		}
		if (eCharMoveState == ECharMoveState.Slide)
		{
			Vector tempVelocity = TempVelocity;
			FVector val = CharacterMovement.Kuro_GetBlockDirectWhenMove();
			tempVelocity.FromUeVector(ref val);
			CharacterAnimationComponent? animComp = AnimComp;
			if (animComp != null && ((EntityComponent)animComp).Valid)
			{
				if (SlideTrans == null)
				{
					SlideTrans = Transform.Create();
				}
				MathUtils.Instance.LookRotationUpFirst(TempVelocity, GravityUp, (object)TmpQuat);
				SlideTrans.Set((IVector)(object)ActorComp.ActorLocationProxy, (IQuat)(object)TmpQuat, (IVector)(object)ActorComp.ActorScaleProxy);
				AnimComp.SetTransformWithModelBuffer(SlideTrans.ToUeTransform(), 100f);
			}
			GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, TempVelocity);
			if (!TempVelocity.Normalize(9.99999993922529E-09))
			{
				TempVelocity.DeepCopy(ActorComp.ActorForwardProxy);
			}
			TempVelocity.MultiplyEqual(900.0 / TempVelocity.Size());
			ActorComp?.SetActorVelocity(TempVelocity);
			OnJump();
			ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)3,
				Context = "[CharacterMoveComponent.JumpPressInAir]"
			});
			PlayerMotionRequest((MotionType)3);
			return true;
		}
		return false;
	}

	protected bool JumpPressInSki()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		if (CheckInHit())
		{
			return false;
		}
		CharacterSlideComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterSlideComponent>();
		if (!(EntityComponent)(object)component)
		{
			return false;
		}
		UCharacterMovementComponent? characterMovement = CharacterMovement;
		Nullable val = ((characterMovement != null) ? new Nullable(characterMovement.MovementMode) : ((Nullable)null));
		TEnumAsByte<EMovementMode> val2 = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6);
		if (val.HasValue && !(val.GetValueOrDefault() != val2))
		{
			UCharacterMovementComponent? characterMovement2 = CharacterMovement;
			if (((characterMovement2 != null) ? new byte?(characterMovement2.CustomMovementMode) : ((byte?)null)) == 8)
			{
				TempVelocity.FromUeVector(ActorComp.ActorForwardProxy);
				CharacterAnimationComponent? animComp = AnimComp;
				if (animComp != null && ((EntityComponent)animComp).Valid)
				{
					if (SlideTrans == null)
					{
						SlideTrans = Transform.Create();
					}
					MathUtils.Instance.LookRotationUpFirst(TempVelocity, component.SlideForward, (object)TmpQuat);
					SlideTrans.Set((IVector)(object)ActorComp.ActorLocationProxy, (IQuat)(object)TmpQuat, (IVector)(object)ActorComp.ActorScaleProxy);
					AnimComp.SetTransformWithModelBuffer(SlideTrans.ToUeTransform(), 100f);
				}
				GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, TempVelocity);
				if (!TempVelocity.Normalize(9.99999993922529E-09))
				{
					TempVelocity.DeepCopy(ActorComp.ActorForwardProxy);
				}
				TempVelocity.MultiplyEqual((double)(float)Math.Sqrt(GravityUtils.Instance.GetPlanarSizeSquared2dForActor(ActorComp, ActorComp.ActorVelocityProxy)));
				ActorComp?.SetActorVelocity(TempVelocity);
				OnJump();
				component.OnJump();
				PlayerMotionRequest((MotionType)3);
				return true;
			}
		}
		return false;
	}

	protected bool JumpPressInRailSlide()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (CheckInHit())
		{
			return false;
		}
		CharacterRailSlideComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterRailSlideComponent>();
		if (!(EntityComponent)(object)component)
		{
			return false;
		}
		UCharacterMovementComponent? characterMovement = CharacterMovement;
		Nullable val = ((characterMovement != null) ? new Nullable(characterMovement.MovementMode) : ((Nullable)null));
		TEnumAsByte<EMovementMode> val2 = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6);
		if (val.HasValue && !(val.GetValueOrDefault() != val2))
		{
			UCharacterMovementComponent? characterMovement2 = CharacterMovement;
			if (((characterMovement2 != null) ? new byte?(characterMovement2.CustomMovementMode) : ((byte?)null)) == 12)
			{
				component.OnJump();
				return true;
			}
		}
		return false;
	}

	protected bool JumpPressInBudClimbing()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (CheckInHit())
		{
			return false;
		}
		CharacterBudClimbingComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterBudClimbingComponent>();
		if (!(EntityComponent)(object)component)
		{
			return false;
		}
		UCharacterMovementComponent? characterMovement = CharacterMovement;
		Nullable val = ((characterMovement != null) ? new Nullable(characterMovement.MovementMode) : ((Nullable)null));
		TEnumAsByte<EMovementMode> val2 = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6);
		if (val.HasValue && !(val.GetValueOrDefault() != val2))
		{
			UCharacterMovementComponent? characterMovement2 = CharacterMovement;
			if (((characterMovement2 != null) ? new byte?(characterMovement2.CustomMovementMode) : ((byte?)null)) == 20)
			{
				component.OnJump();
				return true;
			}
		}
		return false;
	}

	public bool TrySetGlide()
	{
		BaseUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
		if (unifiedStateComponent == null || unifiedStateComponent.PositionState != ECharPositionState.Air)
		{
			return false;
		}
		ECharMoveState moveState = UnifiedStateComponent.MoveState;
		if (moveState == ECharMoveState.Glide || moveState == ECharMoveState.Slide)
		{
			return false;
		}
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.滑翔禁止"]))
		{
			return false;
		}
		if (Time.Instance.WorldTime - LastGlidingControlTime > 0.30000001192092896)
		{
			if (!(GetHeightAboveGround() > 250f))
			{
				BaseTagComponent? tagComponent2 = TagComponent;
				if (tagComponent2 == null || !tagComponent2.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为改变.跳跃进滑翔"]))
				{
					goto IL_0149;
				}
			}
			if (FormationAttributeController.Instance.GetValue(EFormationAttributeId.Strength) > 10f)
			{
				CharacterSkillComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>();
				if (component != null && ((EntityComponent)component).Valid && component.CurrentSkill != null)
				{
					if (!component.CheckGlideCanInterrupt())
					{
						return false;
					}
					component.StopGroup1Skill("滑翔打断技能");
					LimitMaxSpeed();
				}
				CharacterGlideComponent? glideComp = GlideComp;
				if (glideComp != null && ((EntityComponent)glideComp).Valid)
				{
					GlideComp.EnterGlideState("MoveComp");
					StopAddMove(AirInertiaHandler);
					AirInertiaHandler = 0;
					LastGlidingControlTime = Time.Instance.WorldTime;
				}
				return true;
			}
		}
		goto IL_0149;
		IL_0149:
		return false;
	}

	protected void PlayerMovementInput(FVectorDouble inputDirect)
	{
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		CharacterActionComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterActionComponent>();
		if (component != null && component.GetSitDownState())
		{
			return;
		}
		CharacterSkillComponent skillComp = SkillComp;
		if (skillComp != null && ((EntityComponent)skillComp).Valid && ContainsTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中.全身动作"]) && !ContainsTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.摇荡"]))
		{
			if (!CanResponseInput() || !skillComp.IsMainSkillReadyEnd || inputDirect.SizeSquared() < 1E-08 || ContainsTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.禁止移动打断技能"]))
			{
				return;
			}
			skillComp.StopGroup1Skill("移动打断技能");
		}
		ECharPositionState? eCharPositionState = UnifiedStateComponent?.PositionState;
		if (eCharPositionState.HasValue)
		{
			switch (eCharPositionState.GetValueOrDefault())
			{
			case ECharPositionState.Ground:
			{
				TsBaseCharacter actor = ActorComp.Actor;
				FVectorDouble val = inputDirect;
				CharacterAnimationComponent? animComp = AnimComp;
				((APawn)actor).D_AddMovementInput(val, (animComp != null && ((EntityComponent)animComp).Valid) ? AnimComp.GetWalkRunMix() : 1f, false);
				break;
			}
			case ECharPositionState.Air:
				((APawn)ActorComp.Actor).D_AddMovementInput(inputDirect, 1f, false);
				break;
			case ECharPositionState.Water:
				((APawn)ActorComp.Actor).D_AddMovementInput(inputDirect, 1f, false);
				break;
			case ECharPositionState.Climb:
				break;
			}
		}
	}

	protected void UpdateInputOrder()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (CanResponseInput())
		{
			PlayerMovementInput(ActorComp.InputDirect);
		}
	}

	public void SmoothCharacterRotationByValue(float pitch, float yaw, float roll, float speed, float deltaTimeSeconds, string context = "Movement.SmoothCharacterRotationByValue")
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (LockedRotation)
		{
			return;
		}
		TmpRotator.Pitch = pitch;
		TmpRotator.Yaw = yaw;
		TmpRotator.Roll = roll;
		Rotator actorRotationProxy = ActorComp.ActorRotationProxy;
		if (!TmpRotator.Equals(actorRotationProxy, 0.0001f))
		{
			if (IsStandardGravity)
			{
				MathUtils.Instance.RotatorInterpConstantTo(actorRotationProxy, TmpRotator, deltaTimeSeconds, speed, TmpRotator);
			}
			else
			{
				GravityUtils.Instance.RotatorInterpConstantToForActor(ActorComp, actorRotationProxy, TmpRotator, deltaTimeSeconds, speed, TmpRotator);
			}
			ActorComp.SetActorRotationWithPriority(TmpRotator.ToUeRotator(), context, ESetRotationPriority.Movement);
		}
	}

	public int SetAddMoveSpeed(FVectorDouble speed, int? handler = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		FRotator actorRotation = ActorComp.ActorRotation;
		FVector val = FVectorDouble.op_Implicit(ref speed);
		FVector val2 = actorRotation.RotateVector(ref val);
		FVectorDouble value = FVectorDouble.op_Implicit(ref val2);
		return SetAddMoveWorld(value, -1f, null, handler, null);
	}

	public void SetAddMoveSpeedWithMesh(USkeletalMeshComponent mesh, FVectorDouble speed)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (mesh == null)
		{
			Log.Instance.Error((ELogModule)23, (ELogAuthor)14, "[CharacterMoveComponent.SetAddMoveSpeedWithMesh] 叠加位移失败，mesh为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int? handler = (VelocityAdditionMapByMesh.ContainsKey((UMeshComponent)(object)mesh) ? VelocityAdditionMapByMesh[(UMeshComponent)(object)mesh] : 0);
		FRotator actorRotation = ActorComp.ActorRotation;
		FVector val = FVectorDouble.op_Implicit(ref speed);
		FVector val2 = actorRotation.RotateVector(ref val);
		FVectorDouble value = FVectorDouble.op_Implicit(ref val2);
		handler = SetAddMoveWorld(value, -1f, null, handler, null);
		if (handler.HasValue)
		{
			VelocityAdditionMapByMesh[(UMeshComponent)(object)mesh] = handler.Value;
		}
	}

	public int SetAddMove(FVectorDouble speed, float timeLength, UCurveFloat? curve = null, int? handler = null, EVelocityCurveType? velocityCurveType = null, float? velocityCurveMin = null, float? velocityCurveMax = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		FRotator actorRotation = ActorComp.ActorRotation;
		FVector val = FVectorDouble.op_Implicit(ref speed);
		FVector val2 = actorRotation.RotateVector(ref val);
		FVectorDouble value = FVectorDouble.op_Implicit(ref val2);
		return SetAddMoveWorld(value, timeLength, curve, handler, null, velocityCurveType.GetValueOrDefault(), velocityCurveMin.GetValueOrDefault(), velocityCurveMax ?? 1f);
	}

	public override void SetAddMoveWithMesh(UMeshComponent mesh, FVectorDouble speed, float timeLength, UCurveFloat? curve = null)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (mesh == null)
		{
			Log.Instance.Error((ELogModule)23, (ELogAuthor)14, "[CharacterMoveComponent.SetAddMoveWithMesh] 叠加位移失败，mesh为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int? handler = (VelocityAdditionMapByMesh.ContainsKey(mesh) ? VelocityAdditionMapByMesh[mesh] : 0);
		FRotator actorRotation = ActorComp.ActorRotation;
		FVector val = FVectorDouble.op_Implicit(ref speed);
		FVector val2 = actorRotation.RotateVector(ref val);
		FVectorDouble value = FVectorDouble.op_Implicit(ref val2);
		handler = SetAddMoveWorld(value, timeLength, curve, handler, null);
		if (handler.HasValue)
		{
			VelocityAdditionMapByMesh[mesh] = handler.Value;
		}
	}

	public void SetGravityScale(float scaleUp, float scaleDown, float scaleTop, float velocityTop, float duration, bool forceVelocityZero, Entity attacker)
	{
		if ((!(Math.Abs(scaleUp - 1f) < 0.0001f) || !(Math.Abs(scaleDown - 1f) < 0.0001f) || !(Math.Abs(scaleTop - 1f) < 0.0001f)) && !(duration <= 0f))
		{
			CurrentGravityScale.ScaleUp = scaleUp;
			CurrentGravityScale.ScaleDown = scaleDown;
			CurrentGravityScale.ScaleTop = scaleTop;
			CurrentGravityScale.VelocityTop = velocityTop;
			CurrentGravityScale.Duration = duration;
			CurrentGravityScale.ElapsedTime = 0f;
			CurrentGravityScale.ForceVelocityZero = forceVelocityZero;
			CurrentGravityScale.Enable = true;
		}
	}

	public FVector GetLastUpdateVelocity()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return CharacterMovement.GetLastUpdateVelocity();
	}

	protected bool UpdateSkillRotation()
	{
		if (!(EntityComponent)(object)SkillComp)
		{
			return false;
		}
		if (((EntityComponent)SkillComp).Active && SkillComp.UpdateAllSkillRotator(DeltaTimeSeconds))
		{
			return true;
		}
		return false;
	}

	protected void UpdateFacing()
	{
		if (!CanUpdateMovingRotation())
		{
			UpdateSkillRotation();
			return;
		}
		CharacterActionComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterActionComponent>();
		if (component != null && component.GetSitDownState())
		{
			return;
		}
		if (ActorComp.OverrideTurnSpeed.GetValueOrDefault() != 0f)
		{
			if (ContainsTag(MonsterDefine.LevitationPitchTrackingTagId))
			{
				UpdateLevitationRotation((IRotator)(object)ActorComp.InputRotatorProxy, ActorComp.OverrideTurnSpeed.Value, DeltaTimeSeconds, clearMeshRotationBuffer: false, "Movement.UpdateFacing", influenceByTimeDilation: true, !ActorComp.IsMoveAutonomousProxy);
			}
			else
			{
				SmoothCharacterRotation((IRotator)(object)ActorComp.InputRotatorProxy, ActorComp.OverrideTurnSpeed.Value, DeltaTimeSeconds, clearMeshRotationBuffer: false, "Movement.UpdateFacing");
			}
			ActorComp.SetOverrideTurnSpeed(null);
		}
		else
		{
			if (UpdateSkillRotation() || !IsInputDrivenCharacter || AnimComp.BattleIdleEndTime > 0f)
			{
				return;
			}
			BaseUnifiedStateComponent unifiedStateComponent = UnifiedStateComponent;
			if (unifiedStateComponent != null && ((EntityComponent)unifiedStateComponent).Valid)
			{
				ECharPositionState positionState = unifiedStateComponent.PositionState;
				if (ContainsTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中.全身动作"]))
				{
					return;
				}
				if (ActorComp.UseControllerRotation)
				{
					UpdateUsingControllerRotation();
					return;
				}
				switch (positionState)
				{
				case ECharPositionState.Ground:
					UpdateGroundedRotation();
					break;
				case ECharPositionState.Air:
					if (unifiedStateComponent.MoveState == ECharMoveState.WalkOnAir)
					{
						UpdateGroundedRotation();
					}
					else
					{
						UpdateInAirRotation();
					}
					break;
				case ECharPositionState.Floating:
					UpdateGroundedRotation();
					break;
				}
			}
			else
			{
				UpdateGroundedRotation();
			}
		}
	}

	public void GetUpdateFacingOffset(float deltaTime, Quat outQuat)
	{
		outQuat.Reset();
		float deltaTimeSeconds = DeltaTimeSeconds;
		bool captureFacingMode = CaptureFacingMode;
		DeltaTimeSeconds = deltaTime;
		CaptureFacingMode = true;
		HasCapturedFacing = false;
		ActorComp.ActorRotationProxy.Quaternion(FacingOffsetStartQuat);
		try
		{
			UpdateFacing();
		}
		finally
		{
			DeltaTimeSeconds = deltaTimeSeconds;
			CaptureFacingMode = captureFacingMode;
		}
		if (HasCapturedFacing)
		{
			CapturedFacingRotator.Quaternion(FacingOffsetTargetQuat);
			FacingOffsetStartQuat.Inverse(FacingOffsetStartInvQuat);
			FacingOffsetStartInvQuat.Multiply(FacingOffsetTargetQuat, outQuat);
		}
	}

	protected override float SpeedScaled(float speed)
	{
		if (TimeScaleComp == null)
		{
			return speed;
		}
		return speed * TimeScaleComp.CurrentTimeScale * ((EntityComponent)ActorComp).TimeDilation;
	}

	public override bool CanMove()
	{
		if (base.CanMove())
		{
			return !ContainsTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.被击硬直时间"]);
		}
		return false;
	}

	protected void OnSpeedRatioAttributeChanged(EAttributeType attribute, float newValue, float oldValue)
	{
		ECharMoveState? newMoveState = UnifiedStateComponent?.MoveState;
		CharacterMoveComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.ResetMaxSpeed(newMoveState);
		}
	}

	protected void OnResponseInputTagsChanged(int tagId, bool tagExists)
	{
		if (tagExists)
		{
			if (CannotResponseInputCount == 0)
			{
				HasMoveInput = false;
				CharacterFloatingComponent? floatingComp = FloatingComp;
				if (floatingComp != null && ((EntityComponent)floatingComp).Valid)
				{
					FloatingComp.HasFloatingMoveInput = false;
				}
			}
			CannotResponseInputCount++;
		}
		else
		{
			CannotResponseInputCount--;
		}
	}

	public void SetChain(float length, Vector? centerLocation = null)
	{
		if (length < 0f)
		{
			ConfigChainLengthSquared = -1.0;
		}
		else
		{
			ConfigChainLengthSquared = length * length;
		}
		if (centerLocation != null)
		{
			ChainCenter.FromUeVector(centerLocation);
		}
		else
		{
			ChainCenter.FromUeVector(ActorComp.GetInitLocation());
		}
	}

	public void UpdateMoveChain()
	{
		if (!(ConfigChainLengthSquared < 0.0))
		{
			CurrentChainLengthSquared = Math.Max(CurrentChainLengthSquared, ConfigChainLengthSquared);
			ChainCenter.Subtraction(ActorComp.ActorLocationProxy, TempVelocity);
			GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, TempVelocity);
			double num = TempVelocity.SizeSquared();
			if (num > CurrentChainLengthSquared)
			{
				TempVelocity.MultiplyEqual((double)(((float)Math.Sqrt(num) - (float)Math.Sqrt(CurrentChainLengthSquared)) / (float)Math.Sqrt(num)));
				MoveCharacter(TempVelocity, DeltaTimeSeconds);
			}
			else if (num > ConfigChainLengthSquared)
			{
				CurrentChainLengthSquared = num;
			}
		}
	}

	public void PlayerMotionRequest(MotionType type)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		PlayerMotionRequest val = PlayerMotionRequest.Create();
		val.Motion = type;
		Net.Instance.Call((ERequestMessageId)19131, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
	}

	private bool UpdateInAreaWhirlpool()
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		int needTagId = WhirlpoolPoint.GetNeedTagId();
		if (needTagId != 0)
		{
			BaseTagComponent? tagComponent = TagComponent;
			if (tagComponent == null || !tagComponent.HasTag(needTagId))
			{
				return false;
			}
		}
		float num = MathUtils.Instance.Clamp(WhirlpoolPoint.GetAlpha(), 0f, 1f);
		Vector velocityAdditionDestination = BaseMoveComponent.VelocityAdditionDestination;
		Vector.Lerp(WhirlpoolPoint.BeginLocation, WhirlpoolPoint.ToLocation, (double)num, velocityAdditionDestination);
		float arcHeight = WhirlpoolPoint.GetArcHeight();
		if (arcHeight != 0f)
		{
			float num2 = 4f * arcHeight * num * (1f - num);
			GravityDirect.Multiply((double)(0f - num2), WhirlpoolArcTmp);
			velocityAdditionDestination.AdditionEqual(WhirlpoolArcTmp);
		}
		ActorComp.SetActorLocation(velocityAdditionDestination.ToUeVector(false), "移动.被吸引");
		return true;
	}

	public void BeginWhirlpool(int id, float moveTime, Vector location, Vector beginLocation, float duration = -1f, EVelocityCurveType curveType = EVelocityCurveType.None, bool cancelByHit = true, int needTagId = 0, UCurveFloat? curveAsset = null, float arcHeight = 0f)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		if (needTagId != 0)
		{
			BaseTagComponent? tagComponent = TagComponent;
			if (tagComponent == null || !tagComponent.HasTag(needTagId))
			{
				return;
			}
		}
		CharacterMovement.GravityScale = 0f;
		((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>().SetMoveState(ECharMoveState.KnockUp);
		ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)3,
			Context = "[CharacterMoveComponent.BeginWhirlpool]"
		});
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null)
		{
			UCapsuleComponent capsuleComponent = ((ACharacter)actorComp.Actor).CapsuleComponent;
			if (((capsuleComponent != null) ? new bool?(((UnrealObject)capsuleComponent).IsValid()) : ((bool?)null)) == true)
			{
				CollisionUtils.Instance.SetCollisionResponseToPawn(((ACharacter)ActorComp.Actor).CapsuleComponent, EPawnChannel.All, (ECollisionResponse)0);
			}
		}
		SetForceFallingSpeed(Vector.ZeroVector, GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.击飞"]);
		WhirlpoolPoint.Begin(id, moveTime, location, beginLocation, duration, curveType, cancelByHit, needTagId, curveAsset, arcHeight);
		((EntityComponent)this).Entity.GetComponent<CharacterHitComponent>().ActiveStiff(-1f);
	}

	public void EndWhirlpool(string reason)
	{
		CharacterMovement.GravityScale = 2f;
		WhirlpoolPoint.OnEnd();
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null)
		{
			UCapsuleComponent capsuleComponent = ((ACharacter)actorComp.Actor).CapsuleComponent;
			if (((capsuleComponent != null) ? new bool?(((UnrealObject)capsuleComponent).IsValid()) : ((bool?)null)) == true)
			{
				CollisionUtils.Instance.SetCollisionResponseToPawn(((ACharacter)ActorComp.Actor).CapsuleComponent, EPawnChannel.All, (ECollisionResponse)2);
			}
		}
		if (UnifiedStateComponent != null && UnifiedStateComponent.PositionState != ECharPositionState.Air)
		{
			((EntityComponent)this).Entity.GetComponent<CharacterHitComponent>().DeActiveStiff("EndWhirlpool");
		}
	}

	public bool GetWhirlpoolEnable()
	{
		return WhirlpoolPoint.GetEnable();
	}

	public bool GetWhirlpoolCancelByHit()
	{
		return WhirlpoolPoint.GetCancelByHit();
	}

	public int GetWhirlpoolId()
	{
		return WhirlpoolPoint.GetId();
	}

	public bool CompareWhirlpoolPriority(float moveTime)
	{
		return moveTime < WhirlpoolPoint.GetMoveTime();
	}

	public void UpdateWhirlpoolLocation(Vector location)
	{
		WhirlpoolPoint.UpdateLocation(location);
	}

	protected void InitStepUpParams()
	{
		if (CharacterMovement != null)
		{
			InitMaxStepHeight = CharacterMovement.MaxStepHeight;
			InitStepUpPercent = CharacterMovement.StepUpDeltaPrecent;
			InitStepUpStandardSpeed = CharacterMovement.StepUpStandardSpeed;
		}
	}

	public void SetStepUpParamsRecord(bool reset)
	{
		if (reset)
		{
			StepUpOffCount--;
			if (StepUpOffCount == 0)
			{
				ResetStepUpParams();
			}
		}
		else
		{
			StepUpOffCount++;
			if (StepUpOffCount == 1)
			{
				SetStepUpParams();
			}
		}
	}

	protected void SetStepUpParams()
	{
		if (CharacterMovement != null)
		{
			CharacterMovement.StepUpDeltaPrecent = 1f;
			CharacterMovement.StepUpStandardSpeed = 1f;
		}
	}

	protected void ResetStepUpParams()
	{
		if (CharacterMovement != null)
		{
			CharacterMovement.StepUpDeltaPrecent = InitStepUpPercent;
			CharacterMovement.StepUpStandardSpeed = InitStepUpStandardSpeed;
		}
	}

	public void SetStepHeight(float value)
	{
		if (CharacterMovement != null)
		{
			CharacterMovement.MaxStepHeight = value;
		}
	}

	public void ResetStepHeight()
	{
		if (CharacterMovement != null)
		{
			CharacterMovement.MaxStepHeight = InitMaxStepHeight;
		}
	}

	public void SetWalkableFloorAngle(float value)
	{
		if (CharacterMovement != null)
		{
			CharacterMovement.SetWalkableFloorAngle(value);
		}
	}

	public void ResetWalkableFloorAngle()
	{
		if (CharacterMovement != null)
		{
			CharacterMovement.SetWalkableFloorAngle(MovementData.WalkableFloorAngle);
		}
	}

	public void SetKuroPlanarPhysWalking(bool enable)
	{
		IsKuroPlanarPhysWalkingEnableInternal = enable;
		CharacterMovement.SetKuroPlanarPhysWalking(enable);
	}

	public void ResetPlanarPhysWalking()
	{
		CharacterMovement.bKuroPlanarNeedFindFloor = true;
	}

	public void TryJumpInFreeRunning()
	{
		BaseUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
		if (unifiedStateComponent != null && unifiedStateComponent.PositionState == ECharPositionState.Ground)
		{
			OnJump();
			PlayerMotionRequest((MotionType)3);
			return;
		}
		BaseUnifiedStateComponent? unifiedStateComponent2 = UnifiedStateComponent;
		if (unifiedStateComponent2 != null && unifiedStateComponent2.PositionState == ECharPositionState.Ski)
		{
			JumpPressInSki();
		}
	}

	public bool IsOnGroundOrOnWater()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		BaseUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
		if (unifiedStateComponent != null && unifiedStateComponent.PositionState == ECharPositionState.Ground)
		{
			return true;
		}
		if (CharacterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6) && CharacterMovement.CustomMovementMode == 5)
		{
			return true;
		}
		return false;
	}

	[Conditional("DEBUG")]
	private void UpdateKuroAsyncRootMotion()
	{
	}

	public void SetKuroAsyncRootMotion(bool enable)
	{
		IsKuroAsyncRootMotionEnable = enable;
		CharacterMovement.SetKuroAsyncRootMotion(enable);
		Log.Instance.Info((ELogModule)85, (ELogAuthor)58, "设置Kuro异步RootMotion", new ReadOnlySpan<(string, object)>(("enable", (object)enable)));
	}

	private bool CheckPerformanceOptimizationCondition()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		if (instanceId != PerfConditionCachedInstanceId)
		{
			PerfConditionCachedInstanceId = instanceId;
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
			int? num;
			if (!config.HasValue)
			{
				num = null;
			}
			else
			{
				InstanceDungeon valueOrDefault = config.GetValueOrDefault();
				num = valueOrDefault.InstSubType;
			}
			PerfConditionCachedSubType = (EDungeonSubType?)num;
		}
		if (PerfConditionCachedSubType == EDungeonSubType.DangoAbyss && DangoAbyssModel.Instance.IsPlanarDungeon())
		{
			return true;
		}
		if (PerfConditionCachedSubType == EDungeonSubType.PhantomArena)
		{
			return true;
		}
		return false;
	}

	private bool IsEnablePlanarPhysWalking()
	{
		if (CheckPerformanceOptimizationCondition())
		{
			return true;
		}
		return false;
	}

	private bool IsEnableAsyncRootMotion()
	{
		if (!EnableKuroAsyncRootMotion)
		{
			return false;
		}
		if (CheckPerformanceOptimizationCondition())
		{
			return true;
		}
		return false;
	}

	public void SetMovementData(SMovementSetting_State movementData, bool refresh = false)
	{
		MovementData = movementData;
		UCharacterMovementComponent? characterMovement = CharacterMovement;
		if (characterMovement != null)
		{
			characterMovement.SetWalkableFloorAngle(MovementData.WalkableFloorAngle);
		}
		if (refresh)
		{
			RefreshMovementSettingByCurrentState();
		}
	}

	private void InitInputMoveLimit()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (UKuroStaticLibrary.IsObjectClassByName((UObject)(object)AnimComp?.MainAnimInstance, CharacterNameDefines.Instance.ABP_BASERUNANIMAL))
		{
			MaxMoveDegree = MovementData.CustomSetting00.Standing.ControllerRotationSpeedSetting.最大角度差;
		}
	}

	private void InitMovementData()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		DefaultMovementData = DataTableUtil.GetDataTableRow<SMovementSetting_State>(ActorComp.Actor.DtBaseMovementSetting, ((object)CharacterNameDefines.Instance.NORMAL/*cast due to constrained. prefix*/).ToString());
		MovementData = DefaultMovementData;
		List<SMovementSetting_State> dataTableAllRowFromTable = DataTableUtil.GetDataTableAllRowFromTable<SMovementSetting_State>(ActorComp.Actor.DtBaseMovementSetting);
		for (int i = 0; i < dataTableAllRowFromTable.Count; i++)
		{
			SMovementSetting_State sMovementSetting_State = dataTableAllRowFromTable[i];
			if (!(sMovementSetting_State.EnableTag.TagName == FName.NAME_None))
			{
				MovementDataMap[GameplayTagExtensions.TagId(sMovementSetting_State.EnableTag)] = sMovementSetting_State;
				BaseTagComponent? tagComponent = TagComponent;
				if (tagComponent != null && tagComponent.HasTag(GameplayTagExtensions.TagId(sMovementSetting_State.EnableTag)))
				{
					MovementData = sMovementSetting_State;
				}
				TagComponent?.AddTagAddOrRemoveListener(GameplayTagExtensions.TagId(sMovementSetting_State.EnableTag), OnMovementDataTagChanged);
			}
		}
		UCharacterMovementComponent? characterMovement = CharacterMovement;
		if (characterMovement != null)
		{
			characterMovement.SetWalkableFloorAngle(MovementData.WalkableFloorAngle);
		}
	}

	private void UnInitMovementData()
	{
		foreach (KeyValuePair<int, SMovementSetting_State> item in MovementDataMap)
		{
			TagComponent?.RemoveTagAddOrRemoveListener(item.Key, OnMovementDataTagChanged);
		}
		MovementDataMap.Clear();
	}

	private void OnMovementDataTagChanged(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			MovementData = (MovementDataMap.ContainsKey(tagId) ? MovementDataMap[tagId] : null);
		}
		else if ((UnrealScriptStructProxy)(object)MovementData == (UnrealScriptStructProxy)(object)(MovementDataMap.ContainsKey(tagId) ? MovementDataMap[tagId] : null))
		{
			MovementData = DefaultMovementData;
		}
		UCharacterMovementComponent? characterMovement = CharacterMovement;
		if (characterMovement != null)
		{
			characterMovement.SetWalkableFloorAngle(MovementData.WalkableFloorAngle);
		}
		OnPositionStateChange(ECharPositionState.Ground, ECharPositionState.Ground);
	}

	public new static void CreateStaticDefaultValue()
	{
		BaseMoveComponent.CreateStaticDefaultValue();
		EnableKuroAsyncRootMotionInternal = true;
	}

	public new static void ResetStaticDefaultValue()
	{
		BaseMoveComponent.ResetStaticDefaultValue();
		EnableKuroAsyncRootMotionInternal = false;
		BaseMoveComponent.BaseMoveInheritCurveInternal = null;
	}

	public void SetQuadrupedSpeedRatio(float ratio)
	{
		ratio = (float.IsFinite(ratio) ? Math.Clamp(ratio, 0.01f, 1f) : 1f);
		if (Math.Abs(QuadrupedSpeedRatio - ratio) < 0.0001f)
		{
			return;
		}
		QuadrupedSpeedRatio = ratio;
		if (SpeedLockFrame > 0)
		{
			QuadrupedSpeedRefreshPending = true;
			return;
		}
		QuadrupedSpeedRefreshPending = false;
		UCharacterMovementComponent? characterMovement = CharacterMovement;
		if (characterMovement != null && ((UnrealObject)characterMovement).IsValid() && HasRequestedMaxSpeed)
		{
			SetMaxSpeed(LastRequestedMaxSpeed);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterMoveComponent characterMoveComponent = (CharacterMoveComponent)(object)componentTemplate;
		if (characterMoveComponent.GlideComp == null)
		{
			GlideComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GlideComp), "GlideComp"))
		{
			return false;
		}
		if (characterMoveComponent.SwimComp == null)
		{
			SwimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SwimComp), "SwimComp"))
		{
			return false;
		}
		if (characterMoveComponent.WalkOnWaterComp == null)
		{
			WalkOnWaterComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WalkOnWaterComp), "WalkOnWaterComp"))
		{
			return false;
		}
		if (characterMoveComponent.FloatingComp == null)
		{
			FloatingComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FloatingComp), "FloatingComp"))
		{
			return false;
		}
		if (characterMoveComponent.ForceFallingSpeedCache == null)
		{
			ForceFallingSpeedCache = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ForceFallingSpeedCache), "ForceFallingSpeedCache"))
		{
			return false;
		}
		if (characterMoveComponent.SkillComp == null)
		{
			SkillComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillComp), "SkillComp"))
		{
			return false;
		}
		LastGlidingControlTime = characterMoveComponent.LastGlidingControlTime;
		if (characterMoveComponent.AttributeComponent == null)
		{
			AttributeComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AttributeComponent), "AttributeComponent"))
		{
			return false;
		}
		if (characterMoveComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (characterMoveComponent.DeathComponent == null)
		{
			DeathComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DeathComponent), "DeathComponent"))
		{
			return false;
		}
		AirInertiaHandler = characterMoveComponent.AirInertiaHandler;
		if (characterMoveComponent.CanResponseInputTasks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CanResponseInputTasks), "CanResponseInputTasks"))
		{
			return false;
		}
		if (characterMoveComponent.PredictMotionNeverCompensateTasks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PredictMotionNeverCompensateTasks), "PredictMotionNeverCompensateTasks"))
		{
			return false;
		}
		PredictMotionNeverCompensateCount = characterMoveComponent.PredictMotionNeverCompensateCount;
		PredictMotionNeverCompensateExtraCount = characterMoveComponent.PredictMotionNeverCompensateExtraCount;
		if (characterMoveComponent.PredictMotionDisableTasks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PredictMotionDisableTasks), "PredictMotionDisableTasks"))
		{
			return false;
		}
		PredictMotionDisableCount = characterMoveComponent.PredictMotionDisableCount;
		PredictMotionDisableExtraCount = characterMoveComponent.PredictMotionDisableExtraCount;
		LastJumpTime = characterMoveComponent.LastJumpTime;
		TryGlideTime = characterMoveComponent.TryGlideTime;
		if (characterMoveComponent.WhirlpoolPoint != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WhirlpoolPoint), "WhirlpoolPoint"))
		{
			return false;
		}
		IsKuroPlanarPhysWalkingEnableInternal = characterMoveComponent.IsKuroPlanarPhysWalkingEnableInternal;
		IsKuroAsyncRootMotionEnable = characterMoveComponent.IsKuroAsyncRootMotionEnable;
		OverrideMaxFallingSpeed = characterMoveComponent.OverrideMaxFallingSpeed;
		GroundedFrame = characterMoveComponent.GroundedFrame;
		if (characterMoveComponent.SlideTrans == null)
		{
			SlideTrans = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SlideTrans), "SlideTrans"))
		{
			return false;
		}
		if (characterMoveComponent.FacingOffsetStartQuat != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FacingOffsetStartQuat), "FacingOffsetStartQuat"))
		{
			return false;
		}
		if (characterMoveComponent.FacingOffsetStartInvQuat != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FacingOffsetStartInvQuat), "FacingOffsetStartInvQuat"))
		{
			return false;
		}
		if (characterMoveComponent.FacingOffsetTargetQuat != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FacingOffsetTargetQuat), "FacingOffsetTargetQuat"))
		{
			return false;
		}
		StepUpOffCount = characterMoveComponent.StepUpOffCount;
		InitMaxStepHeight = characterMoveComponent.InitMaxStepHeight;
		InitStepUpPercent = characterMoveComponent.InitStepUpPercent;
		InitStepUpStandardSpeed = characterMoveComponent.InitStepUpStandardSpeed;
		PerfConditionCachedInstanceId = characterMoveComponent.PerfConditionCachedInstanceId;
		PerfConditionCachedSubType = characterMoveComponent.PerfConditionCachedSubType;
		QuadrupedSpeedRatio = characterMoveComponent.QuadrupedSpeedRatio;
		LastRequestedMaxSpeed = characterMoveComponent.LastRequestedMaxSpeed;
		HasRequestedMaxSpeed = characterMoveComponent.HasRequestedMaxSpeed;
		QuadrupedSpeedRefreshPending = characterMoveComponent.QuadrupedSpeedRefreshPending;
		return true;
	}
}
