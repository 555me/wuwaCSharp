#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.CharacterMovementComponent")]
[UnrealStructLayout(3696, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 3696)]
public class UCharacterMovementComponent : UPawnMovementComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.CharacterMovementComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CharacterOwner;

	internal static int __PropertyOffset_GravityScale;

	internal static int __PropertyOffset_MaxStepHeight;

	internal static int __PropertyOffset_JumpZVelocity;

	internal static int __PropertyOffset_JumpOffJumpZFactor;

	internal static int __PropertyOffset_WalkableFloorAngle;

	internal static int __PropertyOffset_WalkableFloorZ;

	internal static int __PropertyOffset_MovementMode;

	internal static int __PropertyOffset_CustomMovementMode;

	internal static int __PropertyOffset_KuroCustomMovementExtensionClasses;

	private TMap<byte, TSubclassOf<UKuroCustomMovementExtension>>? _KuroCustomMovementExtensionClasses;

	internal static int __PropertyOffset_KuroCustomMovementExtensionInstances;

	private TMap<byte, UKuroCustomMovementExtension>? _KuroCustomMovementExtensionInstances;

	internal static int __PropertyOffset_GroundFriction;

	internal static int __PropertyOffset_MaxWalkSpeed;

	internal static int __PropertyOffset_MaxWalkSpeedCrouched;

	internal static int __PropertyOffset_MaxSwimSpeed;

	internal static int __PropertyOffset_MaxFlySpeed;

	internal static int __PropertyOffset_MaxCustomMovementSpeed;

	internal static int __PropertyOffset_MaxAcceleration;

	internal static int __PropertyOffset_MinAnalogWalkSpeed;

	internal static int __PropertyOffset_BrakingFrictionFactor;

	internal static int __PropertyOffset_BrakingFriction;

	internal static int __PropertyOffset_BrakingSubStepTime;

	internal static int __PropertyOffset_BrakingDecelerationWalking;

	internal static int __PropertyOffset_BrakingDecelerationFalling;

	internal static int __PropertyOffset_BrakingDecelerationSwimming;

	internal static int __PropertyOffset_BrakingDecelerationFlying;

	internal static int __PropertyOffset_AirControl;

	internal static int __PropertyOffset_AirControlBoostMultiplier;

	internal static int __PropertyOffset_AirControlBoostVelocityThreshold;

	internal static int __PropertyOffset_FallingLateralFriction;

	internal static int __PropertyOffset_CrouchedHalfHeight;

	internal static int __PropertyOffset_Buoyancy;

	internal static int __PropertyOffset_PerchRadiusThreshold;

	internal static int __PropertyOffset_PerchAdditionalHeight;

	internal static int __PropertyOffset_RotationRate;

	internal static int __PropertyOffset_bUseSeparateBrakingFriction;

	internal static byte __PropertyMask_bUseSeparateBrakingFriction;

	internal static int __PropertyOffset_bApplyGravityWhileJumping;

	internal static byte __PropertyMask_bApplyGravityWhileJumping;

	internal static int __PropertyOffset_bUseControllerDesiredRotation;

	internal static byte __PropertyMask_bUseControllerDesiredRotation;

	internal static int __PropertyOffset_bOrientRotationToMovement;

	internal static byte __PropertyMask_bOrientRotationToMovement;

	internal static int __PropertyOffset_bRotationFollowBaseMovement;

	internal static byte __PropertyMask_bRotationFollowBaseMovement;

	internal static int __PropertyOffset_bSweepWhileNavWalking;

	internal static byte __PropertyMask_bSweepWhileNavWalking;

	internal static int __PropertyOffset_bKuroAutoActiveNav;

	internal static int __PropertyOffset_bKuroStillBlockInNav;

	internal static int __PropertyOffset_OverrideTerminalVelocity;

	internal static int __PropertyOffset_HitPriority;

	internal static int __PropertyOffset_GoThroughLower;

	internal static int __PropertyOffset_GoThroughPriority;

	internal static int __PropertyOffset_bKuroStopUpdateBasedMovement;

	internal static int __PropertyOffset_bForbiddenTickPose;

	internal static int __PropertyOffset_bKuroWalkOnAir;

	internal static int __PropertyOffset_ConveyDelta;

	internal static int __PropertyOffset_bMovementInProgress;

	internal static byte __PropertyMask_bMovementInProgress;

	internal static int __PropertyOffset_bEnableScopedMovementUpdates;

	internal static byte __PropertyMask_bEnableScopedMovementUpdates;

	internal static int __PropertyOffset_bEnableServerDualMoveScopedMovementUpdates;

	internal static byte __PropertyMask_bEnableServerDualMoveScopedMovementUpdates;

	internal static int __PropertyOffset_bForceMaxAccel;

	internal static byte __PropertyMask_bForceMaxAccel;

	internal static int __PropertyOffset_bRunPhysicsWithNoController;

	internal static byte __PropertyMask_bRunPhysicsWithNoController;

	internal static int __PropertyOffset_bForceNextFloorCheck;

	internal static byte __PropertyMask_bForceNextFloorCheck;

	internal static int __PropertyOffset_bShrinkProxyCapsule;

	internal static byte __PropertyMask_bShrinkProxyCapsule;

	internal static int __PropertyOffset_bCanWalkOffLedges;

	internal static byte __PropertyMask_bCanWalkOffLedges;

	internal static int __PropertyOffset_bCanWalkOffLedgesWhenCrouching;

	internal static byte __PropertyMask_bCanWalkOffLedgesWhenCrouching;

	internal static int __PropertyOffset_bKuroCanWalkOffLedgesNav;

	internal static byte __PropertyMask_bKuroCanWalkOffLedgesNav;

	internal static int __PropertyOffset_bKuroUsePerchEdgeDirection;

	internal static byte __PropertyMask_bKuroUsePerchEdgeDirection;

	internal static int __PropertyOffset_bKuroPlanarPhysWalking;

	internal static byte __PropertyMask_bKuroPlanarPhysWalking;

	internal static int __PropertyOffset_bKuroPlanarNeedFindFloor;

	internal static byte __PropertyMask_bKuroPlanarNeedFindFloor;

	internal static int __PropertyOffset_bNetworkSkipProxyPredictionOnNetUpdate;

	internal static byte __PropertyMask_bNetworkSkipProxyPredictionOnNetUpdate;

	internal static int __PropertyOffset_bNetworkAlwaysReplicateTransformUpdateTimestamp;

	internal static byte __PropertyMask_bNetworkAlwaysReplicateTransformUpdateTimestamp;

	internal static int __PropertyOffset_bDeferUpdateMoveComponent;

	internal static byte __PropertyMask_bDeferUpdateMoveComponent;

	internal static int __PropertyOffset_bEnablePhysicsInteraction;

	internal static byte __PropertyMask_bEnablePhysicsInteraction;

	internal static int __PropertyOffset_bTouchForceScaledToMass;

	internal static byte __PropertyMask_bTouchForceScaledToMass;

	internal static int __PropertyOffset_bPushForceScaledToMass;

	internal static byte __PropertyMask_bPushForceScaledToMass;

	internal static int __PropertyOffset_bPushForceUsingZOffset;

	internal static byte __PropertyMask_bPushForceUsingZOffset;

	internal static int __PropertyOffset_bScalePushForceToVelocity;

	internal static byte __PropertyMask_bScalePushForceToVelocity;

	internal static int __PropertyOffset_DeferredUpdatedMoveComponent;

	internal static int __PropertyOffset_StepUpSpeedPrecent;

	internal static int __PropertyOffset_StepDownSpeedPrecent;

	internal static int __PropertyOffset_StepUpDeltaPrecent;

	internal static int __PropertyOffset_StepUpStandardSpeed;

	internal static int __PropertyOffset_MaxOutOfWaterStepHeight;

	internal static int __PropertyOffset_OutofWaterZ;

	internal static int __PropertyOffset_Mass;

	internal static int __PropertyOffset_StandingDownwardForceScale;

	internal static int __PropertyOffset_InitialPushForceFactor;

	internal static int __PropertyOffset_PushForceFactor;

	internal static int __PropertyOffset_PushForcePointZOffsetFactor;

	internal static int __PropertyOffset_TouchForceFactor;

	internal static int __PropertyOffset_MinTouchForce;

	internal static int __PropertyOffset_MaxTouchForce;

	internal static int __PropertyOffset_RepulsionForce;

	internal static int __PropertyOffset_Acceleration;

	internal static int __PropertyOffset_LastUpdateRotation;

	internal static int __PropertyOffset_LastUpdateLocation;

	internal static int __PropertyOffset_LastUpdateVelocity;

	internal static int __PropertyOffset_ServerLastTransformUpdateTimeStamp;

	internal static int __PropertyOffset_ServerLastClientGoodMoveAckTime;

	internal static int __PropertyOffset_ServerLastClientAdjustmentTime;

	internal static int __PropertyOffset_PendingImpulseToApply;

	internal static int __PropertyOffset_PendingForceToApply;

	internal static int __PropertyOffset_AnalogInputModifier;

	internal static int __PropertyOffset_BaseDeltaPosition;

	internal static int __PropertyOffset_BaseDeltaQuat;

	internal static int __PropertyOffset_ReplayDriverTime;

	internal static int __PropertyOffset_bKuroVelocityDebug;

	internal static int __PropertyOffset_MonitorMaxVelocityZ;

	internal static int __PropertyOffset_MaxSimulationTimeStep;

	internal static int __PropertyOffset_MaxSimulationIterations;

	internal static int __PropertyOffset_MaxJumpApexAttemptsPerSimulation;

	internal static int __PropertyOffset_MaxDepenetrationWithGeometry;

	internal static int __PropertyOffset_MaxDepenetrationWithGeometryAsProxy;

	internal static int __PropertyOffset_MaxDepenetrationWithPawn;

	internal static int __PropertyOffset_MaxDepenetrationWithPawnAsProxy;

	internal static int __PropertyOffset_MaxDepenetrationPerSeconds;

	internal static int __PropertyOffset_NetworkSimulatedSmoothLocationTime;

	internal static int __PropertyOffset_NetworkSimulatedSmoothRotationTime;

	internal static int __PropertyOffset_ListenServerNetworkSimulatedSmoothLocationTime;

	internal static int __PropertyOffset_ListenServerNetworkSimulatedSmoothRotationTime;

	internal static int __PropertyOffset_NetProxyShrinkRadius;

	internal static int __PropertyOffset_NetProxyShrinkHalfHeight;

	internal static int __PropertyOffset_NetworkMaxSmoothUpdateDistance;

	internal static int __PropertyOffset_NetworkNoSmoothUpdateDistance;

	internal static int __PropertyOffset_NetworkMinTimeBetweenClientAckGoodMoves;

	internal static int __PropertyOffset_NetworkMinTimeBetweenClientAdjustments;

	internal static int __PropertyOffset_NetworkMinTimeBetweenClientAdjustmentsLargeCorrection;

	internal static int __PropertyOffset_NetworkLargeClientCorrectionDistance;

	internal static int __PropertyOffset_NetworkPredictingLinearSmoothMaxRange;

	internal static int __PropertyOffset_NetworkPredictingSmoothFactorWithDistance;

	internal static int __PropertyOffset_NetworkPredictingSmoothFactorWithSpeed;

	internal static int __PropertyOffset_NetworkPredictingMinSmoothMeshSpeed;

	internal static int __PropertyOffset_NetworkPredictingMaxSmoothMeshSpeed;

	internal static int __PropertyOffset_NetworkPredictingZSmoothTimeOnGround;

	internal static int __PropertyOffset_LedgeCheckThreshold;

	internal static int __PropertyOffset_JumpOutOfWaterPitch;

	internal static int __PropertyOffset_CurrentFloor;

	private FFindFloorResult? _CurrentFloor;

	internal static int __PropertyOffset_DefaultLandMovementMode;

	internal static int __PropertyOffset_DefaultWaterMovementMode;

	internal static int __PropertyOffset_PredictionDataMaxMoveDeltaTime;

	internal static int __PropertyOffset_GroundMovementMode;

	internal static int __PropertyOffset_bMaintainHorizontalGroundVelocity;

	internal static byte __PropertyMask_bMaintainHorizontalGroundVelocity;

	internal static int __PropertyOffset_bImpartBaseVelocityX;

	internal static byte __PropertyMask_bImpartBaseVelocityX;

	internal static int __PropertyOffset_bImpartBaseVelocityY;

	internal static byte __PropertyMask_bImpartBaseVelocityY;

	internal static int __PropertyOffset_bImpartBaseVelocityZ;

	internal static byte __PropertyMask_bImpartBaseVelocityZ;

	internal static int __PropertyOffset_bImpartBaseAngularVelocity;

	internal static byte __PropertyMask_bImpartBaseAngularVelocity;

	internal static int __PropertyOffset_bJustTeleported;

	internal static byte __PropertyMask_bJustTeleported;

	internal static int __PropertyOffset_bNetworkUpdateReceived;

	internal static byte __PropertyMask_bNetworkUpdateReceived;

	internal static int __PropertyOffset_bNetworkMovementModeChanged;

	internal static byte __PropertyMask_bNetworkMovementModeChanged;

	internal static int __PropertyOffset_bIgnoreClientMovementErrorChecksAndCorrection;

	internal static byte __PropertyMask_bIgnoreClientMovementErrorChecksAndCorrection;

	internal static int __PropertyOffset_bServerAcceptClientAuthoritativePosition;

	internal static byte __PropertyMask_bServerAcceptClientAuthoritativePosition;

	internal static int __PropertyOffset_bNotifyApex;

	internal static byte __PropertyMask_bNotifyApex;

	internal static int __PropertyOffset_bCheatFlying;

	internal static byte __PropertyMask_bCheatFlying;

	internal static int __PropertyOffset_bWantsToCrouch;

	internal static byte __PropertyMask_bWantsToCrouch;

	internal static int __PropertyOffset_bCrouchMaintainsBaseLocation;

	internal static byte __PropertyMask_bCrouchMaintainsBaseLocation;

	internal static int __PropertyOffset_bIgnoreBaseRotation;

	internal static byte __PropertyMask_bIgnoreBaseRotation;

	internal static int __PropertyOffset_bFastAttachedMove;

	internal static byte __PropertyMask_bFastAttachedMove;

	internal static int __PropertyOffset_bAlwaysCheckFloor;

	internal static byte __PropertyMask_bAlwaysCheckFloor;

	internal static int __PropertyOffset_bUseFlatBaseForFloorChecks;

	internal static byte __PropertyMask_bUseFlatBaseForFloorChecks;

	internal static int __PropertyOffset_bPerformingJumpOff;

	internal static byte __PropertyMask_bPerformingJumpOff;

	internal static int __PropertyOffset_bWantsToLeaveNavWalking;

	internal static byte __PropertyMask_bWantsToLeaveNavWalking;

	internal static int __PropertyOffset_bUseRVOAvoidance;

	internal static byte __PropertyMask_bUseRVOAvoidance;

	internal static int __PropertyOffset_bRequestedMoveUseAcceleration;

	internal static byte __PropertyMask_bRequestedMoveUseAcceleration;

	internal static int __PropertyOffset_bWasSimulatingRootMotion;

	internal static byte __PropertyMask_bWasSimulatingRootMotion;

	internal static int __PropertyOffset_bAllowPhysicsRotationDuringAnimRootMotion;

	internal static byte __PropertyMask_bAllowPhysicsRotationDuringAnimRootMotion;

	internal static int __PropertyOffset_bHasRequestedVelocity;

	internal static byte __PropertyMask_bHasRequestedVelocity;

	internal static int __PropertyOffset_bRequestedMoveWithMaxSpeed;

	internal static byte __PropertyMask_bRequestedMoveWithMaxSpeed;

	internal static int __PropertyOffset_bWasAvoidanceUpdated;

	internal static byte __PropertyMask_bWasAvoidanceUpdated;

	internal static int __PropertyOffset_bProjectNavMeshWalking;

	internal static byte __PropertyMask_bProjectNavMeshWalking;

	internal static int __PropertyOffset_bProjectNavMeshOnBothWorldChannels;

	internal static byte __PropertyMask_bProjectNavMeshOnBothWorldChannels;

	internal static int __PropertyOffset_AvoidanceConsiderationRadius;

	internal static int __PropertyOffset_RequestedVelocity;

	internal static int __PropertyOffset_AvoidanceUID;

	internal static int __PropertyOffset_AvoidanceGroup;

	private FNavAvoidanceMask? _AvoidanceGroup;

	internal static int __PropertyOffset_GroupsToAvoid;

	private FNavAvoidanceMask? _GroupsToAvoid;

	internal static int __PropertyOffset_GroupsToIgnore;

	private FNavAvoidanceMask? _GroupsToIgnore;

	internal static int __PropertyOffset_AvoidanceWeight;

	internal static int __PropertyOffset_AvoidancePredictAlpha;

	internal static int __PropertyOffset_PendingLaunchVelocity;

	internal static int __PropertyOffset_NavMeshProjectionInterval;

	internal static int __PropertyOffset_NavMeshProjectionTimer;

	internal static int __PropertyOffset_NavMeshProjectionInterpSpeed;

	internal static int __PropertyOffset_NavMeshProjectionHeightScaleUp;

	internal static int __PropertyOffset_NavMeshProjectionHeightScaleDown;

	internal static int __PropertyOffset_NavWalkingFloorDistTolerance;

	internal static int __PropertyOffset_MinTimeBetweenTimeStampResets;

	internal static int __PropertyOffset_RootMotionParams;

	private FRootMotionMovementParams? _RootMotionParams;

	internal static int __PropertyOffset_AnimRootMotionVelocity;

	internal static int __PropertyOffset_AnimRootMotionRotateAxis;

	internal static int __PropertyOffset_AnimRootMotionRotateSpeed;

	internal static int __PropertyOffset_bKuroAsyncRootMotion;

	internal static byte __PropertyMask_bKuroAsyncRootMotion;

	internal static int __PropertyOffset_KuroPredictMotionMask;

	internal static int __PropertyOffset_KuroMovementSetting;

	private FKuroMovementSetting? _KuroMovementSetting;

	public unsafe ACharacter? CharacterOwner
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ACharacter>((void**)(NativePtr + __PropertyOffset_CharacterOwner));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CharacterOwner), value);
		}
	}

	public unsafe float GravityScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GravityScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GravityScale) = value;
		}
	}

	public unsafe float MaxStepHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxStepHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxStepHeight) = value;
		}
	}

	public unsafe float JumpZVelocity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_JumpZVelocity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_JumpZVelocity) = value;
		}
	}

	public unsafe float JumpOffJumpZFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_JumpOffJumpZFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_JumpOffJumpZFactor) = value;
		}
	}

	public unsafe float WalkableFloorAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WalkableFloorAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WalkableFloorAngle) = value;
		}
	}

	public unsafe float WalkableFloorZ
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WalkableFloorZ);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WalkableFloorZ) = value;
		}
	}

	public unsafe TEnumAsByte<EMovementMode> MovementMode
	{
		get
		{
			return *(TEnumAsByte<EMovementMode>*)(NativePtr + __PropertyOffset_MovementMode);
		}
		set
		{
			*(TEnumAsByte<EMovementMode>*)(NativePtr + __PropertyOffset_MovementMode) = value;
		}
	}

	public unsafe byte CustomMovementMode
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_CustomMovementMode);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_CustomMovementMode) = value;
		}
	}

	public TMap<byte, TSubclassOf<UKuroCustomMovementExtension>> KuroCustomMovementExtensionClasses
	{
		get
		{
			FastCheckIsValid();
			return _KuroCustomMovementExtensionClasses ?? (_KuroCustomMovementExtensionClasses = new TMap<byte, TSubclassOf<UKuroCustomMovementExtension>>(NativePtr + __PropertyOffset_KuroCustomMovementExtensionClasses, this));
		}
		set
		{
			KuroCustomMovementExtensionClasses.CopyAssign(value);
		}
	}

	public TMap<byte, UKuroCustomMovementExtension> KuroCustomMovementExtensionInstances
	{
		get
		{
			FastCheckIsValid();
			return _KuroCustomMovementExtensionInstances ?? (_KuroCustomMovementExtensionInstances = new TMap<byte, UKuroCustomMovementExtension>(NativePtr + __PropertyOffset_KuroCustomMovementExtensionInstances, this));
		}
		set
		{
			KuroCustomMovementExtensionInstances.CopyAssign(value);
		}
	}

	public unsafe float GroundFriction
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GroundFriction);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GroundFriction) = value;
		}
	}

	public unsafe float MaxWalkSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxWalkSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxWalkSpeed) = value;
		}
	}

	public unsafe float MaxWalkSpeedCrouched
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxWalkSpeedCrouched);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxWalkSpeedCrouched) = value;
		}
	}

	public unsafe float MaxSwimSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxSwimSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxSwimSpeed) = value;
		}
	}

	public unsafe float MaxFlySpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxFlySpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxFlySpeed) = value;
		}
	}

	public unsafe float MaxCustomMovementSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxCustomMovementSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxCustomMovementSpeed) = value;
		}
	}

	public unsafe float MaxAcceleration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxAcceleration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxAcceleration) = value;
		}
	}

	public unsafe float MinAnalogWalkSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinAnalogWalkSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinAnalogWalkSpeed) = value;
		}
	}

	public unsafe float BrakingFrictionFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BrakingFrictionFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BrakingFrictionFactor) = value;
		}
	}

	public unsafe float BrakingFriction
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BrakingFriction);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BrakingFriction) = value;
		}
	}

	public unsafe float BrakingSubStepTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BrakingSubStepTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BrakingSubStepTime) = value;
		}
	}

	public unsafe float BrakingDecelerationWalking
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BrakingDecelerationWalking);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BrakingDecelerationWalking) = value;
		}
	}

	public unsafe float BrakingDecelerationFalling
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BrakingDecelerationFalling);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BrakingDecelerationFalling) = value;
		}
	}

	public unsafe float BrakingDecelerationSwimming
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BrakingDecelerationSwimming);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BrakingDecelerationSwimming) = value;
		}
	}

	public unsafe float BrakingDecelerationFlying
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BrakingDecelerationFlying);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BrakingDecelerationFlying) = value;
		}
	}

	public unsafe float AirControl
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AirControl);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AirControl) = value;
		}
	}

	public unsafe float AirControlBoostMultiplier
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AirControlBoostMultiplier);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AirControlBoostMultiplier) = value;
		}
	}

	public unsafe float AirControlBoostVelocityThreshold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AirControlBoostVelocityThreshold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AirControlBoostVelocityThreshold) = value;
		}
	}

	public unsafe float FallingLateralFriction
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FallingLateralFriction);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FallingLateralFriction) = value;
		}
	}

	public unsafe float CrouchedHalfHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CrouchedHalfHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CrouchedHalfHeight) = value;
		}
	}

	public unsafe float Buoyancy
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Buoyancy);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Buoyancy) = value;
		}
	}

	public unsafe float PerchRadiusThreshold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PerchRadiusThreshold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PerchRadiusThreshold) = value;
		}
	}

	public unsafe float PerchAdditionalHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PerchAdditionalHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PerchAdditionalHeight) = value;
		}
	}

	public unsafe FRotator RotationRate
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_RotationRate);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_RotationRate) = value;
		}
	}

	public unsafe bool bUseSeparateBrakingFriction
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseSeparateBrakingFriction) & __PropertyMask_bUseSeparateBrakingFriction) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseSeparateBrakingFriction) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseSeparateBrakingFriction) & ~__PropertyMask_bUseSeparateBrakingFriction) | (value ? __PropertyMask_bUseSeparateBrakingFriction : 0));
		}
	}

	public unsafe bool bApplyGravityWhileJumping
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bApplyGravityWhileJumping) & __PropertyMask_bApplyGravityWhileJumping) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bApplyGravityWhileJumping) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bApplyGravityWhileJumping) & ~__PropertyMask_bApplyGravityWhileJumping) | (value ? __PropertyMask_bApplyGravityWhileJumping : 0));
		}
	}

	public unsafe bool bUseControllerDesiredRotation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseControllerDesiredRotation) & __PropertyMask_bUseControllerDesiredRotation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseControllerDesiredRotation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseControllerDesiredRotation) & ~__PropertyMask_bUseControllerDesiredRotation) | (value ? __PropertyMask_bUseControllerDesiredRotation : 0));
		}
	}

	public unsafe bool bOrientRotationToMovement
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOrientRotationToMovement) & __PropertyMask_bOrientRotationToMovement) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOrientRotationToMovement) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOrientRotationToMovement) & ~__PropertyMask_bOrientRotationToMovement) | (value ? __PropertyMask_bOrientRotationToMovement : 0));
		}
	}

	public unsafe bool bRotationFollowBaseMovement
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRotationFollowBaseMovement) & __PropertyMask_bRotationFollowBaseMovement) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRotationFollowBaseMovement) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRotationFollowBaseMovement) & ~__PropertyMask_bRotationFollowBaseMovement) | (value ? __PropertyMask_bRotationFollowBaseMovement : 0));
		}
	}

	public unsafe bool bSweepWhileNavWalking
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSweepWhileNavWalking) & __PropertyMask_bSweepWhileNavWalking) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSweepWhileNavWalking) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSweepWhileNavWalking) & ~__PropertyMask_bSweepWhileNavWalking) | (value ? __PropertyMask_bSweepWhileNavWalking : 0));
		}
	}

	public unsafe bool bKuroAutoActiveNav
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bKuroAutoActiveNav);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bKuroAutoActiveNav) = value;
		}
	}

	public unsafe bool bKuroStillBlockInNav
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bKuroStillBlockInNav);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bKuroStillBlockInNav) = value;
		}
	}

	public unsafe float OverrideTerminalVelocity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OverrideTerminalVelocity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OverrideTerminalVelocity) = value;
		}
	}

	public unsafe int HitPriority
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_HitPriority);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_HitPriority) = value;
		}
	}

	public unsafe bool GoThroughLower
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_GoThroughLower);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_GoThroughLower) = value;
		}
	}

	public unsafe int GoThroughPriority
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_GoThroughPriority);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_GoThroughPriority) = value;
		}
	}

	public unsafe bool bKuroStopUpdateBasedMovement
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bKuroStopUpdateBasedMovement);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bKuroStopUpdateBasedMovement) = value;
		}
	}

	public unsafe bool bForbiddenTickPose
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bForbiddenTickPose);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bForbiddenTickPose) = value;
		}
	}

	public unsafe bool bKuroWalkOnAir
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bKuroWalkOnAir);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bKuroWalkOnAir) = value;
		}
	}

	public unsafe FVector ConveyDelta
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_ConveyDelta);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_ConveyDelta) = value;
		}
	}

	public unsafe bool bMovementInProgress
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bMovementInProgress) & __PropertyMask_bMovementInProgress) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bMovementInProgress) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bMovementInProgress) & ~__PropertyMask_bMovementInProgress) | (value ? __PropertyMask_bMovementInProgress : 0));
		}
	}

	public unsafe bool bEnableScopedMovementUpdates
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableScopedMovementUpdates) & __PropertyMask_bEnableScopedMovementUpdates) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableScopedMovementUpdates) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableScopedMovementUpdates) & ~__PropertyMask_bEnableScopedMovementUpdates) | (value ? __PropertyMask_bEnableScopedMovementUpdates : 0));
		}
	}

	public unsafe bool bEnableServerDualMoveScopedMovementUpdates
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableServerDualMoveScopedMovementUpdates) & __PropertyMask_bEnableServerDualMoveScopedMovementUpdates) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableServerDualMoveScopedMovementUpdates) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableServerDualMoveScopedMovementUpdates) & ~__PropertyMask_bEnableServerDualMoveScopedMovementUpdates) | (value ? __PropertyMask_bEnableServerDualMoveScopedMovementUpdates : 0));
		}
	}

	public unsafe bool bForceMaxAccel
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForceMaxAccel) & __PropertyMask_bForceMaxAccel) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForceMaxAccel) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForceMaxAccel) & ~__PropertyMask_bForceMaxAccel) | (value ? __PropertyMask_bForceMaxAccel : 0));
		}
	}

	public unsafe bool bRunPhysicsWithNoController
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRunPhysicsWithNoController) & __PropertyMask_bRunPhysicsWithNoController) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRunPhysicsWithNoController) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRunPhysicsWithNoController) & ~__PropertyMask_bRunPhysicsWithNoController) | (value ? __PropertyMask_bRunPhysicsWithNoController : 0));
		}
	}

	public unsafe bool bForceNextFloorCheck
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForceNextFloorCheck) & __PropertyMask_bForceNextFloorCheck) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForceNextFloorCheck) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForceNextFloorCheck) & ~__PropertyMask_bForceNextFloorCheck) | (value ? __PropertyMask_bForceNextFloorCheck : 0));
		}
	}

	public unsafe bool bShrinkProxyCapsule
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bShrinkProxyCapsule) & __PropertyMask_bShrinkProxyCapsule) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bShrinkProxyCapsule) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bShrinkProxyCapsule) & ~__PropertyMask_bShrinkProxyCapsule) | (value ? __PropertyMask_bShrinkProxyCapsule : 0));
		}
	}

	public unsafe bool bCanWalkOffLedges
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCanWalkOffLedges) & __PropertyMask_bCanWalkOffLedges) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCanWalkOffLedges) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCanWalkOffLedges) & ~__PropertyMask_bCanWalkOffLedges) | (value ? __PropertyMask_bCanWalkOffLedges : 0));
		}
	}

	public unsafe bool bCanWalkOffLedgesWhenCrouching
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCanWalkOffLedgesWhenCrouching) & __PropertyMask_bCanWalkOffLedgesWhenCrouching) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCanWalkOffLedgesWhenCrouching) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCanWalkOffLedgesWhenCrouching) & ~__PropertyMask_bCanWalkOffLedgesWhenCrouching) | (value ? __PropertyMask_bCanWalkOffLedgesWhenCrouching : 0));
		}
	}

	public unsafe bool bKuroCanWalkOffLedgesNav
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroCanWalkOffLedgesNav) & __PropertyMask_bKuroCanWalkOffLedgesNav) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroCanWalkOffLedgesNav) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroCanWalkOffLedgesNav) & ~__PropertyMask_bKuroCanWalkOffLedgesNav) | (value ? __PropertyMask_bKuroCanWalkOffLedgesNav : 0));
		}
	}

	public unsafe bool bKuroUsePerchEdgeDirection
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroUsePerchEdgeDirection) & __PropertyMask_bKuroUsePerchEdgeDirection) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroUsePerchEdgeDirection) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroUsePerchEdgeDirection) & ~__PropertyMask_bKuroUsePerchEdgeDirection) | (value ? __PropertyMask_bKuroUsePerchEdgeDirection : 0));
		}
	}

	public unsafe bool bKuroPlanarPhysWalking
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroPlanarPhysWalking) & __PropertyMask_bKuroPlanarPhysWalking) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroPlanarPhysWalking) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroPlanarPhysWalking) & ~__PropertyMask_bKuroPlanarPhysWalking) | (value ? __PropertyMask_bKuroPlanarPhysWalking : 0));
		}
	}

	public unsafe bool bKuroPlanarNeedFindFloor
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroPlanarNeedFindFloor) & __PropertyMask_bKuroPlanarNeedFindFloor) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroPlanarNeedFindFloor) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroPlanarNeedFindFloor) & ~__PropertyMask_bKuroPlanarNeedFindFloor) | (value ? __PropertyMask_bKuroPlanarNeedFindFloor : 0));
		}
	}

	public unsafe bool bNetworkSkipProxyPredictionOnNetUpdate
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bNetworkSkipProxyPredictionOnNetUpdate) & __PropertyMask_bNetworkSkipProxyPredictionOnNetUpdate) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bNetworkSkipProxyPredictionOnNetUpdate) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bNetworkSkipProxyPredictionOnNetUpdate) & ~__PropertyMask_bNetworkSkipProxyPredictionOnNetUpdate) | (value ? __PropertyMask_bNetworkSkipProxyPredictionOnNetUpdate : 0));
		}
	}

	public unsafe bool bNetworkAlwaysReplicateTransformUpdateTimestamp
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bNetworkAlwaysReplicateTransformUpdateTimestamp) & __PropertyMask_bNetworkAlwaysReplicateTransformUpdateTimestamp) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bNetworkAlwaysReplicateTransformUpdateTimestamp) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bNetworkAlwaysReplicateTransformUpdateTimestamp) & ~__PropertyMask_bNetworkAlwaysReplicateTransformUpdateTimestamp) | (value ? __PropertyMask_bNetworkAlwaysReplicateTransformUpdateTimestamp : 0));
		}
	}

	public unsafe bool bDeferUpdateMoveComponent
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDeferUpdateMoveComponent) & __PropertyMask_bDeferUpdateMoveComponent) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDeferUpdateMoveComponent) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDeferUpdateMoveComponent) & ~__PropertyMask_bDeferUpdateMoveComponent) | (value ? __PropertyMask_bDeferUpdateMoveComponent : 0));
		}
	}

	public unsafe bool bEnablePhysicsInteraction
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnablePhysicsInteraction) & __PropertyMask_bEnablePhysicsInteraction) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnablePhysicsInteraction) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnablePhysicsInteraction) & ~__PropertyMask_bEnablePhysicsInteraction) | (value ? __PropertyMask_bEnablePhysicsInteraction : 0));
		}
	}

	public unsafe bool bTouchForceScaledToMass
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bTouchForceScaledToMass) & __PropertyMask_bTouchForceScaledToMass) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bTouchForceScaledToMass) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bTouchForceScaledToMass) & ~__PropertyMask_bTouchForceScaledToMass) | (value ? __PropertyMask_bTouchForceScaledToMass : 0));
		}
	}

	public unsafe bool bPushForceScaledToMass
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bPushForceScaledToMass) & __PropertyMask_bPushForceScaledToMass) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bPushForceScaledToMass) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bPushForceScaledToMass) & ~__PropertyMask_bPushForceScaledToMass) | (value ? __PropertyMask_bPushForceScaledToMass : 0));
		}
	}

	public unsafe bool bPushForceUsingZOffset
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bPushForceUsingZOffset) & __PropertyMask_bPushForceUsingZOffset) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bPushForceUsingZOffset) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bPushForceUsingZOffset) & ~__PropertyMask_bPushForceUsingZOffset) | (value ? __PropertyMask_bPushForceUsingZOffset : 0));
		}
	}

	public unsafe bool bScalePushForceToVelocity
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bScalePushForceToVelocity) & __PropertyMask_bScalePushForceToVelocity) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bScalePushForceToVelocity) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bScalePushForceToVelocity) & ~__PropertyMask_bScalePushForceToVelocity) | (value ? __PropertyMask_bScalePushForceToVelocity : 0));
		}
	}

	public unsafe USceneComponent? DeferredUpdatedMoveComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_DeferredUpdatedMoveComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DeferredUpdatedMoveComponent), value);
		}
	}

	public unsafe float StepUpSpeedPrecent
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StepUpSpeedPrecent);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StepUpSpeedPrecent) = value;
		}
	}

	public unsafe float StepDownSpeedPrecent
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StepDownSpeedPrecent);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StepDownSpeedPrecent) = value;
		}
	}

	public unsafe float StepUpDeltaPrecent
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StepUpDeltaPrecent);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StepUpDeltaPrecent) = value;
		}
	}

	public unsafe float StepUpStandardSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StepUpStandardSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StepUpStandardSpeed) = value;
		}
	}

	public unsafe float MaxOutOfWaterStepHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxOutOfWaterStepHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxOutOfWaterStepHeight) = value;
		}
	}

	public unsafe float OutofWaterZ
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OutofWaterZ);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OutofWaterZ) = value;
		}
	}

	public unsafe float Mass
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Mass);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Mass) = value;
		}
	}

	public unsafe float StandingDownwardForceScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StandingDownwardForceScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StandingDownwardForceScale) = value;
		}
	}

	public unsafe float InitialPushForceFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_InitialPushForceFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_InitialPushForceFactor) = value;
		}
	}

	public unsafe float PushForceFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PushForceFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PushForceFactor) = value;
		}
	}

	public unsafe float PushForcePointZOffsetFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PushForcePointZOffsetFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PushForcePointZOffsetFactor) = value;
		}
	}

	public unsafe float TouchForceFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TouchForceFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TouchForceFactor) = value;
		}
	}

	public unsafe float MinTouchForce
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinTouchForce);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinTouchForce) = value;
		}
	}

	public unsafe float MaxTouchForce
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxTouchForce);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxTouchForce) = value;
		}
	}

	public unsafe float RepulsionForce
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RepulsionForce);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RepulsionForce) = value;
		}
	}

	public unsafe FVector Acceleration
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Acceleration);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Acceleration) = value;
		}
	}

	public unsafe FQuat LastUpdateRotation
	{
		get
		{
			return *(FQuat*)(NativePtr + __PropertyOffset_LastUpdateRotation);
		}
		set
		{
			*(FQuat*)(NativePtr + __PropertyOffset_LastUpdateRotation) = value;
		}
	}

	public unsafe FVector LastUpdateLocation
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_LastUpdateLocation);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_LastUpdateLocation) = value;
		}
	}

	public unsafe FVector LastUpdateVelocity
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_LastUpdateVelocity);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_LastUpdateVelocity) = value;
		}
	}

	public unsafe float ServerLastTransformUpdateTimeStamp
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ServerLastTransformUpdateTimeStamp);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ServerLastTransformUpdateTimeStamp) = value;
		}
	}

	public unsafe float ServerLastClientGoodMoveAckTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ServerLastClientGoodMoveAckTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ServerLastClientGoodMoveAckTime) = value;
		}
	}

	public unsafe float ServerLastClientAdjustmentTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ServerLastClientAdjustmentTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ServerLastClientAdjustmentTime) = value;
		}
	}

	public unsafe FVector PendingImpulseToApply
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_PendingImpulseToApply);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_PendingImpulseToApply) = value;
		}
	}

	public unsafe FVector PendingForceToApply
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_PendingForceToApply);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_PendingForceToApply) = value;
		}
	}

	public unsafe float AnalogInputModifier
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AnalogInputModifier);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AnalogInputModifier) = value;
		}
	}

	public unsafe FVector BaseDeltaPosition
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_BaseDeltaPosition);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_BaseDeltaPosition) = value;
		}
	}

	public unsafe FQuat BaseDeltaQuat
	{
		get
		{
			return *(FQuat*)(NativePtr + __PropertyOffset_BaseDeltaQuat);
		}
		set
		{
			*(FQuat*)(NativePtr + __PropertyOffset_BaseDeltaQuat) = value;
		}
	}

	public unsafe float ReplayDriverTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ReplayDriverTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ReplayDriverTime) = value;
		}
	}

	public unsafe bool bKuroVelocityDebug
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bKuroVelocityDebug);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bKuroVelocityDebug) = value;
		}
	}

	public unsafe float MonitorMaxVelocityZ
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MonitorMaxVelocityZ);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MonitorMaxVelocityZ) = value;
		}
	}

	public unsafe float MaxSimulationTimeStep
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxSimulationTimeStep);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxSimulationTimeStep) = value;
		}
	}

	public unsafe int MaxSimulationIterations
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxSimulationIterations);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxSimulationIterations) = value;
		}
	}

	public unsafe int MaxJumpApexAttemptsPerSimulation
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxJumpApexAttemptsPerSimulation);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxJumpApexAttemptsPerSimulation) = value;
		}
	}

	public unsafe float MaxDepenetrationWithGeometry
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxDepenetrationWithGeometry);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxDepenetrationWithGeometry) = value;
		}
	}

	public unsafe float MaxDepenetrationWithGeometryAsProxy
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxDepenetrationWithGeometryAsProxy);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxDepenetrationWithGeometryAsProxy) = value;
		}
	}

	public unsafe float MaxDepenetrationWithPawn
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxDepenetrationWithPawn);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxDepenetrationWithPawn) = value;
		}
	}

	public unsafe float MaxDepenetrationWithPawnAsProxy
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxDepenetrationWithPawnAsProxy);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxDepenetrationWithPawnAsProxy) = value;
		}
	}

	public unsafe float MaxDepenetrationPerSeconds
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxDepenetrationPerSeconds);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxDepenetrationPerSeconds) = value;
		}
	}

	public unsafe float NetworkSimulatedSmoothLocationTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NetworkSimulatedSmoothLocationTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NetworkSimulatedSmoothLocationTime) = value;
		}
	}

	public unsafe float NetworkSimulatedSmoothRotationTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NetworkSimulatedSmoothRotationTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NetworkSimulatedSmoothRotationTime) = value;
		}
	}

	public unsafe float ListenServerNetworkSimulatedSmoothLocationTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ListenServerNetworkSimulatedSmoothLocationTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ListenServerNetworkSimulatedSmoothLocationTime) = value;
		}
	}

	public unsafe float ListenServerNetworkSimulatedSmoothRotationTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ListenServerNetworkSimulatedSmoothRotationTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ListenServerNetworkSimulatedSmoothRotationTime) = value;
		}
	}

	public unsafe float NetProxyShrinkRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NetProxyShrinkRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NetProxyShrinkRadius) = value;
		}
	}

	public unsafe float NetProxyShrinkHalfHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NetProxyShrinkHalfHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NetProxyShrinkHalfHeight) = value;
		}
	}

	public unsafe float NetworkMaxSmoothUpdateDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NetworkMaxSmoothUpdateDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NetworkMaxSmoothUpdateDistance) = value;
		}
	}

	public unsafe float NetworkNoSmoothUpdateDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NetworkNoSmoothUpdateDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NetworkNoSmoothUpdateDistance) = value;
		}
	}

	public unsafe float NetworkMinTimeBetweenClientAckGoodMoves
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NetworkMinTimeBetweenClientAckGoodMoves);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NetworkMinTimeBetweenClientAckGoodMoves) = value;
		}
	}

	public unsafe float NetworkMinTimeBetweenClientAdjustments
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NetworkMinTimeBetweenClientAdjustments);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NetworkMinTimeBetweenClientAdjustments) = value;
		}
	}

	public unsafe float NetworkMinTimeBetweenClientAdjustmentsLargeCorrection
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NetworkMinTimeBetweenClientAdjustmentsLargeCorrection);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NetworkMinTimeBetweenClientAdjustmentsLargeCorrection) = value;
		}
	}

	public unsafe float NetworkLargeClientCorrectionDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NetworkLargeClientCorrectionDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NetworkLargeClientCorrectionDistance) = value;
		}
	}

	public unsafe float NetworkPredictingLinearSmoothMaxRange
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NetworkPredictingLinearSmoothMaxRange);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NetworkPredictingLinearSmoothMaxRange) = value;
		}
	}

	public unsafe float NetworkPredictingSmoothFactorWithDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NetworkPredictingSmoothFactorWithDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NetworkPredictingSmoothFactorWithDistance) = value;
		}
	}

	public unsafe float NetworkPredictingSmoothFactorWithSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NetworkPredictingSmoothFactorWithSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NetworkPredictingSmoothFactorWithSpeed) = value;
		}
	}

	public unsafe float NetworkPredictingMinSmoothMeshSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NetworkPredictingMinSmoothMeshSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NetworkPredictingMinSmoothMeshSpeed) = value;
		}
	}

	public unsafe float NetworkPredictingMaxSmoothMeshSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NetworkPredictingMaxSmoothMeshSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NetworkPredictingMaxSmoothMeshSpeed) = value;
		}
	}

	public unsafe float NetworkPredictingZSmoothTimeOnGround
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NetworkPredictingZSmoothTimeOnGround);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NetworkPredictingZSmoothTimeOnGround) = value;
		}
	}

	public unsafe float LedgeCheckThreshold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LedgeCheckThreshold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LedgeCheckThreshold) = value;
		}
	}

	public unsafe float JumpOutOfWaterPitch
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_JumpOutOfWaterPitch);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_JumpOutOfWaterPitch) = value;
		}
	}

	public FFindFloorResult CurrentFloor
	{
		get
		{
			FastCheckIsValid();
			return _CurrentFloor ?? (_CurrentFloor = new FFindFloorResult(NativePtr + __PropertyOffset_CurrentFloor, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FFindFloorResult.StaticStruct(), NativePtr + __PropertyOffset_CurrentFloor, value.NativePtr);
		}
	}

	public unsafe TEnumAsByte<EMovementMode> DefaultLandMovementMode
	{
		get
		{
			return *(TEnumAsByte<EMovementMode>*)(NativePtr + __PropertyOffset_DefaultLandMovementMode);
		}
		set
		{
			*(TEnumAsByte<EMovementMode>*)(NativePtr + __PropertyOffset_DefaultLandMovementMode) = value;
		}
	}

	public unsafe TEnumAsByte<EMovementMode> DefaultWaterMovementMode
	{
		get
		{
			return *(TEnumAsByte<EMovementMode>*)(NativePtr + __PropertyOffset_DefaultWaterMovementMode);
		}
		set
		{
			*(TEnumAsByte<EMovementMode>*)(NativePtr + __PropertyOffset_DefaultWaterMovementMode) = value;
		}
	}

	public unsafe float PredictionDataMaxMoveDeltaTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PredictionDataMaxMoveDeltaTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PredictionDataMaxMoveDeltaTime) = value;
		}
	}

	public unsafe TEnumAsByte<EMovementMode> GroundMovementMode
	{
		get
		{
			return *(TEnumAsByte<EMovementMode>*)(NativePtr + __PropertyOffset_GroundMovementMode);
		}
		set
		{
			*(TEnumAsByte<EMovementMode>*)(NativePtr + __PropertyOffset_GroundMovementMode) = value;
		}
	}

	public unsafe bool bMaintainHorizontalGroundVelocity
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bMaintainHorizontalGroundVelocity) & __PropertyMask_bMaintainHorizontalGroundVelocity) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bMaintainHorizontalGroundVelocity) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bMaintainHorizontalGroundVelocity) & ~__PropertyMask_bMaintainHorizontalGroundVelocity) | (value ? __PropertyMask_bMaintainHorizontalGroundVelocity : 0));
		}
	}

	public unsafe bool bImpartBaseVelocityX
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bImpartBaseVelocityX) & __PropertyMask_bImpartBaseVelocityX) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bImpartBaseVelocityX) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bImpartBaseVelocityX) & ~__PropertyMask_bImpartBaseVelocityX) | (value ? __PropertyMask_bImpartBaseVelocityX : 0));
		}
	}

	public unsafe bool bImpartBaseVelocityY
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bImpartBaseVelocityY) & __PropertyMask_bImpartBaseVelocityY) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bImpartBaseVelocityY) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bImpartBaseVelocityY) & ~__PropertyMask_bImpartBaseVelocityY) | (value ? __PropertyMask_bImpartBaseVelocityY : 0));
		}
	}

	public unsafe bool bImpartBaseVelocityZ
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bImpartBaseVelocityZ) & __PropertyMask_bImpartBaseVelocityZ) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bImpartBaseVelocityZ) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bImpartBaseVelocityZ) & ~__PropertyMask_bImpartBaseVelocityZ) | (value ? __PropertyMask_bImpartBaseVelocityZ : 0));
		}
	}

	public unsafe bool bImpartBaseAngularVelocity
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bImpartBaseAngularVelocity) & __PropertyMask_bImpartBaseAngularVelocity) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bImpartBaseAngularVelocity) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bImpartBaseAngularVelocity) & ~__PropertyMask_bImpartBaseAngularVelocity) | (value ? __PropertyMask_bImpartBaseAngularVelocity : 0));
		}
	}

	public unsafe bool bJustTeleported
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bJustTeleported) & __PropertyMask_bJustTeleported) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bJustTeleported) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bJustTeleported) & ~__PropertyMask_bJustTeleported) | (value ? __PropertyMask_bJustTeleported : 0));
		}
	}

	public unsafe bool bNetworkUpdateReceived
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bNetworkUpdateReceived) & __PropertyMask_bNetworkUpdateReceived) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bNetworkUpdateReceived) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bNetworkUpdateReceived) & ~__PropertyMask_bNetworkUpdateReceived) | (value ? __PropertyMask_bNetworkUpdateReceived : 0));
		}
	}

	public unsafe bool bNetworkMovementModeChanged
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bNetworkMovementModeChanged) & __PropertyMask_bNetworkMovementModeChanged) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bNetworkMovementModeChanged) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bNetworkMovementModeChanged) & ~__PropertyMask_bNetworkMovementModeChanged) | (value ? __PropertyMask_bNetworkMovementModeChanged : 0));
		}
	}

	public unsafe bool bIgnoreClientMovementErrorChecksAndCorrection
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIgnoreClientMovementErrorChecksAndCorrection) & __PropertyMask_bIgnoreClientMovementErrorChecksAndCorrection) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIgnoreClientMovementErrorChecksAndCorrection) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIgnoreClientMovementErrorChecksAndCorrection) & ~__PropertyMask_bIgnoreClientMovementErrorChecksAndCorrection) | (value ? __PropertyMask_bIgnoreClientMovementErrorChecksAndCorrection : 0));
		}
	}

	public unsafe bool bServerAcceptClientAuthoritativePosition
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bServerAcceptClientAuthoritativePosition) & __PropertyMask_bServerAcceptClientAuthoritativePosition) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bServerAcceptClientAuthoritativePosition) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bServerAcceptClientAuthoritativePosition) & ~__PropertyMask_bServerAcceptClientAuthoritativePosition) | (value ? __PropertyMask_bServerAcceptClientAuthoritativePosition : 0));
		}
	}

	public unsafe bool bNotifyApex
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bNotifyApex) & __PropertyMask_bNotifyApex) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bNotifyApex) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bNotifyApex) & ~__PropertyMask_bNotifyApex) | (value ? __PropertyMask_bNotifyApex : 0));
		}
	}

	public unsafe bool bCheatFlying
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCheatFlying) & __PropertyMask_bCheatFlying) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCheatFlying) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCheatFlying) & ~__PropertyMask_bCheatFlying) | (value ? __PropertyMask_bCheatFlying : 0));
		}
	}

	public unsafe bool bWantsToCrouch
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bWantsToCrouch) & __PropertyMask_bWantsToCrouch) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bWantsToCrouch) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bWantsToCrouch) & ~__PropertyMask_bWantsToCrouch) | (value ? __PropertyMask_bWantsToCrouch : 0));
		}
	}

	public unsafe bool bCrouchMaintainsBaseLocation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCrouchMaintainsBaseLocation) & __PropertyMask_bCrouchMaintainsBaseLocation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCrouchMaintainsBaseLocation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCrouchMaintainsBaseLocation) & ~__PropertyMask_bCrouchMaintainsBaseLocation) | (value ? __PropertyMask_bCrouchMaintainsBaseLocation : 0));
		}
	}

	public unsafe bool bIgnoreBaseRotation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIgnoreBaseRotation) & __PropertyMask_bIgnoreBaseRotation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIgnoreBaseRotation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIgnoreBaseRotation) & ~__PropertyMask_bIgnoreBaseRotation) | (value ? __PropertyMask_bIgnoreBaseRotation : 0));
		}
	}

	public unsafe bool bFastAttachedMove
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bFastAttachedMove) & __PropertyMask_bFastAttachedMove) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bFastAttachedMove) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bFastAttachedMove) & ~__PropertyMask_bFastAttachedMove) | (value ? __PropertyMask_bFastAttachedMove : 0));
		}
	}

	public unsafe bool bAlwaysCheckFloor
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAlwaysCheckFloor) & __PropertyMask_bAlwaysCheckFloor) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAlwaysCheckFloor) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAlwaysCheckFloor) & ~__PropertyMask_bAlwaysCheckFloor) | (value ? __PropertyMask_bAlwaysCheckFloor : 0));
		}
	}

	public unsafe bool bUseFlatBaseForFloorChecks
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseFlatBaseForFloorChecks) & __PropertyMask_bUseFlatBaseForFloorChecks) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseFlatBaseForFloorChecks) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseFlatBaseForFloorChecks) & ~__PropertyMask_bUseFlatBaseForFloorChecks) | (value ? __PropertyMask_bUseFlatBaseForFloorChecks : 0));
		}
	}

	public unsafe bool bPerformingJumpOff
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bPerformingJumpOff) & __PropertyMask_bPerformingJumpOff) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bPerformingJumpOff) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bPerformingJumpOff) & ~__PropertyMask_bPerformingJumpOff) | (value ? __PropertyMask_bPerformingJumpOff : 0));
		}
	}

	public unsafe bool bWantsToLeaveNavWalking
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bWantsToLeaveNavWalking) & __PropertyMask_bWantsToLeaveNavWalking) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bWantsToLeaveNavWalking) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bWantsToLeaveNavWalking) & ~__PropertyMask_bWantsToLeaveNavWalking) | (value ? __PropertyMask_bWantsToLeaveNavWalking : 0));
		}
	}

	public unsafe bool bUseRVOAvoidance
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseRVOAvoidance) & __PropertyMask_bUseRVOAvoidance) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseRVOAvoidance) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseRVOAvoidance) & ~__PropertyMask_bUseRVOAvoidance) | (value ? __PropertyMask_bUseRVOAvoidance : 0));
		}
	}

	public unsafe bool bRequestedMoveUseAcceleration
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRequestedMoveUseAcceleration) & __PropertyMask_bRequestedMoveUseAcceleration) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRequestedMoveUseAcceleration) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRequestedMoveUseAcceleration) & ~__PropertyMask_bRequestedMoveUseAcceleration) | (value ? __PropertyMask_bRequestedMoveUseAcceleration : 0));
		}
	}

	public unsafe bool bWasSimulatingRootMotion
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bWasSimulatingRootMotion) & __PropertyMask_bWasSimulatingRootMotion) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bWasSimulatingRootMotion) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bWasSimulatingRootMotion) & ~__PropertyMask_bWasSimulatingRootMotion) | (value ? __PropertyMask_bWasSimulatingRootMotion : 0));
		}
	}

	public unsafe bool bAllowPhysicsRotationDuringAnimRootMotion
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAllowPhysicsRotationDuringAnimRootMotion) & __PropertyMask_bAllowPhysicsRotationDuringAnimRootMotion) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAllowPhysicsRotationDuringAnimRootMotion) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAllowPhysicsRotationDuringAnimRootMotion) & ~__PropertyMask_bAllowPhysicsRotationDuringAnimRootMotion) | (value ? __PropertyMask_bAllowPhysicsRotationDuringAnimRootMotion : 0));
		}
	}

	public unsafe bool bHasRequestedVelocity
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHasRequestedVelocity) & __PropertyMask_bHasRequestedVelocity) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHasRequestedVelocity) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHasRequestedVelocity) & ~__PropertyMask_bHasRequestedVelocity) | (value ? __PropertyMask_bHasRequestedVelocity : 0));
		}
	}

	public unsafe bool bRequestedMoveWithMaxSpeed
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRequestedMoveWithMaxSpeed) & __PropertyMask_bRequestedMoveWithMaxSpeed) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRequestedMoveWithMaxSpeed) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRequestedMoveWithMaxSpeed) & ~__PropertyMask_bRequestedMoveWithMaxSpeed) | (value ? __PropertyMask_bRequestedMoveWithMaxSpeed : 0));
		}
	}

	public unsafe bool bWasAvoidanceUpdated
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bWasAvoidanceUpdated) & __PropertyMask_bWasAvoidanceUpdated) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bWasAvoidanceUpdated) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bWasAvoidanceUpdated) & ~__PropertyMask_bWasAvoidanceUpdated) | (value ? __PropertyMask_bWasAvoidanceUpdated : 0));
		}
	}

	public unsafe bool bProjectNavMeshWalking
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bProjectNavMeshWalking) & __PropertyMask_bProjectNavMeshWalking) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bProjectNavMeshWalking) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bProjectNavMeshWalking) & ~__PropertyMask_bProjectNavMeshWalking) | (value ? __PropertyMask_bProjectNavMeshWalking : 0));
		}
	}

	public unsafe bool bProjectNavMeshOnBothWorldChannels
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bProjectNavMeshOnBothWorldChannels) & __PropertyMask_bProjectNavMeshOnBothWorldChannels) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bProjectNavMeshOnBothWorldChannels) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bProjectNavMeshOnBothWorldChannels) & ~__PropertyMask_bProjectNavMeshOnBothWorldChannels) | (value ? __PropertyMask_bProjectNavMeshOnBothWorldChannels : 0));
		}
	}

	public unsafe float AvoidanceConsiderationRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AvoidanceConsiderationRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AvoidanceConsiderationRadius) = value;
		}
	}

	public unsafe FVector RequestedVelocity
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_RequestedVelocity);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_RequestedVelocity) = value;
		}
	}

	public unsafe int AvoidanceUID
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_AvoidanceUID);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_AvoidanceUID) = value;
		}
	}

	public FNavAvoidanceMask AvoidanceGroup
	{
		get
		{
			FastCheckIsValid();
			return _AvoidanceGroup ?? (_AvoidanceGroup = new FNavAvoidanceMask(NativePtr + __PropertyOffset_AvoidanceGroup, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FNavAvoidanceMask.StaticStruct(), NativePtr + __PropertyOffset_AvoidanceGroup, value.NativePtr);
		}
	}

	public FNavAvoidanceMask GroupsToAvoid
	{
		get
		{
			FastCheckIsValid();
			return _GroupsToAvoid ?? (_GroupsToAvoid = new FNavAvoidanceMask(NativePtr + __PropertyOffset_GroupsToAvoid, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FNavAvoidanceMask.StaticStruct(), NativePtr + __PropertyOffset_GroupsToAvoid, value.NativePtr);
		}
	}

	public FNavAvoidanceMask GroupsToIgnore
	{
		get
		{
			FastCheckIsValid();
			return _GroupsToIgnore ?? (_GroupsToIgnore = new FNavAvoidanceMask(NativePtr + __PropertyOffset_GroupsToIgnore, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FNavAvoidanceMask.StaticStruct(), NativePtr + __PropertyOffset_GroupsToIgnore, value.NativePtr);
		}
	}

	public unsafe float AvoidanceWeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AvoidanceWeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AvoidanceWeight) = value;
		}
	}

	public unsafe float AvoidancePredictAlpha
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AvoidancePredictAlpha);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AvoidancePredictAlpha) = value;
		}
	}

	public unsafe FVector PendingLaunchVelocity
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_PendingLaunchVelocity);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_PendingLaunchVelocity) = value;
		}
	}

	public unsafe float NavMeshProjectionInterval
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NavMeshProjectionInterval);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NavMeshProjectionInterval) = value;
		}
	}

	public unsafe float NavMeshProjectionTimer
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NavMeshProjectionTimer);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NavMeshProjectionTimer) = value;
		}
	}

	public unsafe float NavMeshProjectionInterpSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NavMeshProjectionInterpSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NavMeshProjectionInterpSpeed) = value;
		}
	}

	public unsafe float NavMeshProjectionHeightScaleUp
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NavMeshProjectionHeightScaleUp);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NavMeshProjectionHeightScaleUp) = value;
		}
	}

	public unsafe float NavMeshProjectionHeightScaleDown
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NavMeshProjectionHeightScaleDown);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NavMeshProjectionHeightScaleDown) = value;
		}
	}

	public unsafe float NavWalkingFloorDistTolerance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NavWalkingFloorDistTolerance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NavWalkingFloorDistTolerance) = value;
		}
	}

	public unsafe float MinTimeBetweenTimeStampResets
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinTimeBetweenTimeStampResets);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinTimeBetweenTimeStampResets) = value;
		}
	}

	public FRootMotionMovementParams RootMotionParams
	{
		get
		{
			FastCheckIsValid();
			return _RootMotionParams ?? (_RootMotionParams = new FRootMotionMovementParams(NativePtr + __PropertyOffset_RootMotionParams, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FRootMotionMovementParams.StaticStruct(), NativePtr + __PropertyOffset_RootMotionParams, value.NativePtr);
		}
	}

	public unsafe FVector AnimRootMotionVelocity
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_AnimRootMotionVelocity);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_AnimRootMotionVelocity) = value;
		}
	}

	public unsafe FVector AnimRootMotionRotateAxis
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_AnimRootMotionRotateAxis);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_AnimRootMotionRotateAxis) = value;
		}
	}

	public unsafe float AnimRootMotionRotateSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AnimRootMotionRotateSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AnimRootMotionRotateSpeed) = value;
		}
	}

	public unsafe bool bKuroAsyncRootMotion
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroAsyncRootMotion) & __PropertyMask_bKuroAsyncRootMotion) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroAsyncRootMotion) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroAsyncRootMotion) & ~__PropertyMask_bKuroAsyncRootMotion) | (value ? __PropertyMask_bKuroAsyncRootMotion : 0));
		}
	}

	public unsafe byte KuroPredictMotionMask
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_KuroPredictMotionMask);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_KuroPredictMotionMask) = value;
		}
	}

	public FKuroMovementSetting KuroMovementSetting
	{
		get
		{
			FastCheckIsValid();
			return _KuroMovementSetting ?? (_KuroMovementSetting = new FKuroMovementSetting(NativePtr + __PropertyOffset_KuroMovementSetting, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroMovementSetting.StaticStruct(), NativePtr + __PropertyOffset_KuroMovementSetting, value.NativePtr);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UCharacterMovementComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UCharacterMovementComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetWalkableFloorZ(float InWalkableFloorZ)
	{
		__SetWalkableFloorZ_Internal(NativePtr, InWalkableFloorZ);
	}

	public void SetWalkableFloorAngle(float InWalkableFloorAngle)
	{
		__SetWalkableFloorAngle_Internal(NativePtr, InWalkableFloorAngle);
	}

	public void SetMovementMode(EMovementMode NewMovementMode, byte NewCustomMode = 0)
	{
		__SetMovementMode_Internal(NativePtr, NewMovementMode, NewCustomMode);
	}

	public void SetKuroPlanarPhysWalking(bool bEnable)
	{
		__SetKuroPlanarPhysWalking_Internal(NativePtr, bEnable);
	}

	public void SetKuroMovementSettings(in FKuroMovementSetting? InKuroMovementSetting)
	{
		__SetKuroMovementSettings_Internal(NativePtr, (InKuroMovementSetting ?? new FKuroMovementSetting()).NativePtr);
	}

	public void SetKuroAsyncRootMotion(bool enable)
	{
		__SetKuroAsyncRootMotion_Internal(NativePtr, enable);
	}

	public void SetGroupsToIgnoreMask(in FNavAvoidanceMask? GroupMask)
	{
		__SetGroupsToIgnoreMask_Internal(NativePtr, (GroupMask ?? new FNavAvoidanceMask()).NativePtr);
	}

	public void SetGroupsToIgnore(int GroupFlags)
	{
		__SetGroupsToIgnore_Internal(NativePtr, GroupFlags);
	}

	public void SetGroupsToAvoidMask(in FNavAvoidanceMask? GroupMask)
	{
		__SetGroupsToAvoidMask_Internal(NativePtr, (GroupMask ?? new FNavAvoidanceMask()).NativePtr);
	}

	public void SetGroupsToAvoid(int GroupFlags)
	{
		__SetGroupsToAvoid_Internal(NativePtr, GroupFlags);
	}

	public void SetDefaultMovementMode()
	{
		__SetDefaultMovementMode_Internal(NativePtr);
	}

	public void SetAvoidanceGroupMask(in FNavAvoidanceMask? GroupMask)
	{
		__SetAvoidanceGroupMask_Internal(NativePtr, (GroupMask ?? new FNavAvoidanceMask()).NativePtr);
	}

	public void SetAvoidanceGroup(int GroupFlags)
	{
		__SetAvoidanceGroup_Internal(NativePtr, GroupFlags);
	}

	public void SetAvoidanceEnabled(bool bEnable)
	{
		__SetAvoidanceEnabled_Internal(NativePtr, bEnable);
	}

	public unsafe void SetAddRotation(FQuat InAddRotationOffset)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = InAddRotationOffset;
		__SetAddRotation_Internal(NativePtr, in reference);
	}

	public void SetAddMove(FVectorDouble InAddMoveOffset)
	{
		__SetAddMove_Internal(NativePtr, InAddMoveOffset);
	}

	public void MoveAdjust(in FVector Delta)
	{
		__MoveAdjust_Internal(NativePtr, in Delta);
	}

	public void KuroSwimming(float DeltaTime, bool Sweep, float Depth, float KuroBuoyancy, float Friction, float MaxSpeed, float Slope, float Accelerator, float Deceleration)
	{
		__KuroSwimming_Internal(NativePtr, DeltaTime, Sweep, Depth, KuroBuoyancy, Friction, MaxSpeed, Slope, Accelerator, Deceleration);
	}

	public bool KuroSlide(float DeltaTime, float AirFriction, float SlideFriction, FVector InputVelocity, float MaxSlideHorizontalSeed, FVector PrevBlockNormal, float MaxSlideVerticalSpeed = -1f, UCurveFloat? SpeedReduceCurve = null)
	{
		return __KuroSlide_Internal(NativePtr, DeltaTime, AirFriction, SlideFriction, InputVelocity, MaxSlideHorizontalSeed, PrevBlockNormal, MaxSlideVerticalSpeed, SpeedReduceCurve?.NativePtr ?? IntPtr.Zero);
	}

	public void KuroSetPredictionDataMaxMoveDeltaTime(float MaxMoveDeltaTime)
	{
		__KuroSetPredictionDataMaxMoveDeltaTime_Internal(NativePtr, MaxMoveDeltaTime);
	}

	public UKuroCustomMovementExtension? KuroRegisterCustomMovementExtension(byte InCustomMovementMode, TSubclassOf<UKuroCustomMovementExtension> ExtensionClass, bool bOverrideExisting)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroCustomMovementExtension>(__KuroRegisterCustomMovementExtension_Internal(NativePtr, InCustomMovementMode, ExtensionClass._NativePtr, bOverrideExisting));
	}

	public void KuroPendulum(float AddVelocityX, float AddVelocityY, float AddVelocityZ, float deltaTime, float Gravity, float Friction, float deceleration, float Accelerator, float MaxSpeed, float MaxFallingSpeed)
	{
		__KuroPendulum_Internal(NativePtr, AddVelocityX, AddVelocityY, AddVelocityZ, deltaTime, Gravity, Friction, deceleration, Accelerator, MaxSpeed, MaxFallingSpeed);
	}

	public void KuroMoveAlongFloor(in FVector InVelocity, float DeltaSeconds)
	{
		__KuroMoveAlongFloor_Internal(NativePtr, in InVelocity, DeltaSeconds);
	}

	public UKuroCustomMovementExtension? KuroGetCustomMovementExtension(byte InCustomMovementMode)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroCustomMovementExtension>(__KuroGetCustomMovementExtension_Internal(NativePtr, InCustomMovementMode));
	}

	public void KuroFlying(float deltaTime, float Gravity, float Friction, float deceleration, float Accelerator, float MaxSpeed, float MaxFallingSpeed)
	{
		__KuroFlying_Internal(NativePtr, deltaTime, Gravity, Friction, deceleration, Accelerator, MaxSpeed, MaxFallingSpeed);
	}

	public unsafe bool KuroFindNavFloor(in FVector TestLocation, ref FVector NavFloorLocation)
	{
		fixed (FVector* ptr = &NavFloorLocation)
		{
			void* ptr2 = ptr;
			return __KuroFindNavFloor_Internal(NativePtr, in TestLocation, ref NavFloorLocation);
		}
	}

	public void Kuro_SetGravityDirect(FVector InGravityDirect)
	{
		__Kuro_SetGravityDirect_Internal(NativePtr, InGravityDirect);
	}

	public int Kuro_GetKuroBlockHitIndexWhenMove()
	{
		return __Kuro_GetKuroBlockHitIndexWhenMove_Internal(NativePtr);
	}

	public FVector Kuro_GetGravityDirect()
	{
		return __Kuro_GetGravityDirect_Internal(NativePtr);
	}

	public FRotator Kuro_GetGravityDeltaRot()
	{
		return __Kuro_GetGravityDeltaRot_Internal(NativePtr);
	}

	public FVector Kuro_GetGravity()
	{
		return __Kuro_GetGravity_Internal(NativePtr);
	}

	public FVector Kuro_GetBlockDirectWhenMove()
	{
		return __Kuro_GetBlockDirectWhenMove_Internal(NativePtr);
	}

	public AActor? Kuro_GetBlockActorWhenMove()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Kuro_GetBlockActorWhenMove_Internal(NativePtr));
	}

	public void K2_KuroEndScopedMovementUpdate()
	{
		__K2_KuroEndScopedMovementUpdate_Internal(NativePtr);
	}

	public void K2_KuroBeginScopedMovementUpdate()
	{
		__K2_KuroBeginScopedMovementUpdate_Internal(NativePtr);
	}

	public float K2_GetWalkableFloorZ()
	{
		return __K2_GetWalkableFloorZ_Internal(NativePtr);
	}

	public float K2_GetWalkableFloorAngle()
	{
		return __K2_GetWalkableFloorAngle_Internal(NativePtr);
	}

	public float K2_GetModifiedMaxAcceleration()
	{
		return __K2_GetModifiedMaxAcceleration_Internal(NativePtr);
	}

	public void K2_FindFloor(FVector CapsuleLocation, ref FFindFloorResult? FloorResult)
	{
		__K2_FindFloor_Internal(NativePtr, CapsuleLocation, (FloorResult ?? new FFindFloorResult()).NativePtr);
	}

	public void K2_ComputeFloorDist(FVector CapsuleLocation, float LineDistance, float SweepDistance, float SweepRadius, ref FFindFloorResult? FloorResult)
	{
		__K2_ComputeFloorDist_Internal(NativePtr, CapsuleLocation, LineDistance, SweepDistance, SweepRadius, (FloorResult ?? new FFindFloorResult()).NativePtr);
	}

	public bool IsWalking()
	{
		return __IsWalking_Internal(NativePtr);
	}

	public bool IsWalkable(in FHitResult? Hit)
	{
		return __IsWalkable_Internal(NativePtr, (Hit ?? new FHitResult()).NativePtr);
	}

	public float GetValidPerchRadius()
	{
		return __GetValidPerchRadius_Internal(NativePtr);
	}

	public float GetPerchRadiusThreshold()
	{
		return __GetPerchRadiusThreshold_Internal(NativePtr);
	}

	public UPrimitiveComponent? GetMovementBase()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UPrimitiveComponent>(__GetMovementBase_Internal(NativePtr));
	}

	public float GetMinAnalogSpeed()
	{
		return __GetMinAnalogSpeed_Internal(NativePtr);
	}

	public float GetMaxJumpHeightWithJumpTime()
	{
		return __GetMaxJumpHeightWithJumpTime_Internal(NativePtr);
	}

	public float GetMaxJumpHeight()
	{
		return __GetMaxJumpHeight_Internal(NativePtr);
	}

	public float GetMaxBrakingDeceleration()
	{
		return __GetMaxBrakingDeceleration_Internal(NativePtr);
	}

	public float GetMaxAcceleration()
	{
		return __GetMaxAcceleration_Internal(NativePtr);
	}

	public FVector GetLastUpdateVelocity()
	{
		return __GetLastUpdateVelocity_Internal(NativePtr);
	}

	public FRotator GetLastUpdateRotation()
	{
		return __GetLastUpdateRotation_Internal(NativePtr);
	}

	public FVector GetLastUpdateLocation()
	{
		return __GetLastUpdateLocation_Internal(NativePtr);
	}

	public FVector GetImpartedMovementBaseVelocity()
	{
		return __GetImpartedMovementBaseVelocity_Internal(NativePtr);
	}

	public FVector GetCurrentAcceleration()
	{
		return __GetCurrentAcceleration_Internal(NativePtr);
	}

	public ACharacter? GetCharacterOwner()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ACharacter>(__GetCharacterOwner_Internal(NativePtr));
	}

	public float GetAnalogInputModifier()
	{
		return __GetAnalogInputModifier_Internal(NativePtr);
	}

	public void DisableMovement()
	{
		__DisableMovement_Internal(NativePtr);
	}

	public void D_MoveAdjust(in FVectorDouble Delta)
	{
		__D_MoveAdjust_Internal(NativePtr, in Delta);
	}

	public void D_K2_FindFloor(FVectorDouble CapsuleLocation, ref FFindFloorResult? FloorResult)
	{
		__D_K2_FindFloor_Internal(NativePtr, CapsuleLocation, (FloorResult ?? new FFindFloorResult()).NativePtr);
	}

	public void ClearAccumulatedForces()
	{
		__ClearAccumulatedForces_Internal(NativePtr);
	}

	public void CapsuleTouchedEvenBlock(UPrimitiveComponent? OverlappedComp, AActor? Other, UPrimitiveComponent? OtherComp, int OtherBodyIndex, bool bFromSweep, in FHitResult? SweepResult)
	{
		__CapsuleTouchedEvenBlock_Internal(NativePtr, OverlappedComp?.NativePtr ?? IntPtr.Zero, Other?.NativePtr ?? IntPtr.Zero, OtherComp?.NativePtr ?? IntPtr.Zero, OtherBodyIndex, bFromSweep, (SweepResult ?? new FHitResult()).NativePtr);
	}

	public void CapsuleTouched(UPrimitiveComponent? OverlappedComp, AActor? Other, UPrimitiveComponent? OtherComp, int OtherBodyIndex, bool bFromSweep, in FHitResult? SweepResult)
	{
		__CapsuleTouched_Internal(NativePtr, OverlappedComp?.NativePtr ?? IntPtr.Zero, Other?.NativePtr ?? IntPtr.Zero, OtherComp?.NativePtr ?? IntPtr.Zero, OtherBodyIndex, bFromSweep, (SweepResult ?? new FHitResult()).NativePtr);
	}

	public void CalcVelocity(float DeltaTime, float Friction, bool bFluid, float BrakingDeceleration)
	{
		__CalcVelocity_Internal(NativePtr, DeltaTime, Friction, bFluid, BrakingDeceleration);
	}

	public unsafe void AddReplayData(ref FVector RemoteLocation, ref FRotator RemoteRotation, ref FVector RemoteVelocity, ref FVector RemoteAcceleration, byte RemoteViewPitch, float Time)
	{
		fixed (FVector* ptr = &RemoteLocation)
		{
			void* ptr2 = ptr;
			fixed (FRotator* ptr3 = &RemoteRotation)
			{
				void* ptr4 = ptr3;
				fixed (FVector* ptr5 = &RemoteVelocity)
				{
					void* ptr6 = ptr5;
					fixed (FVector* ptr7 = &RemoteAcceleration)
					{
						void* ptr8 = ptr7;
						__AddReplayData_Internal(NativePtr, ref RemoteLocation, ref RemoteRotation, ref RemoteVelocity, ref RemoteAcceleration, RemoteViewPitch, Time);
					}
				}
			}
		}
	}

	public void AddImpulse(FVector Impulse, bool bVelocityChange = false)
	{
		__AddImpulse_Internal(NativePtr, Impulse, bVelocityChange);
	}

	public void AddForce(FVector Force)
	{
		__AddForce_Internal(NativePtr, Force);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWalkableFloorZ_Internal(nint @this, float InWalkableFloorZ);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWalkableFloorAngle_Internal(nint @this, float InWalkableFloorAngle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMovementMode_Internal(nint @this, TEnumAsByte<EMovementMode> NewMovementMode, byte NewCustomMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroPlanarPhysWalking_Internal(nint @this, bool bEnable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroMovementSettings_Internal(nint @this, nint InKuroMovementSetting);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroAsyncRootMotion_Internal(nint @this, bool enable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGroupsToIgnoreMask_Internal(nint @this, nint GroupMask);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGroupsToIgnore_Internal(nint @this, int GroupFlags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGroupsToAvoidMask_Internal(nint @this, nint GroupMask);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGroupsToAvoid_Internal(nint @this, int GroupFlags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDefaultMovementMode_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAvoidanceGroupMask_Internal(nint @this, nint GroupMask);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAvoidanceGroup_Internal(nint @this, int GroupFlags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAvoidanceEnabled_Internal(nint @this, bool bEnable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAddRotation_Internal(nint @this, in FQuat InAddRotationOffset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAddMove_Internal(nint @this, FVectorDouble InAddMoveOffset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MoveAdjust_Internal(nint @this, in FVector Delta);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KuroSwimming_Internal(nint @this, float DeltaTime, bool Sweep, float Depth, float KuroBuoyancy, float Friction, float MaxSpeed, float Slope, float Accelerator, float Deceleration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __KuroSlide_Internal(nint @this, float DeltaTime, float AirFriction, float SlideFriction, FVector InputVelocity, float MaxSlideHorizontalSeed, FVector PrevBlockNormal, float MaxSlideVerticalSpeed, nint SpeedReduceCurve);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KuroSetPredictionDataMaxMoveDeltaTime_Internal(nint @this, float MaxMoveDeltaTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __KuroRegisterCustomMovementExtension_Internal(nint @this, byte InCustomMovementMode, nint ExtensionClass, bool bOverrideExisting);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KuroPendulum_Internal(nint @this, float AddVelocityX, float AddVelocityY, float AddVelocityZ, float deltaTime, float Gravity, float Friction, float deceleration, float Accelerator, float MaxSpeed, float MaxFallingSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KuroMoveAlongFloor_Internal(nint @this, in FVector InVelocity, float DeltaSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __KuroGetCustomMovementExtension_Internal(nint @this, byte InCustomMovementMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KuroFlying_Internal(nint @this, float deltaTime, float Gravity, float Friction, float deceleration, float Accelerator, float MaxSpeed, float MaxFallingSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __KuroFindNavFloor_Internal(nint @this, in FVector TestLocation, ref FVector NavFloorLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Kuro_SetGravityDirect_Internal(nint @this, FVector InGravityDirect);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __Kuro_GetKuroBlockHitIndexWhenMove_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __Kuro_GetGravityDirect_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __Kuro_GetGravityDeltaRot_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __Kuro_GetGravity_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __Kuro_GetBlockDirectWhenMove_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Kuro_GetBlockActorWhenMove_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_KuroEndScopedMovementUpdate_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_KuroBeginScopedMovementUpdate_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __K2_GetWalkableFloorZ_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __K2_GetWalkableFloorAngle_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __K2_GetModifiedMaxAcceleration_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_FindFloor_Internal(nint @this, FVector CapsuleLocation, nint FloorResult);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_ComputeFloorDist_Internal(nint @this, FVector CapsuleLocation, float LineDistance, float SweepDistance, float SweepRadius, nint FloorResult);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsWalking_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsWalkable_Internal(nint @this, nint Hit);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetValidPerchRadius_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetPerchRadiusThreshold_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetMovementBase_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetMinAnalogSpeed_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetMaxJumpHeightWithJumpTime_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetMaxJumpHeight_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetMaxBrakingDeceleration_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetMaxAcceleration_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetLastUpdateVelocity_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __GetLastUpdateRotation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetLastUpdateLocation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetImpartedMovementBaseVelocity_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetCurrentAcceleration_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCharacterOwner_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetAnalogInputModifier_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DisableMovement_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_MoveAdjust_Internal(nint @this, in FVectorDouble Delta);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_K2_FindFloor_Internal(nint @this, FVectorDouble CapsuleLocation, nint FloorResult);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearAccumulatedForces_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CapsuleTouchedEvenBlock_Internal(nint @this, nint OverlappedComp, nint Other, nint OtherComp, int OtherBodyIndex, bool bFromSweep, nint SweepResult);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CapsuleTouched_Internal(nint @this, nint OverlappedComp, nint Other, nint OtherComp, int OtherBodyIndex, bool bFromSweep, nint SweepResult);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CalcVelocity_Internal(nint @this, float DeltaTime, float Friction, bool bFluid, float BrakingDeceleration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddReplayData_Internal(nint @this, ref FVector RemoteLocation, ref FRotator RemoteRotation, ref FVector RemoteVelocity, ref FVector RemoteAcceleration, byte RemoteViewPitch, float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddImpulse_Internal(nint @this, FVector Impulse, bool bVelocityChange);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddForce_Internal(nint @this, FVector Force);

	static UCharacterMovementComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.CharacterMovementComponent");
	}

	protected UCharacterMovementComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
