#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.KuroAnimInstanceRole")]
[UnrealStructLayout(3952, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 3952)]
public class UKuroAnimInstanceRole : UKuroAnimInstanceChar, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAnim.KuroAnimInstanceRole";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ValidPerformanceIndexes;

	private TArray<int>? _ValidPerformanceIndexes;

	internal static int __PropertyOffset_FloorSpeed;

	internal static int __PropertyOffset_bCanbeInterrupt;

	internal static int __PropertyOffset_bMoveBlock;

	internal static int __PropertyOffset_TimeSeconds;

	internal static int __PropertyOffset_bIsNotNPC;

	internal static int __PropertyOffset_ChangeRoleCount;

	internal static int __PropertyOffset_bHasNPCTag;

	internal static int __PropertyOffset_bIsGoingToMove;

	internal static int __PropertyOffset_TurnMix;

	internal static int __PropertyOffset_SpeedMix;

	internal static int __PropertyOffset_LerpSpeedAlpha;

	internal static int __PropertyOffset_AimMoveMix;

	internal static int __PropertyOffset_LocalAccel;

	internal static int __PropertyOffset_GroundMovePlayRate;

	internal static int __PropertyOffset_WalkRunMix;

	internal static int __PropertyOffset_StepSizeMix;

	internal static int __PropertyOffset_AccelLerpMix;

	internal static int __PropertyOffset_AimYaw;

	internal static int __PropertyOffset_AimPitch;

	internal static int __PropertyOffset_bIsFightStand;

	internal static int __PropertyOffset_MoveMix;

	internal static int __PropertyOffset_CachePercentLR;

	internal static int __PropertyOffset_CachePercentFB;

	internal static int __PropertyOffset_StandTurnAngle;

	internal static int __PropertyOffset_bNeedUpdateStandTurnAngle;

	internal static int __PropertyOffset_LandSpeedIndex;

	internal static int __PropertyOffset_FallingSpeed;

	internal static int __PropertyOffset_ForecastLandWeight;

	internal static int __PropertyOffset_AirVelocity;

	internal static int __PropertyOffset_AirTargetYaw;

	internal static int __PropertyOffset_GlideMix;

	internal static int __PropertyOffset_SlideMix;

	internal static int __PropertyOffset_AirSlideMix;

	internal static int __PropertyOffset_HookRopeMix;

	internal static int __PropertyOffset_HookRopeSucceedSpeed;

	internal static int __PropertyOffset_JumpMix;

	internal static int __PropertyOffset_AirRelativeVelocity;

	internal static int __PropertyOffset_SwimRootOffset;

	internal static int __PropertyOffset_SwimAccelOffset;

	internal static int __PropertyOffset_SwimAccelOffsetReal;

	internal static int __PropertyOffset_SwimMix;

	internal static int __PropertyOffset_DivingMix;

	internal static int __PropertyOffset_CustomMovementInput;

	internal static int __PropertyOffset_FastClimbMix;

	internal static int __PropertyOffset_ClimbBrakeMix;

	internal static int __PropertyOffset_bIsClimbMoving;

	internal static int __PropertyOffset_ClimbRadius;

	internal static int __PropertyOffset_ClimbDirection;

	internal static int __PropertyOffset_ValidClimbDirection;

	internal static int __PropertyOffset_IKMode;

	internal static int __PropertyOffset_bIKNoLerp;

	internal static int __PropertyOffset_ComprehensiveRotator;

	internal static int __PropertyOffset_BeHitStandardizedDirect;

	internal static int __PropertyOffset_BeHitSocketLocation;

	internal static int __PropertyOffset_SightLockAlpha;

	internal static int __PropertyOffset_SightLockDirect;

	internal static int __PropertyOffset_bInAimShotEnd;

	internal static int __PropertyOffset_AimYawMix;

	internal static int __PropertyOffset_FreezeCountDown;

	internal static int __PropertyOffset_bStateStop;

	internal static int __PropertyOffset_bStateSprintStop;

	internal static int __PropertyOffset_bStateRunStop;

	internal static int __PropertyOffset_bStateWalkStop;

	internal static int __PropertyOffset_bStateGround;

	internal static int __PropertyOffset_bStateStand;

	internal static int __PropertyOffset_bStateGroundSprint;

	internal static int __PropertyOffset_bStateGroundRun;

	internal static int __PropertyOffset_bStateGroundWalk;

	internal static int __PropertyOffset_bStateClimb;

	internal static int __PropertyOffset_bStateAir;

	internal static int __PropertyOffset_bStateSki;

	internal static int __PropertyOffset_bStateNormalSki;

	internal static int __PropertyOffset_bStateAirSlide;

	internal static int __PropertyOffset_bStateAirGlide;

	internal static int __PropertyOffset_bStateAirKite;

	internal static int __PropertyOffset_bStateWater;

	internal static int __PropertyOffset_bStateSkill;

	internal static int __PropertyOffset_bStateLockDirection;

	internal static int __PropertyOffset_bStateAimDirection;

	internal static int __PropertyOffset_bStateFaceDirection;

	internal static int __PropertyOffset_bStateBeHit;

	internal static int __PropertyOffset_bStateHitPush;

	internal static int __PropertyOffset_bStateBeHitFly;

	internal static int __PropertyOffset_bStateDying;

	internal static int __PropertyOffset_bStateDrown;

	internal static int __PropertyOffset_bStateInBattle;

	internal static int __PropertyOffset_bStateEnterBattle;

	internal static int __PropertyOffset_bStateKeepSprint;

	internal static int __PropertyOffset_bStateFastSwim;

	internal static int __PropertyOffset_bStateSit;

	internal static int __PropertyOffset_bStateXA;

	internal static int __PropertyOffset_bStateAreaSportMode;

	internal static int __PropertyOffset_bStateAreaSportModeKeep;

	internal static int __PropertyOffset_bStateVehicleDriveMoto;

	internal static int __PropertyOffset_bCharacterStateAreaSportMode;

	internal static int __PropertyOffset_bStateOverlapBaseAnim;

	internal static int __PropertyOffset_bUseAdditive;

	internal static int __PropertyOffset_bUseOverlapLayerAdditive;

	internal static int __PropertyOffset_bStateLowerRightTurnBlending;

	internal static int __PropertyOffset_bStateLowerBlending;

	internal static int __PropertyOffset_bStateWholeBodyBlend;

	internal static int __PropertyOffset_bStateUseSpecialStateMachine;

	internal static int __PropertyOffset_bStateFastBlend;

	internal static int __PropertyOffset_bUseArmAdditive;

	internal static int __PropertyOffset_bStateLeftArmBlend;

	internal static int __PropertyOffset_bStateRightArmBlend;

	internal static int __PropertyOffset_LowerBlendAlpha;

	internal static int __PropertyOffset_bStateCast;

	internal static int __PropertyOffset_bStateCastThrowing;

	internal static int __PropertyOffset_bStateCastSelecting;

	internal static int __PropertyOffset_bStateCastCasting;

	internal static int __PropertyOffset_bStateMoveShot;

	internal static int __PropertyOffset_bStateHoldShot;

	internal static int __PropertyOffset_bStateAiming;

	internal static int __PropertyOffset_bStateGeneralAiming;

	internal static int __PropertyOffset_bStateShotNotify;

	internal static int __PropertyOffset_bStateFixHook;

	internal static int __PropertyOffset_bStateAirNormalShot;

	internal static int __PropertyOffset_bStateAirNormalShotLeft;

	internal static int __PropertyOffset_bStateAirNormalShotRight;

	internal static int __PropertyOffset_bStateAirNormalShotFall;

	internal static int __PropertyOffset_bStateBurst;

	internal static int __PropertyOffset_bStateInBurst;

	internal static int __PropertyOffset_bStateLimitForward;

	internal static int __PropertyOffset_bStateLimitBackward;

	internal static int __PropertyOffset_bLandRollWhenDying;

	internal static int __PropertyOffset_bCaught;

	internal static int __PropertyOffset_bRagDollQuit;

	internal static int __PropertyOffset_bDisablePerformance;

	internal static int __PropertyOffset_ExpresionAlpha;

	internal static int __PropertyOffset_bEpresion;

	internal static int __PropertyOffset_PerformanceCountDown;

	internal static int __PropertyOffset_bPerformance;

	internal static int __PropertyOffset_PerformanceIndex;

	internal static int __PropertyOffset_bAllowPerformance;

	internal static int __PropertyOffset_bAllowManualPerformance;

	internal static int __PropertyOffset_AllowManualPerformanceIndex;

	internal static int __PropertyOffset_bAllowManualPerformanceLoop;

	internal static int __PropertyOffset_bAcceptNewSkill;

	internal static int __PropertyOffset_bStageMotionSki;

	internal static int __PropertyOffset_bHugeItemPull;

	internal static int __PropertyOffset_bHugeItemPullAngle;

	internal static int __PropertyOffset_SizeToCharHeightMap;

	private TMap<string, float>? _SizeToCharHeightMap;

	internal static int __PropertyOffset_LandSpeedThresholds;

	internal static int __PropertyOffset_SpeedMixLerp;

	internal static int __PropertyOffset_GroundLeanLerp;

	internal static int __PropertyOffset_AnimWalkSpeed;

	internal static int __PropertyOffset_AnimRunSpeed;

	internal static int __PropertyOffset_AnimSprintSpeed;

	internal static int __PropertyOffset_AirLeanLerp;

	internal static int __PropertyOffset_JumpMixLerp;

	internal static int __PropertyOffset_SlideRotateLerp;

	internal static int __PropertyOffset_SlideRotateLerp2;

	internal static int __PropertyOffset_DivingSwimMixScale;

	internal static int __PropertyOffset_DivingYawRateToOffsetScale;

	internal static int __PropertyOffset_StandWalkStepCurve;

	internal static int __PropertyOffset_StandRunStepCurve;

	internal static int __PropertyOffset_ForecastLandCurve;

	internal static int __PropertyOffset_RelativeSpeedBlendCurve;

	internal static int __PropertyOffset_AirLeanCurve;

	internal static int __PropertyOffset_AngelToStepLengthCurve;

	internal static int __PropertyOffset_AngleToStepFrequencyCurve;

	internal static int __PropertyOffset_FkMaterialControllerData;

	internal static int __PropertyOffset_XAUDBlend;

	internal static int __PropertyOffset_XARLBlend;

	internal static int __PropertyOffset_bMovingPlatformMoving;

	internal static int __PropertyOffset_MovingPlatIKAlpha;

	internal static int __PropertyOffset_UphillLeanForward;

	internal static int __PropertyOffset_UphillIKDiminish;

	internal static int __PropertyOffset_bIsVehicleImpact;

	internal static int __PropertyOffset_VehicleCollisionAlpha;

	internal static int __PropertyOffset_VehicleCollisionAngle;

	internal static int __PropertyOffset_VehicleCollisionStrength;

	internal static int __PropertyOffset_VehicleCollisionMix;

	internal static int __PropertyOffset_VehicleSeatRot;

	internal static int __PropertyOffset_bIsGondolaClimbWaterfall;

	internal static int __PropertyOffset_bIsSuddenStop;

	internal static int __PropertyOffset_bIsSuddenMove;

	internal static int __PropertyOffset_SuddenMoveCd;

	internal static int __PropertyOffset_VehicleSuddenMoveMix;

	internal static int __PropertyOffset_LastForwardSpeed;

	internal static int __PropertyOffset_CurForwardSpeed;

	internal static int __PropertyOffset_StartWalkBlendTime;

	internal static int __PropertyOffset_StartRunBlendTime;

	public TArray<int> ValidPerformanceIndexes
	{
		get
		{
			FastCheckIsValid();
			return _ValidPerformanceIndexes ?? (_ValidPerformanceIndexes = new TArray<int>(NativePtr + __PropertyOffset_ValidPerformanceIndexes, this));
		}
		set
		{
			ValidPerformanceIndexes.CopyAssign(value);
		}
	}

	public unsafe float FloorSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FloorSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FloorSpeed) = value;
		}
	}

	public unsafe bool bCanbeInterrupt
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCanbeInterrupt);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCanbeInterrupt) = value;
		}
	}

	public unsafe bool bMoveBlock
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bMoveBlock);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bMoveBlock) = value;
		}
	}

	public unsafe float TimeSeconds
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TimeSeconds);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TimeSeconds) = value;
		}
	}

	public unsafe bool bIsNotNPC
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsNotNPC);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsNotNPC) = value;
		}
	}

	public unsafe int ChangeRoleCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ChangeRoleCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ChangeRoleCount) = value;
		}
	}

	public unsafe bool bHasNPCTag
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bHasNPCTag);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bHasNPCTag) = value;
		}
	}

	public unsafe bool bIsGoingToMove
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsGoingToMove);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsGoingToMove) = value;
		}
	}

	public unsafe float TurnMix
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TurnMix);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TurnMix) = value;
		}
	}

	public unsafe FVeloctiyBlend SpeedMix
	{
		get
		{
			return *(FVeloctiyBlend*)(NativePtr + __PropertyOffset_SpeedMix);
		}
		set
		{
			*(FVeloctiyBlend*)(NativePtr + __PropertyOffset_SpeedMix) = value;
		}
	}

	public unsafe float LerpSpeedAlpha
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LerpSpeedAlpha);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LerpSpeedAlpha) = value;
		}
	}

	public unsafe FVector2D AimMoveMix
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_AimMoveMix);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_AimMoveMix) = value;
		}
	}

	public unsafe FVector LocalAccel
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_LocalAccel);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_LocalAccel) = value;
		}
	}

	public unsafe float GroundMovePlayRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GroundMovePlayRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GroundMovePlayRate) = value;
		}
	}

	public unsafe float WalkRunMix
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WalkRunMix);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WalkRunMix) = value;
		}
	}

	public unsafe float StepSizeMix
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StepSizeMix);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StepSizeMix) = value;
		}
	}

	public unsafe FVeloctiyBlend AccelLerpMix
	{
		get
		{
			return *(FVeloctiyBlend*)(NativePtr + __PropertyOffset_AccelLerpMix);
		}
		set
		{
			*(FVeloctiyBlend*)(NativePtr + __PropertyOffset_AccelLerpMix) = value;
		}
	}

	public unsafe float AimYaw
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AimYaw);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AimYaw) = value;
		}
	}

	public unsafe float AimPitch
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AimPitch);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AimPitch) = value;
		}
	}

	public unsafe bool bIsFightStand
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsFightStand);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsFightStand) = value;
		}
	}

	public unsafe FVector2D MoveMix
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_MoveMix);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_MoveMix) = value;
		}
	}

	public unsafe float CachePercentLR
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CachePercentLR);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CachePercentLR) = value;
		}
	}

	public unsafe float CachePercentFB
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CachePercentFB);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CachePercentFB) = value;
		}
	}

	public unsafe float StandTurnAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StandTurnAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StandTurnAngle) = value;
		}
	}

	public unsafe bool bNeedUpdateStandTurnAngle
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bNeedUpdateStandTurnAngle);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bNeedUpdateStandTurnAngle) = value;
		}
	}

	public unsafe int LandSpeedIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LandSpeedIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LandSpeedIndex) = value;
		}
	}

	public unsafe float FallingSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FallingSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FallingSpeed) = value;
		}
	}

	public unsafe float ForecastLandWeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ForecastLandWeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ForecastLandWeight) = value;
		}
	}

	public unsafe FVector AirVelocity
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_AirVelocity);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_AirVelocity) = value;
		}
	}

	public unsafe float AirTargetYaw
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AirTargetYaw);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AirTargetYaw) = value;
		}
	}

	public unsafe FVector GlideMix
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_GlideMix);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_GlideMix) = value;
		}
	}

	public unsafe float SlideMix
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SlideMix);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SlideMix) = value;
		}
	}

	public unsafe FVector AirSlideMix
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_AirSlideMix);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_AirSlideMix) = value;
		}
	}

	public unsafe FVector HookRopeMix
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_HookRopeMix);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_HookRopeMix) = value;
		}
	}

	public unsafe bool HookRopeSucceedSpeed
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_HookRopeSucceedSpeed);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_HookRopeSucceedSpeed) = value;
		}
	}

	public unsafe float JumpMix
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_JumpMix);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_JumpMix) = value;
		}
	}

	public unsafe FVector AirRelativeVelocity
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_AirRelativeVelocity);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_AirRelativeVelocity) = value;
		}
	}

	public unsafe FVector SwimRootOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_SwimRootOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_SwimRootOffset) = value;
		}
	}

	public unsafe float SwimAccelOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SwimAccelOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SwimAccelOffset) = value;
		}
	}

	public unsafe float SwimAccelOffsetReal
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SwimAccelOffsetReal);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SwimAccelOffsetReal) = value;
		}
	}

	public unsafe float SwimMix
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SwimMix);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SwimMix) = value;
		}
	}

	public unsafe float DivingMix
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DivingMix);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DivingMix) = value;
		}
	}

	public unsafe FVector CustomMovementInput
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_CustomMovementInput);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_CustomMovementInput) = value;
		}
	}

	public unsafe float FastClimbMix
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FastClimbMix);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FastClimbMix) = value;
		}
	}

	public unsafe float ClimbBrakeMix
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ClimbBrakeMix);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ClimbBrakeMix) = value;
		}
	}

	public unsafe bool bIsClimbMoving
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsClimbMoving);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsClimbMoving) = value;
		}
	}

	public unsafe float ClimbRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ClimbRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ClimbRadius) = value;
		}
	}

	public unsafe int ClimbDirection
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ClimbDirection);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ClimbDirection) = value;
		}
	}

	public unsafe int ValidClimbDirection
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ValidClimbDirection);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ValidClimbDirection) = value;
		}
	}

	public unsafe KuroHumanIKMode IKMode
	{
		get
		{
			return *(KuroHumanIKMode*)(NativePtr + __PropertyOffset_IKMode);
		}
		set
		{
			*(KuroHumanIKMode*)(NativePtr + __PropertyOffset_IKMode) = value;
		}
	}

	public unsafe bool bIKNoLerp
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIKNoLerp);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIKNoLerp) = value;
		}
	}

	public unsafe FRotator ComprehensiveRotator
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_ComprehensiveRotator);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_ComprehensiveRotator) = value;
		}
	}

	public unsafe FVector BeHitStandardizedDirect
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_BeHitStandardizedDirect);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_BeHitStandardizedDirect) = value;
		}
	}

	public unsafe FVector BeHitSocketLocation
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_BeHitSocketLocation);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_BeHitSocketLocation) = value;
		}
	}

	public unsafe float SightLockAlpha
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SightLockAlpha);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SightLockAlpha) = value;
		}
	}

	public unsafe FVector SightLockDirect
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_SightLockDirect);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_SightLockDirect) = value;
		}
	}

	public unsafe bool bInAimShotEnd
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bInAimShotEnd);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bInAimShotEnd) = value;
		}
	}

	public unsafe float AimYawMix
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AimYawMix);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AimYawMix) = value;
		}
	}

	public unsafe int FreezeCountDown
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_FreezeCountDown);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_FreezeCountDown) = value;
		}
	}

	public unsafe bool bStateStop
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateStop);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateStop) = value;
		}
	}

	public unsafe bool bStateSprintStop
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateSprintStop);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateSprintStop) = value;
		}
	}

	public unsafe bool bStateRunStop
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateRunStop);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateRunStop) = value;
		}
	}

	public unsafe bool bStateWalkStop
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateWalkStop);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateWalkStop) = value;
		}
	}

	public unsafe bool bStateGround
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateGround);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateGround) = value;
		}
	}

	public unsafe bool bStateStand
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateStand);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateStand) = value;
		}
	}

	public unsafe bool bStateGroundSprint
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateGroundSprint);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateGroundSprint) = value;
		}
	}

	public unsafe bool bStateGroundRun
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateGroundRun);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateGroundRun) = value;
		}
	}

	public unsafe bool bStateGroundWalk
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateGroundWalk);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateGroundWalk) = value;
		}
	}

	public unsafe bool bStateClimb
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateClimb);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateClimb) = value;
		}
	}

	public unsafe bool bStateAir
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateAir);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateAir) = value;
		}
	}

	public unsafe bool bStateSki
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateSki);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateSki) = value;
		}
	}

	public unsafe bool bStateNormalSki
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateNormalSki);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateNormalSki) = value;
		}
	}

	public unsafe bool bStateAirSlide
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateAirSlide);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateAirSlide) = value;
		}
	}

	public unsafe bool bStateAirGlide
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateAirGlide);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateAirGlide) = value;
		}
	}

	public unsafe bool bStateAirKite
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateAirKite);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateAirKite) = value;
		}
	}

	public unsafe bool bStateWater
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateWater);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateWater) = value;
		}
	}

	public unsafe bool bStateSkill
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateSkill);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateSkill) = value;
		}
	}

	public unsafe bool bStateLockDirection
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateLockDirection);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateLockDirection) = value;
		}
	}

	public unsafe bool bStateAimDirection
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateAimDirection);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateAimDirection) = value;
		}
	}

	public unsafe bool bStateFaceDirection
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateFaceDirection);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateFaceDirection) = value;
		}
	}

	public unsafe bool bStateBeHit
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateBeHit);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateBeHit) = value;
		}
	}

	public unsafe bool bStateHitPush
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateHitPush);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateHitPush) = value;
		}
	}

	public unsafe bool bStateBeHitFly
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateBeHitFly);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateBeHitFly) = value;
		}
	}

	public unsafe bool bStateDying
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateDying);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateDying) = value;
		}
	}

	public unsafe bool bStateDrown
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateDrown);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateDrown) = value;
		}
	}

	public unsafe bool bStateInBattle
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateInBattle);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateInBattle) = value;
		}
	}

	public unsafe bool bStateEnterBattle
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateEnterBattle);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateEnterBattle) = value;
		}
	}

	public unsafe bool bStateKeepSprint
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateKeepSprint);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateKeepSprint) = value;
		}
	}

	public unsafe bool bStateFastSwim
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateFastSwim);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateFastSwim) = value;
		}
	}

	public unsafe bool bStateSit
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateSit);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateSit) = value;
		}
	}

	public unsafe bool bStateXA
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateXA);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateXA) = value;
		}
	}

	public unsafe bool bStateAreaSportMode
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateAreaSportMode);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateAreaSportMode) = value;
		}
	}

	public unsafe bool bStateAreaSportModeKeep
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateAreaSportModeKeep);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateAreaSportModeKeep) = value;
		}
	}

	public unsafe bool bStateVehicleDriveMoto
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateVehicleDriveMoto);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateVehicleDriveMoto) = value;
		}
	}

	public unsafe bool bCharacterStateAreaSportMode
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCharacterStateAreaSportMode);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCharacterStateAreaSportMode) = value;
		}
	}

	public unsafe bool bStateOverlapBaseAnim
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateOverlapBaseAnim);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateOverlapBaseAnim) = value;
		}
	}

	public unsafe bool bUseAdditive
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseAdditive);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseAdditive) = value;
		}
	}

	public unsafe bool bUseOverlapLayerAdditive
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseOverlapLayerAdditive);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseOverlapLayerAdditive) = value;
		}
	}

	public unsafe bool bStateLowerRightTurnBlending
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateLowerRightTurnBlending);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateLowerRightTurnBlending) = value;
		}
	}

	public unsafe bool bStateLowerBlending
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateLowerBlending);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateLowerBlending) = value;
		}
	}

	public unsafe bool bStateWholeBodyBlend
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateWholeBodyBlend);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateWholeBodyBlend) = value;
		}
	}

	public unsafe bool bStateUseSpecialStateMachine
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateUseSpecialStateMachine);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateUseSpecialStateMachine) = value;
		}
	}

	public unsafe bool bStateFastBlend
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateFastBlend);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateFastBlend) = value;
		}
	}

	public unsafe bool bUseArmAdditive
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseArmAdditive);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseArmAdditive) = value;
		}
	}

	public unsafe bool bStateLeftArmBlend
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateLeftArmBlend);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateLeftArmBlend) = value;
		}
	}

	public unsafe bool bStateRightArmBlend
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateRightArmBlend);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateRightArmBlend) = value;
		}
	}

	public unsafe float LowerBlendAlpha
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LowerBlendAlpha);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LowerBlendAlpha) = value;
		}
	}

	public unsafe bool bStateCast
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateCast);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateCast) = value;
		}
	}

	public unsafe bool bStateCastThrowing
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateCastThrowing);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateCastThrowing) = value;
		}
	}

	public unsafe bool bStateCastSelecting
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateCastSelecting);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateCastSelecting) = value;
		}
	}

	public unsafe bool bStateCastCasting
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateCastCasting);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateCastCasting) = value;
		}
	}

	public unsafe bool bStateMoveShot
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateMoveShot);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateMoveShot) = value;
		}
	}

	public unsafe bool bStateHoldShot
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateHoldShot);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateHoldShot) = value;
		}
	}

	public unsafe bool bStateAiming
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateAiming);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateAiming) = value;
		}
	}

	public unsafe bool bStateGeneralAiming
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateGeneralAiming);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateGeneralAiming) = value;
		}
	}

	public unsafe bool bStateShotNotify
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateShotNotify);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateShotNotify) = value;
		}
	}

	public unsafe bool bStateFixHook
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateFixHook);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateFixHook) = value;
		}
	}

	public unsafe bool bStateAirNormalShot
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateAirNormalShot);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateAirNormalShot) = value;
		}
	}

	public unsafe bool bStateAirNormalShotLeft
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateAirNormalShotLeft);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateAirNormalShotLeft) = value;
		}
	}

	public unsafe bool bStateAirNormalShotRight
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateAirNormalShotRight);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateAirNormalShotRight) = value;
		}
	}

	public unsafe bool bStateAirNormalShotFall
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateAirNormalShotFall);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateAirNormalShotFall) = value;
		}
	}

	public unsafe bool bStateBurst
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateBurst);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateBurst) = value;
		}
	}

	public unsafe bool bStateInBurst
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateInBurst);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateInBurst) = value;
		}
	}

	public unsafe bool bStateLimitForward
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateLimitForward);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateLimitForward) = value;
		}
	}

	public unsafe bool bStateLimitBackward
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStateLimitBackward);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStateLimitBackward) = value;
		}
	}

	public unsafe bool bLandRollWhenDying
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bLandRollWhenDying);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bLandRollWhenDying) = value;
		}
	}

	public unsafe bool bCaught
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCaught);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCaught) = value;
		}
	}

	public unsafe bool bRagDollQuit
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRagDollQuit);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRagDollQuit) = value;
		}
	}

	public unsafe bool bDisablePerformance
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDisablePerformance);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDisablePerformance) = value;
		}
	}

	public unsafe float ExpresionAlpha
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ExpresionAlpha);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ExpresionAlpha) = value;
		}
	}

	public unsafe bool bEpresion
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEpresion);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEpresion) = value;
		}
	}

	public unsafe float PerformanceCountDown
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PerformanceCountDown);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PerformanceCountDown) = value;
		}
	}

	public unsafe bool bPerformance
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPerformance);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPerformance) = value;
		}
	}

	public unsafe int PerformanceIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PerformanceIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PerformanceIndex) = value;
		}
	}

	public unsafe bool bAllowPerformance
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAllowPerformance);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAllowPerformance) = value;
		}
	}

	public unsafe bool bAllowManualPerformance
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAllowManualPerformance);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAllowManualPerformance) = value;
		}
	}

	public unsafe int AllowManualPerformanceIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_AllowManualPerformanceIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_AllowManualPerformanceIndex) = value;
		}
	}

	public unsafe bool bAllowManualPerformanceLoop
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAllowManualPerformanceLoop);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAllowManualPerformanceLoop) = value;
		}
	}

	public unsafe bool bAcceptNewSkill
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAcceptNewSkill);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAcceptNewSkill) = value;
		}
	}

	public unsafe bool bStageMotionSki
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStageMotionSki);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStageMotionSki) = value;
		}
	}

	public unsafe bool bHugeItemPull
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bHugeItemPull);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bHugeItemPull) = value;
		}
	}

	public unsafe bool bHugeItemPullAngle
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bHugeItemPullAngle);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bHugeItemPullAngle) = value;
		}
	}

	public TMap<string, float> SizeToCharHeightMap
	{
		get
		{
			FastCheckIsValid();
			return _SizeToCharHeightMap ?? (_SizeToCharHeightMap = new TMap<string, float>(NativePtr + __PropertyOffset_SizeToCharHeightMap, this));
		}
		set
		{
			SizeToCharHeightMap.CopyAssign(value);
		}
	}

	public unsafe FVector2D LandSpeedThresholds
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_LandSpeedThresholds);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_LandSpeedThresholds) = value;
		}
	}

	public unsafe float SpeedMixLerp
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpeedMixLerp);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpeedMixLerp) = value;
		}
	}

	public unsafe float GroundLeanLerp
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GroundLeanLerp);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GroundLeanLerp) = value;
		}
	}

	public unsafe float AnimWalkSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AnimWalkSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AnimWalkSpeed) = value;
		}
	}

	public unsafe float AnimRunSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AnimRunSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AnimRunSpeed) = value;
		}
	}

	public unsafe float AnimSprintSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AnimSprintSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AnimSprintSpeed) = value;
		}
	}

	public unsafe float AirLeanLerp
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AirLeanLerp);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AirLeanLerp) = value;
		}
	}

	public unsafe float JumpMixLerp
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_JumpMixLerp);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_JumpMixLerp) = value;
		}
	}

	public unsafe float SlideRotateLerp
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SlideRotateLerp);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SlideRotateLerp) = value;
		}
	}

	public unsafe float SlideRotateLerp2
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SlideRotateLerp2);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SlideRotateLerp2) = value;
		}
	}

	public unsafe float DivingSwimMixScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DivingSwimMixScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DivingSwimMixScale) = value;
		}
	}

	public unsafe float DivingYawRateToOffsetScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DivingYawRateToOffsetScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DivingYawRateToOffsetScale) = value;
		}
	}

	public unsafe UCurveFloat? StandWalkStepCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(NativePtr + __PropertyOffset_StandWalkStepCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_StandWalkStepCurve), value);
		}
	}

	public unsafe UCurveFloat? StandRunStepCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(NativePtr + __PropertyOffset_StandRunStepCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_StandRunStepCurve), value);
		}
	}

	public unsafe UCurveFloat? ForecastLandCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(NativePtr + __PropertyOffset_ForecastLandCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ForecastLandCurve), value);
		}
	}

	public unsafe UCurveFloat? RelativeSpeedBlendCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(NativePtr + __PropertyOffset_RelativeSpeedBlendCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RelativeSpeedBlendCurve), value);
		}
	}

	public unsafe UCurveFloat? AirLeanCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(NativePtr + __PropertyOffset_AirLeanCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AirLeanCurve), value);
		}
	}

	public unsafe UCurveFloat? AngelToStepLengthCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(NativePtr + __PropertyOffset_AngelToStepLengthCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AngelToStepLengthCurve), value);
		}
	}

	public unsafe UCurveFloat? AngleToStepFrequencyCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(NativePtr + __PropertyOffset_AngleToStepFrequencyCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AngleToStepFrequencyCurve), value);
		}
	}

	public unsafe UDataAsset? FkMaterialControllerData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UDataAsset>((void**)(NativePtr + __PropertyOffset_FkMaterialControllerData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_FkMaterialControllerData), value);
		}
	}

	public unsafe float XAUDBlend
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_XAUDBlend);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_XAUDBlend) = value;
		}
	}

	public unsafe float XARLBlend
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_XARLBlend);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_XARLBlend) = value;
		}
	}

	public unsafe bool bMovingPlatformMoving
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bMovingPlatformMoving);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bMovingPlatformMoving) = value;
		}
	}

	public unsafe float MovingPlatIKAlpha
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MovingPlatIKAlpha);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MovingPlatIKAlpha) = value;
		}
	}

	public unsafe float UphillLeanForward
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_UphillLeanForward);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_UphillLeanForward) = value;
		}
	}

	public unsafe float UphillIKDiminish
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_UphillIKDiminish);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_UphillIKDiminish) = value;
		}
	}

	public unsafe bool bIsVehicleImpact
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsVehicleImpact);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsVehicleImpact) = value;
		}
	}

	public unsafe float VehicleCollisionAlpha
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_VehicleCollisionAlpha);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_VehicleCollisionAlpha) = value;
		}
	}

	public unsafe float VehicleCollisionAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_VehicleCollisionAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_VehicleCollisionAngle) = value;
		}
	}

	public unsafe float VehicleCollisionStrength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_VehicleCollisionStrength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_VehicleCollisionStrength) = value;
		}
	}

	public unsafe FVector4 VehicleCollisionMix
	{
		get
		{
			return *(FVector4*)(NativePtr + __PropertyOffset_VehicleCollisionMix);
		}
		set
		{
			*(FVector4*)(NativePtr + __PropertyOffset_VehicleCollisionMix) = value;
		}
	}

	public unsafe FRotator VehicleSeatRot
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_VehicleSeatRot);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_VehicleSeatRot) = value;
		}
	}

	public unsafe bool bIsGondolaClimbWaterfall
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsGondolaClimbWaterfall);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsGondolaClimbWaterfall) = value;
		}
	}

	public unsafe bool bIsSuddenStop
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsSuddenStop);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsSuddenStop) = value;
		}
	}

	public unsafe bool bIsSuddenMove
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsSuddenMove);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsSuddenMove) = value;
		}
	}

	public unsafe float SuddenMoveCd
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SuddenMoveCd);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SuddenMoveCd) = value;
		}
	}

	public unsafe FVector4 VehicleSuddenMoveMix
	{
		get
		{
			return *(FVector4*)(NativePtr + __PropertyOffset_VehicleSuddenMoveMix);
		}
		set
		{
			*(FVector4*)(NativePtr + __PropertyOffset_VehicleSuddenMoveMix) = value;
		}
	}

	public unsafe float LastForwardSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LastForwardSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LastForwardSpeed) = value;
		}
	}

	public unsafe float CurForwardSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CurForwardSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CurForwardSpeed) = value;
		}
	}

	public unsafe float StartWalkBlendTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StartWalkBlendTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StartWalkBlendTime) = value;
		}
	}

	public unsafe float StartRunBlendTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StartRunBlendTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StartRunBlendTime) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAnimInstanceRole()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAnimInstanceRole(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroAnimInstanceRole()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAnim.KuroAnimInstanceRole");
	}

	protected UKuroAnimInstanceRole(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
