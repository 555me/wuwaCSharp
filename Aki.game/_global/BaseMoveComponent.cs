using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

public class BaseMoveComponent : EntityComponent, IStaticVariableResetter
{
	protected static UCurveFloat? BaseMoveInheritCurveInternal;

	public const string PROFILE_KEY = "CharacterMoveComponent_GetHeightAboveGround";

	public const float ROTATION_AIM = 1500f;

	public const float HEIGHT_DETECT = 500f;

	public const float ROTATABLE_THREADHOLD = 0.5f;

	public const float ROOT_MOTION_ROTATION_BLEND_DURATION = 0.25f;

	public const float ROOT_MOTION_ROTATION_BLEND_MAX_START_SPEED = 1200f;

	public const float BASE_MOVEMENT_VELOCITY_RATE = 0.2f;

	public const int SPEED_LOCK_FRAME = 5;

	public const float INVALID_FORCE_SPEED = -100000000f;

	public const bool OPEN_DEBUG = false;

	public const float DEFAULT_MAX_FALLING_VELOCITY_2D = 700f;

	public const float DEFAULT_AIR_CONTROL = 0.05f;

	public const int WALK_OFF_LEDGE_DELAY_FRAME = 1;

	protected bool IsInputDrivenCharacter;

	public CharacterActorComponent? ActorComp;

	public UCharacterMovementComponent? CharacterMovement;

	protected CharacterAnimationComponent? AnimComp;

	protected PawnTimeScaleComponent? TimeScaleComp;

	protected MoveToLocationController? MoveControllerInternal;

	public bool HasMoveInput;

	public bool ForceExitStateStop;

	public bool IsMoving;

	public float Speed;

	public bool IsSpecialMove;

	public bool NeedRootMotionWhenAttached;

	protected bool CanMoveWithDistanceInternal = true;

	protected bool CanMoveFromInputInternal = true;

	private readonly HashSet<string> InputMovementLocks = new HashSet<string>();

	protected float DeltaTimeSeconds;

	public float JumpUpRate = 1f;

	protected double ConfigChainLengthSquared = -1.0;

	protected double CurrentChainLengthSquared;

	protected readonly Vector ChainCenter = Vector.Create();

	private readonly Vector ChainTempPredicted = Vector.Create();

	private readonly Vector ChainTempToCenter = Vector.Create();

	public int RootMotionAfterTickId = -1;

	public readonly Vector LastFrameAnimRootMotionRotateAxis = Vector.Create();

	public float LastFrameAnimRootMotionRotateSpeed;

	protected readonly Vector ForceSpeed = Vector.Create(-100000000.0, -100000000.0, -100000000.0);

	public Vector Acceleration = Vector.Create();

	protected readonly Vector PreviousVelocity = Vector.Create();

	protected readonly Vector TmpVector = Vector.Create();

	protected readonly Vector TmpVector2 = Vector.Create();

	protected readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	protected readonly Quat TmpQuat2 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	protected readonly Quat TmpQuat3 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	protected readonly Quat TmpQuat4 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	protected readonly Quat TmpQuat5 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	protected readonly Rotator TmpRotator = Rotator.Create();

	protected readonly Rotator TmpRotator2 = Rotator.Create();

	protected readonly Rotator TmpRotator3 = Rotator.Create();

	private readonly Rotator LevitationTargetRotation = Rotator.Create();

	private int LevitationTargetRotationFrame = -1;

	protected float PreviousAimYaw;

	public float AimYawRate;

	protected float RootMotionRotationBlendFromSpeed = -1f;

	protected float RootMotionRotationBlendElapsed;

	public bool IsFallingIntoWater;

	protected int JumpFrameCount;

	protected float CharHeightAboveGround = -1f;

	protected float CharHeightAboveGroundDetectHeight = -1f;

	protected float CharHeightAboveWater = -1f;

	protected float CharHeightAboveWaterDetectHeight = -1f;

	protected SEntityProperty? CreatureProperty;

	protected SMovementSetting_State? DefaultMovementData;

	protected Dictionary<int, SMovementSetting_State> MovementDataMap = new Dictionary<int, SMovementSetting_State>();

	public SMovementSetting_State? MovementData;

	private SMovementSetting? CurrentMovementSettingsInternal;

	public readonly RotationSetting CurrentMovementRotationSetting = new RotationSetting();

	protected BaseUnifiedStateComponent? UnifiedStateComponent;

	public bool HasBaseMovement;

	protected Nullable OldMovementMode;

	protected bool IsHidden;

	public bool HasDeltaBaseMovementData;

	public Nullable DeltaBaseMovementOffset;

	public Nullable DeltaBaseMovementSpeed;

	public Nullable DeltaConveyBeltSpeed;

	public Quat DeltaBaseMovementQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private AActor? BasedMovementActor;

	public BasePlatform? BasePlatform;

	protected bool IsLockedRotation;

	private readonly HashSet<string> RotationLocks = new HashSet<string>();

	protected bool CaptureFacingMode;

	protected bool HasCapturedFacing;

	protected readonly Rotator CapturedFacingRotator = Rotator.Create();

	protected int SpeedLockFrame;

	protected float OverrideMaxSpeed;

	protected readonly Vector VelocityVector = Vector.Create();

	protected bool IsStopInternal;

	protected SMovementSetting? DebugMovementSetting;

	protected bool UseDebugMovementSetting;

	protected int WalkOffCount;

	private int PerchEdgeDirectionCount;

	protected int CannotResponseInputCount;

	protected Vector? CapsuleOffset;

	protected UTraceSphereElement? SphereTrace;

	protected UTraceSphereElement? WaterSphereTrace;

	public ECharMoveState? AccelerationChangeMoveState;

	protected UCurveFloat? AccelerationLerpCurve;

	protected float DefaultFallingHorizontalMaxSpeed = 700f;

	protected float FallingHorizontalMaxSpeed = 700f;

	protected float DesireMaxAccelerationLerpTime;

	protected float MaxAccelerationLerpTime;

	private bool IsNeedDelayCheckWalkOffLedge;

	private int WalkOffLedgeCheckFrame;

	protected float TurnRate = 1f;

	public bool IsRegionMoveMode;

	protected readonly Vector GravityDirectInternal = Vector.Create(0.0, 0.0, -1.0);

	protected readonly Vector GravityUpInternal = Vector.Create(0.0, 0.0, 1.0);

	protected bool IsStandardGravityInternal = true;

	protected TimerHandle? JumpDelayTimer;

	public float GroundedTimeUe;

	protected int VelocityAdditionIncId = 1;

	protected static Vector VelocityAdditionTotal;

	protected static Vector VelocityAdditionDestination;

	protected readonly Dictionary<int, VelocityAddition> VelocityAdditionMap = new Dictionary<int, VelocityAddition>();

	protected readonly Dictionary<UMeshComponent, int> VelocityAdditionMapByMesh = new Dictionary<UMeshComponent, int>();

	protected Nullable AddMoveOffset;

	protected Rotator AddMoveRotation = Rotator.Create();

	public GravityScale? CurrentGravityScale;

	private bool HasInputPrevFrame;

	private readonly List<IMoveDebugToggle> DebugToggles = new List<IMoveDebugToggle>();

	private bool DebugLog;

	private bool DebugDraw;

	protected Dictionary<string, bool> PauseLocks = new Dictionary<string, bool>();

	protected float MaxMoveDegree;

	protected float InputScale = 1f;

	protected static UCurveFloat? BaseMoveInheritCurve
	{
		get
		{
			if (BaseMoveInheritCurveInternal == null)
			{
				BaseMoveInheritCurveInternal = ResourceSystem.Instance.GetLoadedAsset<UCurveFloat>("/Game/Aki/Character/BaseCharacter/Curves/CURVE_HorizontalVelocity.CURVE_HorizontalVelocity");
			}
			return BaseMoveInheritCurveInternal;
		}
	}

	public bool IsJump => JumpFrameCount > 0;

	public SMovementSetting_State? DefaultMovementDataReadonly => DefaultMovementData;

