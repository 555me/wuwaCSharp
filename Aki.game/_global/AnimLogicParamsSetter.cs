using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using UnrealEngine;

public class AnimLogicParamsSetter
{
	public bool AcceptedNewBeHit;

	public EHitAnim BeHitAnim;

	public bool EnterFk;

	public bool DoubleHitInAir;

	public Vector BeHitDirect = Vector.Create();

	public Vector BeHitLocation = Vector.Create();

	public FName BeHitSocketName = FNameUtil.EMPTY;

	public FName BeHitBone = FNameUtil.EMPTY;

	public ECharMoveState CharMoveState;

	public ECharPositionState CharPositionState;

	public ECharDirectionState CharCameraState = ECharDirectionState.FaceDirection;

	public float BattleIdleTime = -0f;

	public float DegMovementSlope;

	public Vector SightDirect = Vector.Create();

	public bool RagQuitState;

	public bool IsJump;

	public Vector Acceleration = Vector.Create();

	public bool IsMoving;

	public bool ForceExitStateStop;

	public float Speed;

	public bool EnableAdditiveTurn;

	public Vector InputDirect = Vector.Create();

	public bool IsFallingIntoWater;

	public float GroundedTime = -0f;

	public bool HasMoveInput;

	public CSharpScript.Game.NewWorld.Character.Common.Component.Move.SClimbInfo ClimbInfo = new CSharpScript.Game.NewWorld.Character.Common.Component.Move.SClimbInfo();

	public CSharpScript.Game.NewWorld.Character.Common.Component.Move.SClimbState ClimbState = new CSharpScript.Game.NewWorld.Character.Common.Component.Move.SClimbState();

	public float ClimbRadius;

	public Rotator InputRotator = Rotator.Create();

	public Rotator ExtraFaceBSRotator = Rotator.Create();

	public float ClimbOnWallAngle;

	public float SprintSwimOffset;

	public float SprintSwimOffsetLerpSpeed;

	public Vector SlideForward = Vector.Create();

	public bool SlideSwitchThisFrame;

	public bool SlideStandMode;

	public float JumpUpRate = -0f;

	public int SkillTarget;

	public int HateTarget;

	public double LastActiveSkillTime;

	public int SitDownDirect = -1;

	public int StandUpDirect = -1;

	public int SitDownType;

	public bool SitDown;

	public bool IsInPerformingPlot;

	public bool IsInSequence;

	public bool IsInSplineMove;

	public bool IsInUiCamera;

	public Vector2D LookAt = Vector2D.Create();

	public bool EnableBlendSpaceLookAt;

	public SightLockMode CameraMode;

	public bool IsDriver;

	public bool IsOnVehicle;

	public bool IsOnVehicleWithOther;

	public bool IsLeavingVehicle;

	public int VehicleType;

	public bool EnableLowerBlend;

	public bool EnableLeftArmBlend;

	public bool EnableRightArmBlend;

	public bool IsHoldingHands;

	public bool IsBeHoldingHands;

	public bool IsHoldingHandsReachable;

	public bool IsAcceptingInvitation;

	public IkTarget LeftHandIkTarget = new IkTarget();

	public IkTarget RightHandIkTarget = new IkTarget();

	public bool IgnoreMontageBlinkCurve;

	public bool DisableBlink;

	public bool DisableHumanIk;

	public bool IsRegionMoveMode;

	public Vector FloatingLocalDirection = Vector.Create();

	public float FloatingMoveMix;

	public Vector HookTargetLocation = Vector.Create();

	public bool IsVehicleImpact;

	public float VehicleCollisionAngle;

	public float VehicleCollisionStrength;

	public float YawInPassengerCoordinate;

	public Vector VehicleVelocity = Vector.Create();

	public bool IsRailSlideMove;

	public bool IsAirRailSlideMove;

	public ERailSlideJumpType RailSlideJumpType;

	public bool UseLandAnimation;

	public ERailSlideAnimType RailSlideAnimType;

	public float QuadrupedFrontTurnAngle;

	public float QuadrupedTurnStartAngle;

	public float QuadrupedLeanAlpha;

	public float QuadrupedSmoothedTurnAngle;

	public float QuadrupedRawTurnAngleNormalized;

	public AnimLogicParamsSetter()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
	}
}