	public SMovementSetting? CurrentMovementSettings
	{
		get
		{
			return CurrentMovementSettingsInternal;
		}
		protected set
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Expected Obj, but got Unknown
			if (CurrentMovementSettingsInternal != value)
			{
				CurrentMovementSettingsInternal = value;
				CurrentMovementRotationSetting.UpdateSettings(value.ControllerRotationSpeedSetting);
				if (CharacterMovement != null)
				{
					UCharacterMovementComponent? characterMovement = CharacterMovement;
					FKuroMovementSetting val = new FKuroMovementSetting
					{
						Acceleration = value.Acceleration,
						ControllerRotationSpeed = value.ControllerRotationSpeed,
						ControllerRotationSpeedSetting = new FKuroMovementRotationSetting(value.ControllerRotationSpeedSetting.最大旋转速度, value.ControllerRotationSpeedSetting.最大角度差, value.ControllerRotationSpeedSetting.最小旋转速度, value.ControllerRotationSpeedSetting.最小角度差, (int)TEnumAsByte<EBaseCurveType>.op_Implicit(value.ControllerRotationSpeedSetting.渐变曲线.CurveType), value.ControllerRotationSpeedSetting.渐变曲线.N),
						FastSwimSpeed = value.FastSwimSpeed,
						GroundFriction = value.GroundFriction,
						MovementCurve = value.MovementCurve,
						NormalSwimSpeed = value.NormalSwimSpeed,
						RotationRateCurve = value.RotationRateCurve,
						RunSpeed = value.RunSpeed,
						SprintSpeed = value.SprintSpeed,
						SwingAcceleration = value.SwingAcceleration,
						SwingSpeed = value.SwingSpeed,
						WalkSpeed = value.WalkSpeed
					};
					characterMovement.SetKuroMovementSettings(ref val);
				}
			}
		}
	}

	public Vector GravityDirect => GravityDirectInternal;

	public Vector GravityUp
	{
		get
		{
			if (GravityUpInternal.Equals(Vector.ZeroVectorProxy, 9.999999747378752E-05))
			{
				Log.Instance.Error((ELogModule)85, (ELogAuthor)4, "GravityUp is zero", default(ReadOnlySpan<(string, object)>));
				return Vector.UpVectorProxy;
			}
			return GravityUpInternal;
		}
	}

	public bool IsStandardGravity => IsStandardGravityInternal;

	public float AccelerationLerpTime
	{
		get
		{
			return DesireMaxAccelerationLerpTime;
		}
		set
		{
			DesireMaxAccelerationLerpTime = value;
			MaxAccelerationLerpTime = value;
		}
	}

	public bool LockedRotation
	{
		get
		{
			if (!IsLockedRotation)
			{
				return RotationLocks.Count > 0;
			}
			return true;
		}
	}

	public bool FallingIntoWater
	{
		get
		{
			return IsFallingIntoWater;
		}
		set
		{
			IsFallingIntoWater = value;
		}
	}

	public bool CanMoveFromInput
	{
		get
		{
			return CanMoveFromInputInternal;
		}
		set
		{
			CanMoveFromInputInternal = value;
		}
	}

	public MoveToLocationController MoveController
	{
		get
		{
			if (MoveControllerInternal == null)
			{
				MoveControllerInternal = new MoveToLocationController(((EntityComponent)this).Entity);
			}
			return MoveControllerInternal;
		}
	}

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedTickInternal => true;

	static BaseMoveComponent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public Vector ClampOffsetByChain(Vector offset)
	{
		if (ConfigChainLengthSquared < 0.0)
		{
			return offset;
		}
		double num = Math.Sqrt(ConfigChainLengthSquared);
		Vector chainTempPredicted = ChainTempPredicted;
		ActorComp.ActorLocationProxy.Addition(offset, chainTempPredicted);
		Vector chainTempToCenter = ChainTempToCenter;
		ChainCenter.Subtraction(chainTempPredicted, chainTempToCenter);
		GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, chainTempToCenter);
		double num2 = chainTempToCenter.SizeSquared();
		if (num2 > ConfigChainLengthSquared)
		{
			double num3 = Math.Sqrt(num2);
			double num4 = num3 - num;
			chainTempToCenter.MultiplyEqual(num4 / num3);
			offset.AdditionEqual(chainTempToCenter);
		}
		return offset;
	}

	public void SetForceSpeed(IVector speed)
	{
		if (VectorExtension.ContainsNaN(speed))
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)6, "SetForceSpeed Contains NaN", new ReadOnlySpan<(string, object)>(("speed", (object)speed)));
		}
		ForceSpeed.DeepCopy(speed);
		if (ActorComp != null)
		{
			ActorComp.SetActorVelocity(ForceSpeed);
			ActorComp.ResetCachedVelocityTime();
		}
	}

	public void SetGravityDirectWithoutRotate(IVector v)
	{
		SetGravityDirectWithoutRotateByNumber(((IVector2D)v).X, ((IVector2D)v).Y, v.Z);
	}

	public void SetGravityDirectWithoutRotateByNumber(double x, double y, double z)
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		TmpVector.X = x;
		TmpVector.Y = y;
		TmpVector.Z = z;
		if (TmpVector.Normalize(9.99999993922529E-09) && !GravityDirectInternal.Equals(TmpVector, 9.999999747378752E-05))
		{
			IsStandardGravityInternal = MathUtils.Instance.IsNearlyEqual(TmpVector.Z, -1.0, (double?)null);
			if (IsStandardGravityInternal)
			{
				GravityDirectInternal.Set(0.0, 0.0, -1.0);
			}
			else
			{
				GravityDirectInternal.DeepCopy(TmpVector);
			}
			GravityDirectInternal.UnaryNegation(GravityUpInternal);
			if (CharacterMovement != null)
			{
				CharacterMovement.Kuro_SetGravityDirect(GravityDirectInternal.ToUeVectorOld());
			}
			ActorComp.ResetGravityRelatedCachedTime();
			EventSystem.Instance.EmitWithTarget<Vector, bool>(((EntityComponent)this).Entity, EEventName.CharGravityDirectChanged, GravityDirect, IsStandardGravity);
			EventSystem.Instance.Emit<Entity, Vector, bool>(EEventName.AnyCharGravityDirectChanged, ((EntityComponent)this).Entity, GravityDirect, IsStandardGravity);
		}
	}

	public void SetGravityDirectByNumber(double x, double y, double z, bool clearGround = true, float overrideSmoothTime = -1f, bool clearInput = true)
	{
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		TmpVector.X = x;
		TmpVector.Y = y;
		TmpVector.Z = z;
		if (!TmpVector.Normalize(9.99999993922529E-09) || GravityDirectInternal.Equals(TmpVector, 9.999999747378752E-05))
		{
			return;
		}
		float timeLength = (float)((overrideSmoothTime > 0f) ? ((double)overrideSmoothTime) : (Math.Acos(Vector.DotProduct(GravityDirectInternal, TmpVector)) / Math.PI * 500.0));
		Quat.FindBetween(GravityDirectInternal, TmpVector, TmpQuat);
		IsStandardGravityInternal = MathUtils.Instance.IsNearlyEqual(TmpVector.Z, -1.0, (double?)null);
		if (IsStandardGravityInternal)
		{
			GravityDirectInternal.Set(0.0, 0.0, -1.0);
		}
		else
		{
			GravityDirectInternal.DeepCopy(TmpVector);
		}
		GravityDirectInternal.UnaryNegation(GravityUpInternal);
		if (CharacterMovement != null)
		{
			CharacterMovement.Kuro_SetGravityDirect(GravityDirectInternal.ToUeVectorOld());
			if (clearGround)
			{
				BaseUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
				if (unifiedStateComponent != null && unifiedStateComponent.PositionState == ECharPositionState.Ground)
				{
					ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
					{
						Mode = (EMovementMode)3,
						Context = "[BaseMoveComponent.SetGravityDirectByNumber]"
					});
				}
			}
		}
		if (ActorComp.ActorUpProxy.DotProduct(TmpVector) > -0.9999)
		{
			TmpQuat.RotateVector(Vector.UpVectorProxy, TmpVector);
			TmpQuat.Multiply(ActorComp.ActorQuatProxy, TmpQuat2);
			TmpQuat2.Rotator(TmpRotator);
			if (AnimComp != null)
			{
				AnimComp.SetLocationAndRotatorWithModelBuffer(ActorComp.ActorLocationProxy.ToUeVector(false), TmpRotator.ToUeRotator(), timeLength, "SetGravity");
			}
			else
			{
				ActorComp.SetActorRotation(TmpRotator.ToUeRotator(), "SetGravity", sweep: false);
			}
			if (clearInput)
			{
				CharacterActorComponent? actorComp = ActorComp;
				if (actorComp != null && actorComp.IsRoleAndCtrlByMe)
				{
					CharacterInputComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterInputComponent>();
					if (component == null || component.InputDirectSpace != EInputDirectSpace.Relative)
					{
						TmpQuat.RotateVector(ActorComp.InputDirectProxy, TmpVector);
						ActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(TmpVector), clearGravityDirect: true);
						TmpQuat.RotateVector(ActorComp.InputFacingProxy, TmpVector);
						ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)TmpVector), clearGravityDirect: true);
						goto IL_0312;
					}
				}
				ActorComp.ClearInput();
			}
		}
		else if (clearInput)
		{
			ActorComp.ClearInput();
		}
		goto IL_0312;
		IL_0312:
		ActorComp.ResetGravityRelatedCachedTime();
		EventSystem.Instance.EmitWithTarget<Vector, bool>(((EntityComponent)this).Entity, EEventName.CharGravityDirectChanged, GravityDirect, IsStandardGravity);
		EventSystem.Instance.Emit<Entity, Vector, bool>(EEventName.AnyCharGravityDirectChanged, ((EntityComponent)this).Entity, GravityDirect, IsStandardGravity);
	}

	public void SetGravityDirect(IVector v)
	{
		SetGravityDirectByNumber(((IVector2D)v).X, ((IVector2D)v).Y, v.Z);
	}

	public void SetGravityDirect(Vector v)
	{
		SetGravityDirectByNumber(v.X, v.Y, v.Z);
	}

	public void SetFallingHorizontalMaxSpeed(float v)
	{
		FallingHorizontalMaxSpeed = v;
	}

	public void ClearFallingHorizontalMaxSpeed()
	{
		FallingHorizontalMaxSpeed = DefaultFallingHorizontalMaxSpeed;
	}

	protected override bool OnInit()
	{
		IsStandardGravityInternal = true;
		GravityDirectInternal.Set(0.0, 0.0, -1.0);
		GravityUpInternal.Set(0.0, 0.0, 1.0);
		return true;
	}

	protected override bool OnStart()
	{
		TimeScaleComp = ((EntityComponent)this).Entity.GetComponent<PawnTimeScaleComponent>();
		return true;
	}

	public void SetUseDebugMovementSetting(bool newSelect)
	{
		UseDebugMovementSetting = newSelect;
	}

	public void SetDebugMovementSetting(SMovementSetting newSetting)
	{
		DebugMovementSetting = newSetting;
	}

	public void ApplyDebugMovementSetting()
	{
		CurrentMovementSettings = DebugMovementSetting;
	}

	protected void ResetMovementSettingByDirectionState(ECharDirectionState? newDirectionState)
	{
		if (newDirectionState.HasValue)
		{
			switch (newDirectionState.GetValueOrDefault())
			{
			case ECharDirectionState.FaceDirection:
				CurrentMovementSettings = MovementData.FaceDirection.Standing;
				break;
			case ECharDirectionState.LockDirection:
				CurrentMovementSettings = MovementData.LockDirection.Standing;
				break;
			case ECharDirectionState.AimDirection:
				CurrentMovementSettings = MovementData.AimDirection.Standing;
				break;
			}
		}
	}

	protected void ResetMovementSetting(ECharDirectionState? newDirectionState)
	{
		if (!((UnrealScriptStructProxy)(object)MovementData == (UnrealScriptStructProxy)null))
		{
			if (UseDebugMovementSetting)
			{
				ApplyDebugMovementSetting();
			}
			else
			{
				ResetMovementSettingByDirectionState(newDirectionState);
			}
		}
	}

	public void ResetMaxSpeed(ECharMoveState? newMoveState)
	{
		if (SpeedLockFrame <= 0)
		{
			float maxFixSpeed = ActorComp.Actor.TsCharacterDebugComponent.MaxFixSpeed;
			switch (newMoveState)
			{
			case ECharMoveState.Walk:
				SetMaxSpeed(maxFixSpeed + (CurrentMovementSettings?.WalkSpeed ?? 0f));
				break;
			case ECharMoveState.Run:
				SetMaxSpeed(maxFixSpeed + (CurrentMovementSettings?.RunSpeed ?? 0f));
				break;
			case ECharMoveState.Sprint:
				SetMaxSpeed(maxFixSpeed + (CurrentMovementSettings?.SprintSpeed ?? 0f));
				break;
			case ECharMoveState.Swing:
				SetMaxSpeed(maxFixSpeed + (CurrentMovementSettings?.SwingSpeed ?? 0f));
				break;
			case ECharMoveState.Flying:
			{
				UCharacterMovementComponent? characterMovement = CharacterMovement;
				SetMaxSpeed(maxFixSpeed + ((characterMovement != null) ? characterMovement.MaxFlySpeed : 0f));
				break;
			}
			default:
				SetMaxSpeed(maxFixSpeed + (CurrentMovementSettings?.RunSpeed ?? 0f));
				break;
			}
		}
	}

	public virtual void SetMaxSpeed(float newSpeed)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		float num = newSpeed;
		if (OverrideMaxSpeed > 0f)
		{
			num = OverrideMaxSpeed;
		}
		float num2 = 10000f;
		num2 /= 10000f;
		float num3 = num * num2;
		if (CharacterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)5))
		{
			CharacterMovement.MaxFlySpeed = num3;
		}
		else
		{
			CharacterMovement.MaxWalkSpeed = num3;
		}
	}

	public void ResetCharacterMovementInfo(ECharMoveState? newMoveState)
	{
		CharacterMovement.MaxWalkSpeedCrouched = CharacterMovement.MaxWalkSpeed;
		if (newMoveState == ECharMoveState.Swing)
		{
			CharacterMovement.MaxAcceleration = CurrentMovementSettings?.SwingAcceleration ?? 0f;
		}
		else
		{
			CharacterMovement.MaxAcceleration = CurrentMovementSettings?.Acceleration ?? 0f;
		}
		CharacterMovement.GroundFriction = CurrentMovementSettings?.GroundFriction ?? 0f;
	}

	protected void OnDirectionStateChange(ECharDirectionState oldDirectionState, ECharDirectionState newDirectionState)
	{
		ResetMovementSetting(newDirectionState);
		ECharMoveState? newMoveState = UnifiedStateComponent?.MoveState;
		ResetMaxSpeed(newMoveState);
		ResetCharacterMovementInfo(newMoveState);
	}

	protected void OnMoveStateChange(ECharMoveState oldMoveState, ECharMoveState newMoveState)
	{
		ECharDirectionState? newDirectionState = UnifiedStateComponent?.DirectionState;
		ResetMovementSetting(newDirectionState);
		ResetMaxSpeed(newMoveState);
		ResetCharacterMovementInfo(newMoveState);
	}

	protected void OnPositionStateChange(ECharPositionState oldPositionState, ECharPositionState newPositionState)
	{
		RefreshMovementSettingByCurrentState();
		OnPositionStateChanged(oldPositionState, newPositionState);
	}

	protected void RefreshMovementSettingByCurrentState()
	{
		ECharDirectionState? newDirectionState = UnifiedStateComponent?.DirectionState;
		ResetMovementSetting(newDirectionState);
		ECharMoveState? newMoveState = UnifiedStateComponent?.MoveState;
		ResetMaxSpeed(newMoveState);
		ResetCharacterMovementInfo(newMoveState);
	}

	protected virtual void OnPositionStateChanged(ECharPositionState oldPositionState, ECharPositionState newPositionState)
	{
	}

	public void SetAddMoveOffset(Nullable offset)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		if (offset.HasValue && !MathUtils.Instance.IsValidVector((IVector)(object)offset, 100000000))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Actor", ((UnrealUObject)ActorComp.Actor).GetName());
			buffer[1] = ("Offset", offset);
			instance.Error((ELogModule)85, (ELogAuthor)6, "AddMove NaN", (ReadOnlySpan<(string, object)>)buffer);
		}
		AddMoveOffset = offset;
		if (ActorComp.IsRoleAndCtrlByMe && offset.HasValue)
		{
			FVectorDouble value = offset.Value;
			if (value.SizeSquared() > 1000000.0)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("Actor", ((UnrealUObject)ActorComp.Actor).GetName());
				buffer2[1] = ("Offset", offset);
				instance2.Error((ELogModule)85, (ELogAuthor)6, "AddMove超过了10米", (ReadOnlySpan<(string, object)>)buffer2);
			}
		}
	}

	public void SetAddMoveRotation(FRotator rotation)
	{
		AddMoveRotation.DeepCopy(ref rotation);
	}

	public void StopMove(bool isStop, string? context = null)
	{
		if (isStop)
		{
			ActorComp?.SetActorVelocity(Vector.ZeroVectorProxy);
			MoveController?.StopMove(context);
		}
		IsStopInternal = isStop;
	}

	public void StopMoveNew(string? context = null)
	{
		Speed = 0f;
		ActorComp?.SetActorVelocity(Vector.ZeroVectorProxy);
		MoveController?.StopMove(context);
	}

	public virtual void StopToIdleMovement(string context)
	{
	}

	public void StopMoveByHandleId(int handleId, string? context = null)
	{
		MoveControllerInternal?.StopMoveByHandleId(handleId, context);
	}

	public void SetHiddenMovementMode(bool isHidden)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (isHidden != IsHidden)
		{
			if (isHidden)
			{
				UCharacterMovementComponent? characterMovement = CharacterMovement;
				Nullable val = ((characterMovement != null) ? new Nullable(characterMovement.MovementMode) : ((Nullable)null));
				OldMovementMode = (val.HasValue ? new Nullable(TEnumAsByte<EMovementMode>.op_Implicit(val.GetValueOrDefault())) : ((Nullable)null));
				ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)0,
					Context = "[BaseMoveComponent.SetHiddenMovementMode] if true"
				});
			}
			else
			{
				ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = OldMovementMode.Value,
					Context = "[BaseMoveComponent.SetHiddenMovementMode]"
				});
			}
			IsHidden = isHidden;
		}
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		CurrentGravityScale = new GravityScale();
		ForceSpeed.Set(-100000000.0, -100000000.0, -100000000.0);
		return true;
	}

	protected void InitTraceInfo()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		SphereTrace = new UTraceSphereElement();
		((UTraceBaseElement)SphereTrace).WorldContextObject = (UObject)(object)ActorComp.Owner;
		((UTraceBaseElement)SphereTrace).bIsSingle = true;
		((UTraceBaseElement)SphereTrace).bIgnoreSelf = true;
		((UTraceBaseElement)SphereTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Visible);
		WaterSphereTrace = new UTraceSphereElement();
		((UTraceBaseElement)WaterSphereTrace).WorldContextObject = (UObject)(object)ActorComp.Owner;
		((UTraceBaseElement)WaterSphereTrace).bIsSingle = true;
		((UTraceBaseElement)WaterSphereTrace).bIgnoreSelf = true;
		((UTraceBaseElement)WaterSphereTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Water);
	}

	protected void InitBaseState()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected I4, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		EEntityType entityType = ActorComp.CreatureData.GetEntityType();
		switch ((int)entityType)
		{
		default:
			if ((int)entityType != 7)
			{
				CharacterMovement.bKuroAutoActiveNav = false;
				CharacterMovement.bKuroStillBlockInNav = false;
				CharacterMovement.bProjectNavMeshWalking = true;
				IsInputDrivenCharacter = true;
				break;
			}
			goto case 2;
		case 0:
			CharacterMovement.bKuroAutoActiveNav = false;
			CharacterMovement.bKuroStillBlockInNav = true;
			CharacterMovement.bProjectNavMeshWalking = false;
			IsInputDrivenCharacter = true;
			break;
		case 2:
			CharacterMovement.bKuroAutoActiveNav = false;
			CharacterMovement.bKuroStillBlockInNav = true;
			CharacterMovement.bProjectNavMeshWalking = false;
			IsInputDrivenCharacter = false;
			break;
		case 1:
			CharacterMovement.bKuroAutoActiveNav = false;
			CharacterMovement.bKuroStillBlockInNav = false;
			CharacterMovement.bProjectNavMeshWalking = false;
			IsInputDrivenCharacter = true;
			break;
		}
		CharacterMovement.bImpartBaseVelocityZ = false;
		CharacterMovement.bImpartBaseVelocityX = false;
		CharacterMovement.bImpartBaseVelocityY = false;
	}

	protected override void OnActivate()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		OnMoveStateChange(ECharMoveState.Stand, ECharMoveState.Run);
		if (CharacterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)2))
		{
			ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)1,
				Context = "[BaseMoveComponent.OnActivate]"
			});
		}
	}

	protected void PrintAnimInstanceMovementInfo()
	{
		Log.Instance.Warn((ELogModule)86, (ELogAuthor)58, "TickInfo:", new ReadOnlySpan<(string, object)>(("HasMoveInput", (object)HasMoveInput)));
	}

	protected virtual void InitCreatureProperty()
	{
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if (component != null)
		{
			CreatureProperty = component.GetEntityPropertyConfig();
			CharacterMovement.Mass = CreatureProperty.重量;
			CharacterMovement.HitPriority = CreatureProperty.碰撞优先级;
			CharacterMovement.GoThroughPriority = CreatureProperty.穿透优先级;
		}
	}

	public void ResetHitPriorityAndGoThrough()
	{
		if (!((UnrealScriptStructProxy)(object)CreatureProperty == (UnrealScriptStructProxy)null))
		{
			CharacterMovement.HitPriority = CreatureProperty.碰撞优先级;
			CharacterMovement.GoThroughPriority = CreatureProperty.穿透优先级;
		}
	}

	public void ResetMass()
	{
		if (!((UnrealScriptStructProxy)(object)CreatureProperty == (UnrealScriptStructProxy)null))
		{
			CharacterMovement.Mass = CreatureProperty.重量;
		}
	}

	public bool CanResponseInput()
	{
		return CannotResponseInputCount == 0;
	}

	protected void SetInfoVar()
	{
		if ((double)DeltaTimeSeconds > 1E-08)
		{
			Acceleration.DeepCopy(ActorComp.ActorVelocityProxy);
			Acceleration.SubtractionEqual(PreviousVelocity);
			Acceleration.DivisionEqual((double)DeltaTimeSeconds);
			AimYawRate = Math.Abs(ActorComp.ActorRotationProxy.Yaw - PreviousAimYaw) / DeltaTimeSeconds;
		}
		bool hasMoveInput = HasMoveInput;
		HasMoveInput = CalcHasMoveInput();
		if (hasMoveInput != HasMoveInput)
		{
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnInputMoveChanged, hasMoveInput, HasMoveInput);
		}
	}

	protected virtual bool CalcHasMoveInput()
	{
		if (ActorComp.InputDirectProxy.SizeSquared() > 1E-08)
		{
			return (double)CharacterMovement.MaxAcceleration > 1E-08;
		}
		return false;
	}

	protected void CacheVar()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		PreviousVelocity.DeepCopy(ActorComp.ActorVelocityProxy);
		PreviousAimYaw = ActorComp.ActorRotation.Yaw;
	}

	public bool CanUpdateMovingRotation()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (UnifiedStateComponent.DirectionState != ECharDirectionState.AimDirection)
		{
			CharacterAnimationComponent? animComp = AnimComp;
			if (animComp != null && ((EntityComponent)animComp).Valid && AnimComp.HasKuroRootMotion)
			{
				return AnimComp.ShellAnimInstance.GetMainAnimsCurveValueWithDelta(CharacterNameDefines.Instance.ROOT_ROTATABLE, 0f, false, false) >= 0.5f;
			}
		}
		return true;
	}

	public void StartCacheRootMotionRotationSpeedBlend()
	{
		if (RootMotionAfterTickId != -1)
		{
			TickSystem.Instance.Remove(RootMotionAfterTickId);
		}
		RootMotionAfterTickId = TickSystem.Instance.Add((Action<float>)RootMotionAfterTickProxy, "BaseMovementAfterTickProxy", (ETickingGroup)4, false, 0, false).Id;
	}

	public void FinishCacheRootMotionRotationSpeedBlend(bool isGoingMove)
	{
		if (RootMotionAfterTickId != -1)
		{
			TickSystem.Instance.Remove(RootMotionAfterTickId);
			RootMotionAfterTickId = -1;
		}
		if (!isGoingMove)
		{
			return;
		}
		if (CharacterMovement != null)
		{
			CharacterAnimationComponent? animComp = AnimComp;
			if (animComp != null && animComp.HasKuroRootMotion)
			{
				float num = LastFrameAnimRootMotionRotateSpeed * 57.29578f;
				RootMotionRotationBlendFromSpeed = MathUtils.Instance.Clamp(num, 0f, 1200f);
				RootMotionRotationBlendElapsed = 0f;
				return;
			}
		}
		RootMotionRotationBlendFromSpeed = -1f;
	}

	protected float GetRotationSpeedWithRootMotionBlend(float targetSpeed)
	{
		if (RootMotionRotationBlendFromSpeed < 0f)
		{
			if (RootMotionAfterTickId != -1 && !MathUtils.Instance.IsNearlyZero((double)LastFrameAnimRootMotionRotateSpeed, (double?)null))
			{
				return LastFrameAnimRootMotionRotateSpeed * 57.29578f;
			}
			return targetSpeed;
		}
		RootMotionRotationBlendElapsed += DeltaTimeSeconds;
		float num = RootMotionRotationBlendElapsed / 0.25f;
		if (num >= 1f)
		{
			RootMotionRotationBlendFromSpeed = -1f;
			return targetSpeed;
		}
		return MathUtils.Instance.Lerp(RootMotionRotationBlendFromSpeed, targetSpeed, num);
	}

	public void SetLockedRotation(bool @lock)
	{
		IsLockedRotation = @lock;
	}

	public void AddRotationLock(string owner)
	{
		RotationLocks.Add(owner);
	}

	public void RemoveRotationLock(string owner)
	{
		RotationLocks.Remove(owner);
	}

	public void SmoothCharacterRotation(IRotator target, float speed, float deltaTimeSeconds, bool clearMeshRotationBuffer = false, string context = "Movement.SmoothCharacterRotation", bool influenceByTimeDilation = true)
	{
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		if (LockedRotation)
		{
			return;
		}
		Rotator actorRotationProxy = ActorComp.ActorRotationProxy;
		if (actorRotationProxy.Equals2(target, 0.0001f))
		{
			return;
		}
		if (IsStandardGravity)
		{
			TmpRotator.DeepCopy(target);
			MathUtils.Instance.RotatorInterpConstantTo(actorRotationProxy, TmpRotator, deltaTimeSeconds, (influenceByTimeDilation ? SpeedScaled(speed) : speed) * TurnRate, TmpRotator);
		}
		else
		{
			TmpRotator.DeepCopy(target);
			GravityUtils.Instance.RotatorInterpConstantToForActor(ActorComp, actorRotationProxy, TmpRotator, deltaTimeSeconds, (influenceByTimeDilation ? SpeedScaled(speed) : speed) * TurnRate, TmpRotator);
		}
		bool flag = ((EntityComponent)this).Entity.GetTickInterval() > 1;
		if (CaptureFacingMode)
		{
			CapturedFacingRotator.DeepCopy(TmpRotator);
			HasCapturedFacing = true;
			return;
		}
		if (flag)
		{
			CharacterAnimationComponent? animComp = AnimComp;
			if (animComp != null && ((EntityComponent)animComp).Valid && ActorComp.Owner.WasRecentlyRenderedOnScreen(0.2f))
			{
				FTransformDouble meshTransform = AnimComp.GetMeshTransform();
				ActorComp.SetActorRotationWithPriority(TmpRotator.ToUeRotator(), context, ESetRotationPriority.Movement, clearMeshRotationBuffer);
				AnimComp.SetModelBuffer(meshTransform, deltaTimeSeconds * 1000f * CharacterModel.Instance.InverseSelfCenteredTimeDilation);
				return;
			}
		}
		ActorComp.SetActorRotationWithPriority(TmpRotator.ToUeRotator(), context, ESetRotationPriority.Movement, clearMeshRotationBuffer);
	}

	public void ApplyForceSpeedAndRecordSpeed()
	{
		if (ForceSpeed.X != -100000000.0)
		{
			ActorComp?.SetActorVelocity(ForceSpeed);
			ForceSpeed.X = -100000000.0;
		}
	}

	public virtual bool ConsumeForceFallingSpeed()
	{
		return true;
	}

	public void SetAddMoveWorldSpeedWithMesh(UMeshComponent? mesh, FVectorDouble speed)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (mesh == null)
		{
			Log.Instance.Error((ELogModule)23, (ELogAuthor)14, "[CharacterMoveComponent.SetAddMoveWorldSpeedWithMesh] 叠加位移失败，mesh为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		VelocityAdditionMapByMesh.TryGetValue(mesh, out var value);
		value = SetAddMoveWorld(speed, -1f, null, value, null);
		if (value != 0)
		{
			VelocityAdditionMapByMesh[mesh] = value;
		}
	}

	public virtual void SetAddMoveWithMesh(UMeshComponent mesh, FVectorDouble speed, float timeLength, UCurveFloat? curve = null)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (mesh == null)
		{
			Log.Instance.Error((ELogModule)23, (ELogAuthor)14, "[CharacterMoveComponent.SetAddMoveWithMesh] 叠加位移失败，mesh为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		VelocityAdditionMapByMesh.TryGetValue(mesh, out var value);
		FRotator actorRotation = ActorComp.ActorRotation;
		FVector val = FVectorDouble.op_Implicit(ref speed);
		FVector val2 = actorRotation.RotateVector(ref val);
		FVectorDouble value2 = FVectorDouble.op_Implicit(ref val2);
		value = SetAddMoveWorld(value2, timeLength, curve, value, null);
		if (value != 0)
		{
			VelocityAdditionMapByMesh[mesh] = value;
		}
	}

	public int SetAddMoveWorld(Nullable speed, float timeLength, UCurveFloat? curve, int? handler, int? movementMode, EVelocityCurveType velocityCurveType = EVelocityCurveType.None, float velocityCurveMin = 0f, float velocityCurveMax = 1f)
	{
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		if (!speed.HasValue)
		{
			Log.Instance.Error((ELogModule)23, (ELogAuthor)14, "[CharacterMoveComponent.SetAddMoveWorldNew] 叠加位移失败，速度为空", default(ReadOnlySpan<(string, object)>));
			return 0;
		}
		if (GlobalData.IsPlayInEditor && (velocityCurveMin >= velocityCurveMax || MathUtils.Instance.Clamp(velocityCurveMin, 0f, 1f) != velocityCurveMin || MathUtils.Instance.Clamp(velocityCurveMax, 0f, 1f) != velocityCurveMax))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Min", velocityCurveMin);
			buffer[1] = ("Max", velocityCurveMax);
			instance.Error((ELogModule)23, (ELogAuthor)21, "速度曲线配置错误", (ReadOnlySpan<(string, object)>)buffer);
			return 0;
		}
		VelocityAddition value = null;
		if (handler.HasValue && handler.GetValueOrDefault() != 0)
		{
			VelocityAdditionMap.TryGetValue(handler.Value, out value);
			if (value != null)
			{
				if (VectorExtension.ContainsNaN((IVector)(object)speed))
				{
					Log.Instance.Error((ELogModule)85, (ELogAuthor)6, "SetAddMoveWorld Contains NaN", new ReadOnlySpan<(string, object)>(("speed", (object)speed)));
				}
				value.ElapsedTime = 0f;
				value.Velocity = speed;
				value.Duration = timeLength;
				value.CurveFloat = curve;
				value.MovementMode = movementMode.GetValueOrDefault();
				return handler.Value;
			}
		}
		value = new VelocityAddition(timeLength, speed.Value, curve, movementMode.GetValueOrDefault(), velocityCurveType, velocityCurveMin, velocityCurveMax);
		int num = ++VelocityAdditionIncId;
		VelocityAdditionMap[num] = value;
		return num;
	}

	public void SetAddMoveWorldWithMesh(UMeshComponent mesh, FVectorDouble speed, float timeLength, UCurveFloat? curve)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (mesh == null)
		{
			Log.Instance.Error((ELogModule)23, (ELogAuthor)14, "[CharacterMoveComponent.SetAddMoveWorldWithMesh] 叠加位移失败，mesh为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		VelocityAdditionMapByMesh.TryGetValue(mesh, out var value);
		value = SetAddMoveWorld(speed, timeLength, curve, value, null);
		if (value != 0)
		{
			VelocityAdditionMapByMesh[mesh] = value;
		}
	}

	public bool StopAddMove(int handler)
	{
		return VelocityAdditionMap.Remove(handler);
	}

	public bool StopAddMoveWithMesh(UMeshComponent mesh)
	{
		VelocityAdditionMapByMesh.TryGetValue(mesh, out var value);
		return VelocityAdditionMap.Remove(value);
	}

	public void StopAllAddMove()
	{
		VelocityAdditionMap.Clear();
	}

	protected override void OnTick(float delta)
	{
		CharHeightAboveGround = -1f;
		CharHeightAboveGroundDetectHeight = -1f;
		CharHeightAboveWater = -1f;
		CharHeightAboveWaterDetectHeight = -1f;
		CanMoveWithDistanceInternal = ((EntityComponent)this).Entity.DistanceWithCamera <= 7000f;
		if (IsNeedDelayCheckWalkOffLedge && WalkOffLedgeCheckFrame + 1 <= Time.Instance.Frame)
		{
			WalkOffLedgeCheckFrame = Time.Instance.Frame;
			SetWalkOffLedge(WalkOffCount <= 0);
			IsNeedDelayCheckWalkOffLedge = false;
		}
	}

	private void RootMotionAfterTickProxy(float delta)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		UCharacterMovementComponent? characterMovement = CharacterMovement;
		if (characterMovement == null || !((UnrealObject)characterMovement).IsValid())
		{
			LastFrameAnimRootMotionRotateAxis.DeepCopy(Vector.UpVectorProxy);
			LastFrameAnimRootMotionRotateSpeed = 0f;
			return;
		}
		Vector lastFrameAnimRootMotionRotateAxis = LastFrameAnimRootMotionRotateAxis;
		FVector animRootMotionRotateAxis = CharacterMovement.AnimRootMotionRotateAxis;
		FVectorDouble val = FVectorDouble.op_Implicit(ref animRootMotionRotateAxis);
		lastFrameAnimRootMotionRotateAxis.DeepCopy(ref val);
		LastFrameAnimRootMotionRotateSpeed = CharacterMovement.AnimRootMotionRotateSpeed;
	}

	protected void OnTickGravityScale()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		if (!CurrentGravityScale.Enable)
		{
			return;
		}
		if (!(CurrentGravityScale.ElapsedTime >= CurrentGravityScale.Duration))
		{
			BaseUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
			if (unifiedStateComponent != null && unifiedStateComponent.PositionState == ECharPositionState.Air)
			{
				CurrentGravityScale.ElapsedTime += DeltaTimeSeconds;
				if (CurrentGravityScale.VelocityTop < Math.Abs(((UMovementComponent)CharacterMovement).Velocity.Z))
				{
					CharacterMovement.GravityScale = 2f * ((((UMovementComponent)CharacterMovement).Velocity.Z > 0f) ? CurrentGravityScale.ScaleUp : CurrentGravityScale.ScaleDown);
					return;
				}
				CharacterMovement.GravityScale = 2f * CurrentGravityScale.ScaleTop;
				if (CurrentGravityScale.ForceVelocityZero)
				{
					((UMovementComponent)CharacterMovement).Velocity = FVector.ZeroVector;
				}
				return;
			}
		}
		CharacterMovement.GravityScale = 2f;
		CurrentGravityScale.Enable = false;
	}

	public virtual void GetAndConsumeAddMove(float deltaSeconds, Vector outVector, Rotator outRotator)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		outVector.Reset();
		outRotator.Reset();
		if (AddMoveOffset.HasValue)
		{
			Vector tmpVector = TmpVector;
			FVectorDouble value = AddMoveOffset.Value;
			tmpVector.FromUeVector(ref value);
			outVector.AdditionEqual(TmpVector);
			AddMoveOffset = null;
		}
		if (!AddMoveRotation.IsNearlyZero())
		{
			outRotator.DeepCopy(AddMoveRotation);
			AddMoveRotation.Reset();
		}
		if (VelocityAdditionMap.Count == 0)
		{
			return;
		}
		VelocityAdditionTotal.Reset();
		foreach (var (num2, velocityAddition2) in VelocityAdditionMap)
		{
			if (velocityAddition2.Duration >= 0f && velocityAddition2.ElapsedTime >= velocityAddition2.Duration)
			{
				VelocityAdditionMap.Remove(num2);
				continue;
			}
			if (velocityAddition2.MovementMode > 0 && CharacterMovement.CustomMovementMode != velocityAddition2.MovementMode)
			{
				VelocityAdditionMap.Remove(num2);
				continue;
			}
			velocityAddition2.ElapsedTime += deltaSeconds;
			if (PauseLocks.Count > 0)
			{
				continue;
			}
			Vector velocityVector = VelocityVector;
			FVectorDouble value = velocityAddition2.Velocity.Value;
			velocityVector.FromUeVector(ref value);
			if (velocityAddition2.VelocityCurveType != EVelocityCurveType.None)
			{
				float num3 = velocityAddition2.VelocityCurveFunc((velocityAddition2.Duration > 0f) ? (velocityAddition2.ElapsedTime / velocityAddition2.Duration) : 1f);
				Vector velocityVector2 = VelocityVector;
				value = velocityAddition2.Velocity.Value;
				velocityVector2.FromUeVector(ref value);
				VelocityVector.MultiplyEqual((double)num3);
			}
			else
			{
				UCurveFloat? curveFloat = velocityAddition2.CurveFloat;
				if (curveFloat != null && ((UnrealObject)curveFloat).IsValid())
				{
					VelocityVector.MultiplyEqual((double)velocityAddition2.CurveFloat.GetFloatValue((velocityAddition2.Duration > 0f) ? (velocityAddition2.ElapsedTime / velocityAddition2.Duration) : 1f));
				}
			}
			if (velocityAddition2.Duration > 0f && velocityAddition2.ElapsedTime > velocityAddition2.Duration)
			{
				float num4 = velocityAddition2.ElapsedTime - velocityAddition2.Duration;
				float num5 = (deltaSeconds - num4) / deltaSeconds;
				VelocityVector.MultiplyEqual((double)num5);
			}
			VelocityAdditionTotal.AdditionEqual(VelocityVector);
			if (VelocityVector.ContainsNaN())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("key", num2);
				buffer[1] = ("VelocityVector", VelocityVector);
				buffer[2] = ("velocityAddition.Velocity", velocityAddition2.Velocity);
				buffer[3] = ("deltaTimeSeconds", deltaSeconds);
				instance.Error((ELogModule)85, (ELogAuthor)6, "VelocityVector NaN", (ReadOnlySpan<(string, object)>)buffer);
				VelocityAdditionMap.Remove(num2);
				return;
			}
		}
		VelocityAdditionTotal.Multiply((double)deltaSeconds, VelocityAdditionDestination);
		if (VelocityAdditionDestination.ContainsNaN())
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("VelocityAdditionDestination", VelocityAdditionDestination);
			buffer2[1] = ("VelocityAdditionTotal", VelocityAdditionTotal);
			buffer2[2] = ("deltaTimeSeconds", deltaSeconds);
			instance2.Error((ELogModule)85, (ELogAuthor)6, "VelocityAdditionDestination NaN", (ReadOnlySpan<(string, object)>)buffer2);
		}
		else
		{
			outVector.AdditionEqual(VelocityAdditionDestination);
		}
	}

	public float GetHeightAboveGround(float heightDetect = 500f)
	{
		if (CharHeightAboveGroundDetectHeight >= heightDetect)
		{
			return Math.Min(CharHeightAboveGround, heightDetect);
		}
		CharHeightAboveGroundDetectHeight = heightDetect;
		TmpVector.DeepCopy(ActorComp.FloorLocation);
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TmpVector, ActorComp.ScaledRadius);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)SphereTrace, (IVector)(object)TmpVector);
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TmpVector, 0f - heightDetect);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)SphereTrace, (IVector)(object)TmpVector);
		SphereTrace.Radius = ActorComp.ScaledRadius;
		bool flag = TraceElementCommon.Instance.SphereTrace(SphereTrace, "CharacterMoveComponent_GetHeightAboveGround");
		UKuroHitResult hitResult = ((UTraceBaseElement)SphereTrace).HitResult;
		if (flag && hitResult.bBlockingHit)
		{
			CharHeightAboveGround = hitResult.TimeArray.Get(0) * heightDetect;
		}
		else
		{
			CharHeightAboveGround = heightDetect;
		}
		return CharHeightAboveGround;
	}

	public float GetHeightAboveWater(float heightDetect = 500f)
	{
		if (CharHeightAboveWaterDetectHeight >= heightDetect)
		{
			return Math.Min(CharHeightAboveWater, heightDetect);
		}
		CharHeightAboveWaterDetectHeight = heightDetect;
		TmpVector.DeepCopy(ActorComp.FloorLocation);
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TmpVector, ActorComp.ScaledRadius);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)WaterSphereTrace, (IVector)(object)TmpVector);
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TmpVector, 0f - heightDetect);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)WaterSphereTrace, (IVector)(object)TmpVector);
		WaterSphereTrace.Radius = ActorComp.ScaledRadius;
		bool flag = TraceElementCommon.Instance.SphereTrace(WaterSphereTrace, "CharacterMoveComponent_GetHeightAboveGround");
		UKuroHitResult hitResult = ((UTraceBaseElement)WaterSphereTrace).HitResult;
		if (flag && hitResult.bBlockingHit)
		{
			CharHeightAboveWater = hitResult.TimeArray.Get(0) * heightDetect;
		}
		else
		{
			CharHeightAboveWater = heightDetect;
		}
		return CharHeightAboveWater;
	}

	public bool IsInAir()
	{
		BaseUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
		if (unifiedStateComponent == null)
		{
			return false;
		}
		return unifiedStateComponent.PositionState == ECharPositionState.Air;
	}

	public bool IsInRoll()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		UCharacterMovementComponent? characterMovement = CharacterMovement;
		Nullable val = ((characterMovement != null) ? new Nullable(characterMovement.MovementMode) : ((Nullable)null));
		TEnumAsByte<EMovementMode> val2 = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6);
		if (val.HasValue && val.GetValueOrDefault() == val2)
		{
			UCharacterMovementComponent? characterMovement2 = CharacterMovement;
			return ((characterMovement2 != null) ? new byte?(characterMovement2.CustomMovementMode) : ((byte?)null)) == 9;
		}
		return false;
	}

	public void SetSpeedLock()
	{
		SpeedLockFrame = 5;
	}

	public void SetOverrideMaxSpeed(float speed)
	{
		OverrideMaxSpeed = speed;
		SetMaxSpeed(speed);
	}

	public void ResetOverrideMaxSpeed()
	{
		OverrideMaxSpeed = 0f;
	}

	public void MoveCharacter(Vector offset, float deltaTime, string reason = "")
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		UCharacterMovementComponent? characterMovement = CharacterMovement;
		Nullable val = ((characterMovement != null) ? new Nullable(characterMovement.MovementMode) : ((Nullable)null));
		TEnumAsByte<EMovementMode> val2 = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)1);
		if (!val.HasValue || !(val.GetValueOrDefault() == val2))
		{
			UCharacterMovementComponent? characterMovement2 = CharacterMovement;
			val = ((characterMovement2 != null) ? new Nullable(characterMovement2.MovementMode) : ((Nullable)null));
			val2 = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)2);
			if (!val.HasValue || !(val.GetValueOrDefault() == val2))
			{
				ActorComp.AddActorWorldOffset(offset.ToUeVector(false), (reason != "") ? reason : "MoveCharacter");
				goto IL_00e1;
			}
		}
		offset.DivisionEqual((double)deltaTime);
		ActorComp.KuroMoveAlongFloor(offset.ToUeVectorOld(), deltaTime, (reason != "") ? reason : "MoveCharacter");
		goto IL_00e1;
		IL_00e1:
		ActorComp.ResetAllCachedTime();
	}

	public void SetWalkOffLedgeRecord(bool walkOff)
	{
		if (walkOff)
		{
			if (--WalkOffCount == 0)
			{
				IsNeedDelayCheckWalkOffLedge = true;
				WalkOffLedgeCheckFrame = Time.Instance.Frame;
			}
		}
		else if (++WalkOffCount == 1)
		{
			IsNeedDelayCheckWalkOffLedge = false;
			SetWalkOffLedge(walkOff: false);
		}
	}

	protected void SetWalkOffLedge(bool walkOff)
	{
		if (walkOff)
		{
			CharacterMovement.bCanWalkOffLedges = true;
			CharacterMovement.PerchRadiusThreshold = 0f;
			CharacterMovement.PerchAdditionalHeight = 40f;
		}
		else
		{
			CharacterMovement.bCanWalkOffLedges = false;
			CharacterMovement.PerchRadiusThreshold = ActorComp.ScaledRadius;
			CharacterMovement.PerchAdditionalHeight = ActorComp.ScaledRadius * 2f;
		}
	}

	public void SetPerchWalkOffLedgeRecord(bool walkOff)
	{
		if (walkOff)
		{
			if (--PerchEdgeDirectionCount == 0)
			{
				CharacterMovement.bKuroUsePerchEdgeDirection = false;
			}
		}
		else if (++PerchEdgeDirectionCount == 1)
		{
			CharacterMovement.bKuroUsePerchEdgeDirection = true;
		}
		SetWalkOffLedgeRecord(walkOff);
	}

	protected void LerpMaxAcceleration()
	{
		if (!(DesireMaxAccelerationLerpTime <= 0f))
		{
			if (UnifiedStateComponent?.MoveState != AccelerationChangeMoveState)
			{
				DesireMaxAccelerationLerpTime = 0f;
				return;
			}
			float num = CurrentMovementSettings?.Acceleration ?? 0f;
			DesireMaxAccelerationLerpTime -= DeltaTimeSeconds;
			float num2 = (MaxAccelerationLerpTime - DesireMaxAccelerationLerpTime) / MaxAccelerationLerpTime;
			float floatValue = AccelerationLerpCurve.GetFloatValue(num2);
			CharacterMovement.MaxAcceleration = floatValue * num;
			float num3 = (MathUtils.Instance.Clamp(floatValue, 1f, 2f) - 1f) * 0.8f + 1f;
			SetMaxSpeed(CurrentMovementSettings.SprintSpeed * num3);
		}
	}

	protected void UpdateGroundedRotation()
	{
		float angleOffsetFromCurrentToInputAbs = GravityUtils.Instance.GetAngleOffsetFromCurrentToInputAbs(ActorComp);
		float rotationSpeedWithRootMotionBlend = GetRotationSpeedWithRootMotionBlend(CurrentMovementRotationSetting.GetSpeed(angleOffsetFromCurrentToInputAbs));
		BaseUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
		if (unifiedStateComponent == null || unifiedStateComponent.MoveState != ECharMoveState.Stand || HasInputPrevFrame)
		{
			SmoothCharacterRotation((IRotator)(object)ActorComp.InputRotatorProxy, rotationSpeedWithRootMotionBlend, DeltaTimeSeconds, clearMeshRotationBuffer: false, "Movement.UpdateGroundedRotation.ROTATION_MEDIUM");
		}
		HasInputPrevFrame = angleOffsetFromCurrentToInputAbs > 1f;
	}

	protected virtual void UpdateInAirRotation()
	{
		if (UnifiedStateComponent != null && (UnifiedStateComponent.MoveState == ECharMoveState.Glide || UnifiedStateComponent.MoveState == ECharMoveState.Slide))
		{
			SmoothCharacterRotation((IRotator)(object)ActorComp.InputRotatorProxy, 60f, DeltaTimeSeconds, clearMeshRotationBuffer: false, "Movement.UpdateInAirRotation");
		}
	}

	public void UpdateLevitationRotation(IRotator target, float speed, float deltaTimeSeconds, bool clearMeshRotationBuffer = false, string context = "Movement.SmoothCharacterRotation", bool influenceByTimeDilation = true, bool shouldOnlyUpdateAnimation = false)
	{
		Rotator actorRotationProxy = ActorComp.ActorRotationProxy;
		LevitationTargetRotation.DeepCopy(target);
		LevitationTargetRotationFrame = Time.Instance.Frame;
		float maxYawStep = (influenceByTimeDilation ? SpeedScaled(speed) : speed) * TurnRate * deltaTimeSeconds;
		LimitLevitationTargetYaw(actorRotationProxy, maxYawStep);
		UpdateExtraBlendSpaceFacingRotation(LevitationTargetRotation, actorRotationProxy);
		if (!shouldOnlyUpdateAnimation)
		{
			GravityUtils.Instance.GetBaseQuatInGravityForActor(ActorComp, TmpQuat);
			TmpQuat.Inverse(TmpQuat2);
			GravityUtils.Instance.GetRotInInverseQuat(actorRotationProxy, TmpQuat2, TmpRotator2);
			GravityUtils.Instance.GetRotInInverseQuat(LevitationTargetRotation, TmpQuat2, TmpRotator);
			TmpRotator2.Pitch = 0f;
			TmpRotator2.Yaw = TmpRotator.Yaw;
			TmpRotator2.Roll = 0f;
			GravityUtils.Instance.GetRotatorInNormal(TmpRotator2, TmpQuat, TmpRotator2);
			SmoothCharacterRotation((IRotator)(object)TmpRotator2, speed, deltaTimeSeconds, clearMeshRotationBuffer, context, influenceByTimeDilation);
		}
	}

	public bool TryGetRecentLevitationTargetRotation(Rotator outRotation)
	{
		if (LevitationTargetRotationFrame < 0 || Time.Instance.Frame - LevitationTargetRotationFrame > 1)
		{
			return false;
		}
		outRotation.DeepCopy(LevitationTargetRotation);
		return true;
	}

	private void LimitLevitationTargetYaw(Rotator actorRotation, float maxYawStep)
	{
		GravityUtils.Instance.GetBaseQuatInGravityForActor(ActorComp, TmpQuat);
		TmpQuat.Inverse(TmpQuat2);
		GravityUtils.Instance.GetRotInInverseQuat(actorRotation, TmpQuat2, TmpRotator2);
		GravityUtils.Instance.GetRotInInverseQuat(LevitationTargetRotation, TmpQuat2, TmpRotator);
		float value = MathUtils.Instance.WrapAngle(TmpRotator.Yaw - TmpRotator2.Yaw);
		TmpRotator.Yaw = TmpRotator2.Yaw + Math.Clamp(value, 0f - maxYawStep, maxYawStep);
		GravityUtils.Instance.GetRotatorInNormal(TmpRotator, TmpQuat, LevitationTargetRotation);
	}

	private void UpdateExtraBlendSpaceFacingRotation(Rotator targetRotation, Rotator actorRotation)
	{
		GravityUtils.Instance.GetBaseQuatInGravityForActor(ActorComp, TmpQuat);
		TmpQuat.Inverse(TmpQuat2);
		GravityUtils.Instance.GetRotInInverseQuat(actorRotation, TmpQuat2, TmpRotator2);
		GravityUtils.Instance.GetRotInInverseQuat(targetRotation, TmpQuat2, TmpRotator);
		TmpRotator.Quaternion(TmpQuat3);
		TmpRotator2.Quaternion(TmpQuat4);
		TmpQuat4.Inverse(TmpQuat4);
		TmpQuat4.Multiply(TmpQuat3, TmpQuat5);
		TmpQuat5.Rotator(TmpRotator3);
		TmpRotator3.Roll = 0f;
		AnimComp?.SetExtraBlendSpaceFacingRotation(TmpRotator3);
	}

	protected void UpdateUsingControllerRotation()
	{
		SmoothCharacterRotation((IRotator)(object)ActorComp.InputRotatorProxy, 1500f, DeltaTimeSeconds, clearMeshRotationBuffer: false, "Movement.UpdateGroundedRotation.ROTATION_AIM");
	}

	protected void UpdateBaseMovement()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		FBasedMovementInfo basedMovement = ((ACharacter)ActorComp.Actor).BasedMovement;
		object obj;
		if (basedMovement == null)
		{
			obj = null;
		}
		else
		{
			UPrimitiveComponent movementBase = basedMovement.MovementBase;
			obj = ((movementBase != null) ? ((UActorComponent)movementBase).GetOwner() : null);
		}
		AActor val = (AActor)obj;
		if (BasedMovementActor != val)
		{
			BasedMovementActor = val;
			if (val != null && !(val is TsBaseCharacter))
			{
				Nullable val2;
				if (basedMovement == null)
				{
					val2 = null;
				}
				else
				{
					UPrimitiveComponent movementBase2 = basedMovement.MovementBase;
					val2 = ((movementBase2 != null) ? new Nullable(((USceneComponent)movementBase2).Mobility) : ((Nullable)null));
				}
				Nullable val3 = val2;
				TEnumAsByte<EComponentMobility> val4 = TEnumAsByte<EComponentMobility>.op_Implicit((EComponentMobility)2);
				if (val3.HasValue && val3.GetValueOrDefault() == val4)
				{
					TickSystem.Instance.AddTickPrerequisiteActor((ETickingGroup)0, val, 2);
				}
			}
		}
		bool flag = false;
		BasePlatform basePlatformByBasedMovementInfo = BasePlatformController.GetBasePlatformByBasedMovementInfo(basedMovement);
		if (HasBaseMovement != basedMovement.bRelativeRotation || BasePlatform != basePlatformByBasedMovementInfo)
		{
			HasBaseMovement = basedMovement.bRelativeRotation;
			BasePlatform = basePlatformByBasedMovementInfo;
			flag = true;
		}
		if (HasBaseMovement)
		{
			Nullable val5;
			if (basedMovement == null)
			{
				val5 = null;
			}
			else
			{
				UPrimitiveComponent movementBase3 = basedMovement.MovementBase;
				val5 = ((movementBase3 != null) ? new Nullable(((USceneComponent)movementBase3).Mobility) : ((Nullable)null));
			}
			Nullable val3 = val5;
			TEnumAsByte<EComponentMobility> val4 = TEnumAsByte<EComponentMobility>.op_Implicit((EComponentMobility)2);
			if (val3.HasValue && val3.GetValueOrDefault() == val4)
			{
				FQuat baseDeltaQuat = CharacterMovement.BaseDeltaQuat;
				DeltaBaseMovementQuat.FromUeQuat(baseDeltaQuat);
				FVector baseDeltaPosition = CharacterMovement.BaseDeltaPosition;
				DeltaBaseMovementOffset = new FVectorDouble(ref baseDeltaPosition);
				FVectorDouble val6;
				if (MathUtils.Instance.IsNearlyZero((double)DeltaTimeSeconds, (double?)null))
				{
					val6 = new FVectorDouble(0.0, 0.0, 0.0);
				}
				else
				{
					FVectorDouble value = DeltaBaseMovementOffset.Value;
					val6 = (ref value) / (double)(DeltaTimeSeconds * CharacterModel.Instance.InverseSelfCenteredTimeDilation);
				}
				if (basePlatformByBasedMovementInfo != null && !basePlatformByBasedMovementInfo.IsDeltaBaseSpeedNeedZ)
				{
					val6.Z = 0.0;
				}
				if (DeltaBaseMovementSpeed.HasValue)
				{
					FVectorDouble value2 = DeltaBaseMovementSpeed.Value;
					MathUtils.Instance.LerpVector(DeltaBaseMovementSpeed.Value, val6, 0.2f, ref value2);
					DeltaBaseMovementSpeed = value2;
				}
				else
				{
					DeltaBaseMovementSpeed = val6;
				}
				if (Math.Abs(DeltaBaseMovementSpeed.Value.X) > 3000.0 || Math.Abs(DeltaBaseMovementSpeed.Value.Y) > 3000.0 || Math.Abs(DeltaBaseMovementSpeed.Value.Z) > 3000.0)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("Speed", DeltaBaseMovementSpeed);
					ref(string, object) reference = ref buffer[1];
					AActor owner = ((UActorComponent)basedMovement.MovementBase).GetOwner();
					reference = ("BasedMovement", (owner != null) ? ((UnrealUObject)owner).GetName() : null);
					instance.Warn((ELogModule)85, (ELogAuthor)6, "异常惯性速度", (ReadOnlySpan<(string, object)>)buffer);
				}
				HasDeltaBaseMovementData = true;
				goto IL_0349;
			}
		}
		DeltaBaseMovementQuat.Reset();
		DeltaBaseMovementSpeed = null;
		HasDeltaBaseMovementData = false;
		goto IL_0349;
		IL_0349:
		if (flag)
		{
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharBasePlatformChanged);
		}
	}

	protected virtual float SpeedScaled(float speed)
	{
		return speed;
	}

	public void AddInputMovementLock(string key)
	{
		InputMovementLocks.Add(key);
	}

	public void RemoveInputMovementLock(string key)
	{
		InputMovementLocks.Remove(key);
	}

	public bool CanApplyInputMovement()
	{
		return InputMovementLocks.Count == 0;
	}

	public virtual bool CanMove()
	{
		if (CanMoveFromInputInternal)
		{
			if (!CanMoveWithDistanceInternal)
			{
				return UnifiedStateComponent.IsInFighting;
			}
			return true;
		}
		return false;
	}

	public virtual bool CanMoveWithDistance()
	{
		return CanMoveWithDistanceInternal;
	}

	public virtual bool CanJumpPress()
	{
		return false;
	}

	public virtual bool CanWalkPress()
	{
		return false;
	}

	public bool IsMovingToLocation()
	{
		return MoveController.IsMoving();
	}

	public void StopMoveWithCallback(ELevelEventState result, string? context = null)
	{
		MoveController.StopMoveWithCallback(result, context);
	}

	public void StopMoveToLocation(string? context = null)
	{
		MoveController.StopMoveToLocation(context);
	}

	public int MoveAlongPath(MoveCharacterConfig config, string? context = null)
	{
		IsStopInternal = false;
		return MoveController.MoveAlongPath(config, context);
	}

	public void SetTurnRate(float v)
	{
		TurnRate = v;
	}

	public void ResetTurnRate()
	{
		TurnRate = 1f;
	}

	public void SetAirControl(float v)
	{
		CharacterMovement.AirControl = v;
	}

	public void ResetAirControl()
	{
		CharacterMovement.AirControl = 0.05f;
	}

	public void ResetCharTraceHeight()
	{
		CharHeightAboveGround = -1f;
		CharHeightAboveGroundDetectHeight = -1f;
		CharHeightAboveWater = -1f;
		CharHeightAboveWaterDetectHeight = -1f;
	}

	protected override bool OnClear()
	{
		((EntityComponent)this).OnClear();
		if (RootMotionAfterTickId != -1)
		{
			TickSystem.Instance.Remove(RootMotionAfterTickId);
			RootMotionAfterTickId = -1;
		}
		IsNeedDelayCheckWalkOffLedge = false;
		InputMovementLocks.Clear();
		DebugToggles.Clear();
		WalkOffLedgeCheckFrame = 0;
		RootMotionRotationBlendFromSpeed = -1f;
		RootMotionRotationBlendElapsed = 0f;
		LastFrameAnimRootMotionRotateAxis.DeepCopy(Vector.UpVectorProxy);
		LastFrameAnimRootMotionRotateSpeed = 0f;
		return true;
	}

	public void RegisterDebugToggle(IMoveDebugToggle toggle)
	{
		if (!DebugToggles.Contains(toggle))
		{
			toggle.SetMoveDebug(DebugLog, DebugDraw);
			DebugToggles.Add(toggle);
		}
	}

	public void UnregisterDebugToggle(IMoveDebugToggle toggle)
	{
		DebugToggles.Remove(toggle);
	}

	public void SetAllMoveDebug(bool debugLog, bool debugDraw)
	{
		DebugLog = debugLog;
		DebugDraw = debugDraw;
		foreach (IMoveDebugToggle debugToggle in DebugToggles)
		{
			debugToggle.SetMoveDebug(debugLog, debugDraw);
		}
	}

	public void AddPauseLock(string key)
	{
		PauseLocks[key] = true;
	}

	public void RemovePauseLock(string key)
	{
		PauseLocks.TryGetValue(key, out var value);
		if (value)
		{
			PauseLocks.Remove(key);
		}
	}

	public void SetInputMaxDegree(float degree)
	{
		MaxMoveDegree = degree;
	}

	public void SetInputScale(float scale)
	{
		InputScale = scale;
	}

	public bool HasInputMoveLimit()
	{
		return MaxMoveDegree > 0f;
	}

	public void GetFixInputMoveDirection(IVector direction, Vector @out)
	{
		if (ActorComp == null)
		{
			return;
		}
		TmpVector.DeepCopy(direction);
		if (!TmpVector.IsNearlyZero(9.999999747378752E-05) && !(MathUtils.Instance.GetAngleByVectorDot((IVector)(object)ActorComp.ActorForwardProxy, direction) <= (double)MaxMoveDegree))
		{
			ActorComp.ActorForwardProxy.CrossProduct(TmpVector, TmpVector2);
			bool flag = MathUtils.Instance.DotProduct((IVector)(object)TmpVector2, (IVector)(object)ActorComp.ActorUpProxy) > 0.0;
			TmpVector2.DeepCopy(ActorComp.ActorForwardProxy);
			TmpVector2.RotateAngleAxis((double)(flag ? MaxMoveDegree : (-1f * MaxMoveDegree)), ActorComp.ActorUpProxy, @out);
			if (InputScale != 1f)
			{
				@out.MultiplyEqual((double)InputScale);
			}
		}
	}

	public static void CreateStaticDefaultValue()
	{
		VelocityAdditionTotal = Vector.Create();
		VelocityAdditionDestination = Vector.Create();
	}

	public static void ResetStaticDefaultValue()
	{
		BaseMoveInheritCurveInternal = null;
		VelocityAdditionTotal = null;
		VelocityAdditionDestination = null;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BaseMoveComponent baseMoveComponent = (BaseMoveComponent)(object)componentTemplate;
		IsInputDrivenCharacter = baseMoveComponent.IsInputDrivenCharacter;
		if (baseMoveComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (baseMoveComponent.CharacterMovement == null)
		{
			CharacterMovement = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CharacterMovement), "CharacterMovement"))
		{
			return false;
		}
		if (baseMoveComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		if (baseMoveComponent.TimeScaleComp == null)
		{
			TimeScaleComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TimeScaleComp), "TimeScaleComp"))
		{
			return false;
		}
		if (baseMoveComponent.MoveControllerInternal == null)
		{
			MoveControllerInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveControllerInternal), "MoveControllerInternal"))
		{
			return false;
		}
		HasMoveInput = baseMoveComponent.HasMoveInput;
		ForceExitStateStop = baseMoveComponent.ForceExitStateStop;
		IsMoving = baseMoveComponent.IsMoving;
		Speed = baseMoveComponent.Speed;
		IsSpecialMove = baseMoveComponent.IsSpecialMove;
		NeedRootMotionWhenAttached = baseMoveComponent.NeedRootMotionWhenAttached;
		CanMoveWithDistanceInternal = baseMoveComponent.CanMoveWithDistanceInternal;
		CanMoveFromInputInternal = baseMoveComponent.CanMoveFromInputInternal;
		if (baseMoveComponent.InputMovementLocks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<string>(InputMovementLocks), "InputMovementLocks"))
		{
			return false;
		}
		DeltaTimeSeconds = baseMoveComponent.DeltaTimeSeconds;
		JumpUpRate = baseMoveComponent.JumpUpRate;
		ConfigChainLengthSquared = baseMoveComponent.ConfigChainLengthSquared;
		CurrentChainLengthSquared = baseMoveComponent.CurrentChainLengthSquared;
		if (baseMoveComponent.ChainCenter != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ChainCenter), "ChainCenter"))
		{
			return false;
		}
		if (baseMoveComponent.ChainTempPredicted != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ChainTempPredicted), "ChainTempPredicted"))
		{
			return false;
		}
		if (baseMoveComponent.ChainTempToCenter != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ChainTempToCenter), "ChainTempToCenter"))
		{
			return false;
		}
		RootMotionAfterTickId = baseMoveComponent.RootMotionAfterTickId;
		if (baseMoveComponent.LastFrameAnimRootMotionRotateAxis != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastFrameAnimRootMotionRotateAxis), "LastFrameAnimRootMotionRotateAxis"))
		{
			return false;
		}
		LastFrameAnimRootMotionRotateSpeed = baseMoveComponent.LastFrameAnimRootMotionRotateSpeed;
		if (baseMoveComponent.ForceSpeed != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ForceSpeed), "ForceSpeed"))
		{
			return false;
		}
		if (baseMoveComponent.Acceleration == null)
		{
			Acceleration = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Acceleration), "Acceleration"))
		{
			return false;
		}
		if (baseMoveComponent.PreviousVelocity != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PreviousVelocity), "PreviousVelocity"))
		{
			return false;
		}
		if (baseMoveComponent.TmpVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector), "TmpVector"))
		{
			return false;
		}
		if (baseMoveComponent.TmpVector2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector2), "TmpVector2"))
		{
			return false;
		}
		if (baseMoveComponent.TmpQuat != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpQuat), "TmpQuat"))
		{
			return false;
		}
		if (baseMoveComponent.TmpQuat2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpQuat2), "TmpQuat2"))
		{
			return false;
		}
		if (baseMoveComponent.TmpQuat3 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpQuat3), "TmpQuat3"))
		{
			return false;
		}
		if (baseMoveComponent.TmpQuat4 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpQuat4), "TmpQuat4"))
		{
			return false;
		}
		if (baseMoveComponent.TmpQuat5 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpQuat5), "TmpQuat5"))
		{
			return false;
		}
		if (baseMoveComponent.TmpRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpRotator), "TmpRotator"))
		{
			return false;
		}
		if (baseMoveComponent.TmpRotator2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpRotator2), "TmpRotator2"))
		{
			return false;
		}
		if (baseMoveComponent.TmpRotator3 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpRotator3), "TmpRotator3"))
		{
			return false;
		}
		if (baseMoveComponent.LevitationTargetRotation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LevitationTargetRotation), "LevitationTargetRotation"))
		{
			return false;
		}
		LevitationTargetRotationFrame = baseMoveComponent.LevitationTargetRotationFrame;
		PreviousAimYaw = baseMoveComponent.PreviousAimYaw;
		AimYawRate = baseMoveComponent.AimYawRate;
		RootMotionRotationBlendFromSpeed = baseMoveComponent.RootMotionRotationBlendFromSpeed;
		RootMotionRotationBlendElapsed = baseMoveComponent.RootMotionRotationBlendElapsed;
		IsFallingIntoWater = baseMoveComponent.IsFallingIntoWater;
		JumpFrameCount = baseMoveComponent.JumpFrameCount;
		CharHeightAboveGround = baseMoveComponent.CharHeightAboveGround;
		CharHeightAboveGroundDetectHeight = baseMoveComponent.CharHeightAboveGroundDetectHeight;
		CharHeightAboveWater = baseMoveComponent.CharHeightAboveWater;
		CharHeightAboveWaterDetectHeight = baseMoveComponent.CharHeightAboveWaterDetectHeight;
		if ((UnrealScriptStructProxy)(object)baseMoveComponent.CreatureProperty == (UnrealScriptStructProxy)null)
		{
			CreatureProperty = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureProperty), "CreatureProperty"))
		{
			return false;
		}
		if ((UnrealScriptStructProxy)(object)baseMoveComponent.DefaultMovementData == (UnrealScriptStructProxy)null)
		{
			DefaultMovementData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DefaultMovementData), "DefaultMovementData"))
		{
			return false;
		}
		if (baseMoveComponent.MovementDataMap == null)
		{
			MovementDataMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MovementDataMap), "MovementDataMap"))
		{
			return false;
		}
		if ((UnrealScriptStructProxy)(object)baseMoveComponent.MovementData == (UnrealScriptStructProxy)null)
		{
			MovementData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MovementData), "MovementData"))
		{
			return false;
		}
		if ((UnrealScriptStructProxy)(object)baseMoveComponent.CurrentMovementSettingsInternal == (UnrealScriptStructProxy)null)
		{
			CurrentMovementSettingsInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentMovementSettingsInternal), "CurrentMovementSettingsInternal"))
		{
			return false;
		}
		if (baseMoveComponent.CurrentMovementRotationSetting != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentMovementRotationSetting), "CurrentMovementRotationSetting"))
		{
			return false;
		}
		if (baseMoveComponent.UnifiedStateComponent == null)
		{
			UnifiedStateComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UnifiedStateComponent), "UnifiedStateComponent"))
		{
			return false;
		}
		HasBaseMovement = baseMoveComponent.HasBaseMovement;
		OldMovementMode = baseMoveComponent.OldMovementMode;
		IsHidden = baseMoveComponent.IsHidden;
		HasDeltaBaseMovementData = baseMoveComponent.HasDeltaBaseMovementData;
		DeltaBaseMovementOffset = baseMoveComponent.DeltaBaseMovementOffset;
		DeltaBaseMovementSpeed = baseMoveComponent.DeltaBaseMovementSpeed;
		DeltaConveyBeltSpeed = baseMoveComponent.DeltaConveyBeltSpeed;
		if (baseMoveComponent.DeltaBaseMovementQuat == null)
		{
			DeltaBaseMovementQuat = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DeltaBaseMovementQuat), "DeltaBaseMovementQuat"))
		{
			return false;
		}
		if (baseMoveComponent.BasedMovementActor == null)
		{
			BasedMovementActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BasedMovementActor), "BasedMovementActor"))
		{
			return false;
		}
		if (baseMoveComponent.BasePlatform == null)
		{
			BasePlatform = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BasePlatform), "BasePlatform"))
		{
			return false;
		}
		IsLockedRotation = baseMoveComponent.IsLockedRotation;
		if (baseMoveComponent.RotationLocks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<string>(RotationLocks), "RotationLocks"))
		{
			return false;
		}
		CaptureFacingMode = baseMoveComponent.CaptureFacingMode;
		HasCapturedFacing = baseMoveComponent.HasCapturedFacing;
		if (baseMoveComponent.CapturedFacingRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CapturedFacingRotator), "CapturedFacingRotator"))
		{
			return false;
		}
		SpeedLockFrame = baseMoveComponent.SpeedLockFrame;
		OverrideMaxSpeed = baseMoveComponent.OverrideMaxSpeed;
		if (baseMoveComponent.VelocityVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VelocityVector), "VelocityVector"))
		{
			return false;
		}
		IsStopInternal = baseMoveComponent.IsStopInternal;
		if ((UnrealScriptStructProxy)(object)baseMoveComponent.DebugMovementSetting == (UnrealScriptStructProxy)null)
		{
			DebugMovementSetting = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DebugMovementSetting), "DebugMovementSetting"))
		{
			return false;
		}
		UseDebugMovementSetting = baseMoveComponent.UseDebugMovementSetting;
		WalkOffCount = baseMoveComponent.WalkOffCount;
		PerchEdgeDirectionCount = baseMoveComponent.PerchEdgeDirectionCount;
		CannotResponseInputCount = baseMoveComponent.CannotResponseInputCount;
		if (baseMoveComponent.CapsuleOffset == null)
		{
			CapsuleOffset = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CapsuleOffset), "CapsuleOffset"))
		{
			return false;
		}
		if (baseMoveComponent.SphereTrace == null)
		{
			SphereTrace = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SphereTrace), "SphereTrace"))
		{
			return false;
		}
		if (baseMoveComponent.WaterSphereTrace == null)
		{
			WaterSphereTrace = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WaterSphereTrace), "WaterSphereTrace"))
		{
			return false;
		}
		AccelerationChangeMoveState = baseMoveComponent.AccelerationChangeMoveState;
		if (baseMoveComponent.AccelerationLerpCurve == null)
		{
			AccelerationLerpCurve = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AccelerationLerpCurve), "AccelerationLerpCurve"))
		{
			return false;
		}
		DefaultFallingHorizontalMaxSpeed = baseMoveComponent.DefaultFallingHorizontalMaxSpeed;
		FallingHorizontalMaxSpeed = baseMoveComponent.FallingHorizontalMaxSpeed;
		DesireMaxAccelerationLerpTime = baseMoveComponent.DesireMaxAccelerationLerpTime;
		MaxAccelerationLerpTime = baseMoveComponent.MaxAccelerationLerpTime;
		IsNeedDelayCheckWalkOffLedge = baseMoveComponent.IsNeedDelayCheckWalkOffLedge;
		WalkOffLedgeCheckFrame = baseMoveComponent.WalkOffLedgeCheckFrame;
		TurnRate = baseMoveComponent.TurnRate;
		IsRegionMoveMode = baseMoveComponent.IsRegionMoveMode;
		if (baseMoveComponent.GravityDirectInternal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GravityDirectInternal), "GravityDirectInternal"))
		{
			return false;
		}
		if (baseMoveComponent.GravityUpInternal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GravityUpInternal), "GravityUpInternal"))
		{
			return false;
		}
		IsStandardGravityInternal = baseMoveComponent.IsStandardGravityInternal;
		if (baseMoveComponent.JumpDelayTimer == null)
		{
			JumpDelayTimer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)JumpDelayTimer), "JumpDelayTimer"))
		{
			return false;
		}
		GroundedTimeUe = baseMoveComponent.GroundedTimeUe;
		VelocityAdditionIncId = baseMoveComponent.VelocityAdditionIncId;
		if (baseMoveComponent.VelocityAdditionMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VelocityAdditionMap), "VelocityAdditionMap"))
		{
			return false;
		}
		if (baseMoveComponent.VelocityAdditionMapByMesh != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VelocityAdditionMapByMesh), "VelocityAdditionMapByMesh"))
		{
			return false;
		}
		AddMoveOffset = baseMoveComponent.AddMoveOffset;
		if (baseMoveComponent.AddMoveRotation == null)
		{
			AddMoveRotation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AddMoveRotation), "AddMoveRotation"))
		{
			return false;
		}
		if (baseMoveComponent.CurrentGravityScale == null)
		{
			CurrentGravityScale = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentGravityScale), "CurrentGravityScale"))
		{
			return false;
		}
		HasInputPrevFrame = baseMoveComponent.HasInputPrevFrame;
		if (baseMoveComponent.DebugToggles != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DebugToggles), "DebugToggles"))
		{
			return false;
		}
		DebugLog = baseMoveComponent.DebugLog;
		DebugDraw = baseMoveComponent.DebugDraw;
		if (baseMoveComponent.PauseLocks == null)
		{
			PauseLocks = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PauseLocks), "PauseLocks"))
		{
			return false;
		}
		MaxMoveDegree = baseMoveComponent.MaxMoveDegree;
		InputScale = baseMoveComponent.InputScale;
		return true;
	}
}
