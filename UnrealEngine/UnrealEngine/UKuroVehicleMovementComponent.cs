#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroVehicle.KuroVehicleMovementComponent")]
[UnrealStructLayout(3488, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 3488)]
public class UKuroVehicleMovementComponent : UPawnMovementComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroVehicle.KuroVehicleMovementComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_VehicleOwner;

	internal static int __PropertyOffset_VehicleShapes;

	private TArray<UShapeComponent>? _VehicleShapes;

	internal static int __PropertyOffset_VehicleShapeBounds;

	internal static int __PropertyOffset_VehicleShapeBoundsOffset;

	internal static int __PropertyOffset_MovementMode;

	internal static int __PropertyOffset_CustomMovementMode;

	internal static int __PropertyOffset_bEnableScopedMovementUpdates;

	internal static byte __PropertyMask_bEnableScopedMovementUpdates;

	internal static int __PropertyOffset_bRunPhysicsWithNoController;

	internal static byte __PropertyMask_bRunPhysicsWithNoController;

	internal static int __PropertyOffset_GravityScale;

	internal static int __PropertyOffset_MaxAcceleration;

	internal static int __PropertyOffset_MinAcceleration;

	internal static int __PropertyOffset_MaxBrakeAcceleration;

	internal static int __PropertyOffset_MaxBackwardAcceleration;

	internal static int __PropertyOffset_MaxSpeed;

	internal static int __PropertyOffset_RotationVelocity;

	internal static int __PropertyOffset_RotationAcceleration;

	internal static int __PropertyOffset_MaxFloatingSpeed;

	internal static int __PropertyOffset_FloatingFrictionFactor;

	internal static int __PropertyOffset_ForbidGravityDirectMove;

	internal static int __PropertyOffset_BuoyancyBalanceRatio;

	internal static int __PropertyOffset_StrandedWaterDepthThreshold;

	internal static int __PropertyOffset_SafetyDepthTolerrance;

	internal static int __PropertyOffset_bSafetyDepthCheck;

	internal static int __PropertyOffset_MaxWaterDiveDist;

	internal static int __PropertyOffset_MaxBackwardSpeed;

	internal static int __PropertyOffset_MinFriction;

	internal static int __PropertyOffset_MaxFriction;

	internal static int __PropertyOffset_ExtraFrictionWhenExceedMaxSpeed;

	internal static int __PropertyOffset_MaxRotationSpeed;

	internal static int __PropertyOffset_MaxRotationYawAcceleration;

	internal static int __PropertyOffset_MinRotationYawAcceleration;

	internal static int __PropertyOffset_RotAngleCoef;

	internal static int __PropertyOffset_RotSpeedCoef;

	internal static int __PropertyOffset_RotConstCoef;

	internal static int __PropertyOffset_RotFrictionFactor;

	internal static int __PropertyOffset_StaticRotFriction;

	internal static int __PropertyOffset_RotaryInertia;

	internal static int __PropertyOffset_SpeedImpactFactor;

	internal static int __PropertyOffset_SpeedImpactHorizontalFactor;

	internal static int __PropertyOffset_RotationImpactFactor;

	internal static int __PropertyOffset_MaxExtrutionDistance;

	internal static int __PropertyOffset_ExtrusionSpeed;

	internal static int __PropertyOffset_bEnableRotationExtrusion;

	internal static int __PropertyOffset_RotationExtrusionSpeed;

	internal static int __PropertyOffset_MaxSafeWaterGravityAngle;

	internal static int __PropertyOffset_RotPitchFrictionRatio;

	internal static int __PropertyOffset_MaxRotationPitchAcceleration;

	internal static int __PropertyOffset_WaterDepth;

	internal static int __PropertyOffset_WaterNormal;

	internal static int __PropertyOffset_bOrientRotationToMovement;

	internal static byte __PropertyMask_bOrientRotationToMovement;

	internal static int __PropertyOffset_bUseControllerDesiredRotation;

	internal static byte __PropertyMask_bUseControllerDesiredRotation;

	internal static int __PropertyOffset_RotationRate;

	internal static int __PropertyOffset_UseNewRotCalculation;

	internal static int __PropertyOffset_Acceleration;

	internal static int __PropertyOffset_LastUpdateRotation;

	internal static int __PropertyOffset_LastUpdateLocation;

	internal static int __PropertyOffset_LastUpdateVelocity;

	internal static int __PropertyOffset_LastUpdateRotationVelocity;

	internal static int __PropertyOffset_PendingImpulseToApply;

	internal static int __PropertyOffset_PendingForceToApply;

	internal static int __PropertyOffset_PendingRotImpluseToApply;

	internal static int __PropertyOffset_AnalogInputModifier;

	internal static int __PropertyOffset_MaxSimulationTimeStep;

	internal static int __PropertyOffset_MaxSimulationIterations;

	internal static int __PropertyOffset_MaxSimulationRotationIterations;

	internal static int __PropertyOffset_MaxDepenetrationWithGeometry;

	internal static int __PropertyOffset_MaxDepenetrationWithGeometryAsProxy;

	internal static int __PropertyOffset_MaxDepenetrationWithPawn;

	internal static int __PropertyOffset_MaxDepenetrationWithPawnAsProxy;

	internal static int __PropertyOffset_RootMotionParams;

	private FRootMotionMovementParams? _RootMotionParams;

	internal static int __PropertyOffset_AnimRootMotionVelocity;

	internal static int __PropertyOffset_bDeferUpdateMoveComponent;

	internal static byte __PropertyMask_bDeferUpdateMoveComponent;

	internal static int __PropertyOffset_DeferredUpdatedMoveComponent;

	internal static int __PropertyOffset_bForbiddenTickPose;

	internal static int __PropertyOffset_bMovementInProgress;

	internal static byte __PropertyMask_bMovementInProgress;

	internal static int __PropertyOffset_MotorConfigDataTable;

	internal static int __PropertyOffset_MotorConfigHelper;

	internal static int __PropertyOffset_bDebugDraw;

	internal static int __PropertyOffset_bDebugDrawWheel;

	internal static int __PropertyOffset_bDebugDrawHang;

	internal static int __PropertyOffset_MotorShapeConfig;

	private FMotorShapeConfig? _MotorShapeConfig;

	internal static int __PropertyOffset_MaxBaseMovementAccel;

	internal static int __PropertyOffset_MaxBaseMovementRotateAccel;

	internal static int __PropertyOffset_MotorAirFriction;

	internal static int __PropertyOffset_UseComplexCollisionSpeedThreshold;

	internal static int __PropertyOffset_MotorStuckRotateFriction;

	internal static int __PropertyOffset_MotorBodyAngularLengths;

	internal static int __PropertyOffset_MotorBodyAngularRateInHitSpeed;

	private FMotorFloatRange? _MotorBodyAngularRateInHitSpeed;

	internal static int __PropertyOffset_HangRotateWeakenWhenTwoWheelOnGroup;

	internal static int __PropertyOffset_MotorFrontWheelHang;

	private FMotorHangConfigParams? _MotorFrontWheelHang;

	internal static int __PropertyOffset_MotorBackWheelHang;

	private FMotorHangConfigParams? _MotorBackWheelHang;

	internal static int __PropertyOffset_MotorAccelConfig;

	private FMotorAccelConfig? _MotorAccelConfig;

	internal static int __PropertyOffset_RootMotionMask;

	internal static int __PropertyOffset_MotorSubState;

	internal static int __PropertyOffset_WheelDisplayInfosObj;

	internal static int __PropertyOffset_LastMotorHitPart;

	internal static int __PropertyOffset_AccumulatedRootMotionInMotorRailMove;

	private FRootMotionMovementParams? _AccumulatedRootMotionInMotorRailMove;

	public unsafe AKuroBaseVehicle? VehicleOwner
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AKuroBaseVehicle>((void**)(NativePtr + __PropertyOffset_VehicleOwner));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_VehicleOwner), value);
		}
	}

	public TArray<UShapeComponent> VehicleShapes
	{
		get
		{
			FastCheckIsValid();
			return _VehicleShapes ?? (_VehicleShapes = new TArray<UShapeComponent>(NativePtr + __PropertyOffset_VehicleShapes, this));
		}
		set
		{
			VehicleShapes.CopyAssign(value);
		}
	}

	public unsafe FBoxSphereBounds VehicleShapeBounds
	{
		get
		{
			return *(FBoxSphereBounds*)(NativePtr + __PropertyOffset_VehicleShapeBounds);
		}
		set
		{
			*(FBoxSphereBounds*)(NativePtr + __PropertyOffset_VehicleShapeBounds) = value;
		}
	}

	public unsafe FVector VehicleShapeBoundsOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_VehicleShapeBoundsOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_VehicleShapeBoundsOffset) = value;
		}
	}

	public unsafe TEnumAsByte<EKuroVehicleMovementMode> MovementMode
	{
		get
		{
			return *(TEnumAsByte<EKuroVehicleMovementMode>*)(NativePtr + __PropertyOffset_MovementMode);
		}
		set
		{
			*(TEnumAsByte<EKuroVehicleMovementMode>*)(NativePtr + __PropertyOffset_MovementMode) = value;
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

	public unsafe float MinAcceleration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinAcceleration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinAcceleration) = value;
		}
	}

	public unsafe float MaxBrakeAcceleration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxBrakeAcceleration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxBrakeAcceleration) = value;
		}
	}

	public unsafe float MaxBackwardAcceleration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxBackwardAcceleration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxBackwardAcceleration) = value;
		}
	}

	public unsafe float MaxSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxSpeed) = value;
		}
	}

	public unsafe FRotator RotationVelocity
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_RotationVelocity);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_RotationVelocity) = value;
		}
	}

	public unsafe FRotator RotationAcceleration
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_RotationAcceleration);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_RotationAcceleration) = value;
		}
	}

	public unsafe float MaxFloatingSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxFloatingSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxFloatingSpeed) = value;
		}
	}

	public unsafe float FloatingFrictionFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FloatingFrictionFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FloatingFrictionFactor) = value;
		}
	}

	public unsafe bool ForbidGravityDirectMove
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ForbidGravityDirectMove);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ForbidGravityDirectMove) = value;
		}
	}

	public unsafe float BuoyancyBalanceRatio
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BuoyancyBalanceRatio);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BuoyancyBalanceRatio) = value;
		}
	}

	public unsafe float StrandedWaterDepthThreshold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StrandedWaterDepthThreshold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StrandedWaterDepthThreshold) = value;
		}
	}

	public unsafe float SafetyDepthTolerrance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SafetyDepthTolerrance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SafetyDepthTolerrance) = value;
		}
	}

	public unsafe bool bSafetyDepthCheck
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSafetyDepthCheck);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSafetyDepthCheck) = value;
		}
	}

	public unsafe float MaxWaterDiveDist
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxWaterDiveDist);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxWaterDiveDist) = value;
		}
	}

	public unsafe float MaxBackwardSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxBackwardSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxBackwardSpeed) = value;
		}
	}

	public unsafe float MinFriction
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinFriction);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinFriction) = value;
		}
	}

	public unsafe float MaxFriction
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxFriction);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxFriction) = value;
		}
	}

	public unsafe float ExtraFrictionWhenExceedMaxSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ExtraFrictionWhenExceedMaxSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ExtraFrictionWhenExceedMaxSpeed) = value;
		}
	}

	public unsafe float MaxRotationSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxRotationSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxRotationSpeed) = value;
		}
	}

	public unsafe float MaxRotationYawAcceleration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxRotationYawAcceleration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxRotationYawAcceleration) = value;
		}
	}

	public unsafe float MinRotationYawAcceleration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinRotationYawAcceleration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinRotationYawAcceleration) = value;
		}
	}

	public unsafe float RotAngleCoef
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RotAngleCoef);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RotAngleCoef) = value;
		}
	}

	public unsafe float RotSpeedCoef
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RotSpeedCoef);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RotSpeedCoef) = value;
		}
	}

	public unsafe float RotConstCoef
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RotConstCoef);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RotConstCoef) = value;
		}
	}

	public unsafe float RotFrictionFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RotFrictionFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RotFrictionFactor) = value;
		}
	}

	public unsafe float StaticRotFriction
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StaticRotFriction);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StaticRotFriction) = value;
		}
	}

	public unsafe float RotaryInertia
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RotaryInertia);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RotaryInertia) = value;
		}
	}

	public unsafe float SpeedImpactFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpeedImpactFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpeedImpactFactor) = value;
		}
	}

	public unsafe float SpeedImpactHorizontalFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpeedImpactHorizontalFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpeedImpactHorizontalFactor) = value;
		}
	}

	public unsafe float RotationImpactFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RotationImpactFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RotationImpactFactor) = value;
		}
	}

	public unsafe float MaxExtrutionDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxExtrutionDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxExtrutionDistance) = value;
		}
	}

	public unsafe float ExtrusionSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ExtrusionSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ExtrusionSpeed) = value;
		}
	}

	public unsafe bool bEnableRotationExtrusion
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableRotationExtrusion);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableRotationExtrusion) = value;
		}
	}

	public unsafe float RotationExtrusionSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RotationExtrusionSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RotationExtrusionSpeed) = value;
		}
	}

	public unsafe float MaxSafeWaterGravityAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxSafeWaterGravityAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxSafeWaterGravityAngle) = value;
		}
	}

	public unsafe float RotPitchFrictionRatio
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RotPitchFrictionRatio);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RotPitchFrictionRatio) = value;
		}
	}

	public unsafe float MaxRotationPitchAcceleration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxRotationPitchAcceleration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxRotationPitchAcceleration) = value;
		}
	}

	public unsafe float WaterDepth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WaterDepth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WaterDepth) = value;
		}
	}

	public unsafe FVector WaterNormal
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_WaterNormal);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_WaterNormal) = value;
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

	public unsafe bool UseNewRotCalculation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_UseNewRotCalculation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_UseNewRotCalculation) = value;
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

	public unsafe FRotator LastUpdateRotationVelocity
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_LastUpdateRotationVelocity);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_LastUpdateRotationVelocity) = value;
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

	public unsafe FRotator PendingRotImpluseToApply
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_PendingRotImpluseToApply);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_PendingRotImpluseToApply) = value;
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

	public unsafe int MaxSimulationRotationIterations
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxSimulationRotationIterations);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxSimulationRotationIterations) = value;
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

	public unsafe UDataTable? MotorConfigDataTable
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UDataTable>((void**)(NativePtr + __PropertyOffset_MotorConfigDataTable));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MotorConfigDataTable), value);
		}
	}

	public unsafe UKuroConfigHelper? MotorConfigHelper
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroConfigHelper>((void**)(NativePtr + __PropertyOffset_MotorConfigHelper));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MotorConfigHelper), value);
		}
	}

	public unsafe bool bDebugDraw
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDebugDraw);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDebugDraw) = value;
		}
	}

	public unsafe bool bDebugDrawWheel
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDebugDrawWheel);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDebugDrawWheel) = value;
		}
	}

	public unsafe bool bDebugDrawHang
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDebugDrawHang);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDebugDrawHang) = value;
		}
	}

	public FMotorShapeConfig MotorShapeConfig
	{
		get
		{
			FastCheckIsValid();
			return _MotorShapeConfig ?? (_MotorShapeConfig = new FMotorShapeConfig(NativePtr + __PropertyOffset_MotorShapeConfig, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorShapeConfig.StaticStruct(), NativePtr + __PropertyOffset_MotorShapeConfig, value.NativePtr);
		}
	}

	public unsafe float MaxBaseMovementAccel
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxBaseMovementAccel);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxBaseMovementAccel) = value;
		}
	}

	public unsafe float MaxBaseMovementRotateAccel
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxBaseMovementRotateAccel);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxBaseMovementRotateAccel) = value;
		}
	}

	public unsafe float MotorAirFriction
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MotorAirFriction);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MotorAirFriction) = value;
		}
	}

	public unsafe FFloatRange UseComplexCollisionSpeedThreshold
	{
		get
		{
			return *(FFloatRange*)(NativePtr + __PropertyOffset_UseComplexCollisionSpeedThreshold);
		}
		set
		{
			*(FFloatRange*)(NativePtr + __PropertyOffset_UseComplexCollisionSpeedThreshold) = value;
		}
	}

	public unsafe float MotorStuckRotateFriction
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MotorStuckRotateFriction);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MotorStuckRotateFriction) = value;
		}
	}

	public unsafe FVector MotorBodyAngularLengths
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_MotorBodyAngularLengths);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_MotorBodyAngularLengths) = value;
		}
	}

	public FMotorFloatRange MotorBodyAngularRateInHitSpeed
	{
		get
		{
			FastCheckIsValid();
			return _MotorBodyAngularRateInHitSpeed ?? (_MotorBodyAngularRateInHitSpeed = new FMotorFloatRange(NativePtr + __PropertyOffset_MotorBodyAngularRateInHitSpeed, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorFloatRange.StaticStruct(), NativePtr + __PropertyOffset_MotorBodyAngularRateInHitSpeed, value.NativePtr);
		}
	}

	public unsafe float HangRotateWeakenWhenTwoWheelOnGroup
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_HangRotateWeakenWhenTwoWheelOnGroup);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_HangRotateWeakenWhenTwoWheelOnGroup) = value;
		}
	}

	public FMotorHangConfigParams MotorFrontWheelHang
	{
		get
		{
			FastCheckIsValid();
			return _MotorFrontWheelHang ?? (_MotorFrontWheelHang = new FMotorHangConfigParams(NativePtr + __PropertyOffset_MotorFrontWheelHang, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorHangConfigParams.StaticStruct(), NativePtr + __PropertyOffset_MotorFrontWheelHang, value.NativePtr);
		}
	}

	public FMotorHangConfigParams MotorBackWheelHang
	{
		get
		{
			FastCheckIsValid();
			return _MotorBackWheelHang ?? (_MotorBackWheelHang = new FMotorHangConfigParams(NativePtr + __PropertyOffset_MotorBackWheelHang, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorHangConfigParams.StaticStruct(), NativePtr + __PropertyOffset_MotorBackWheelHang, value.NativePtr);
		}
	}

	public FMotorAccelConfig MotorAccelConfig
	{
		get
		{
			FastCheckIsValid();
			return _MotorAccelConfig ?? (_MotorAccelConfig = new FMotorAccelConfig(NativePtr + __PropertyOffset_MotorAccelConfig, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorAccelConfig.StaticStruct(), NativePtr + __PropertyOffset_MotorAccelConfig, value.NativePtr);
		}
	}

	public unsafe byte RootMotionMask
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_RootMotionMask);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_RootMotionMask) = value;
		}
	}

	public unsafe EMotorSubState MotorSubState
	{
		get
		{
			return *(EMotorSubState*)(NativePtr + __PropertyOffset_MotorSubState);
		}
		set
		{
			*(EMotorSubState*)(NativePtr + __PropertyOffset_MotorSubState) = value;
		}
	}

	public unsafe UMotorWheelDisplayInfoObject? WheelDisplayInfosObj
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMotorWheelDisplayInfoObject>((void**)(NativePtr + __PropertyOffset_WheelDisplayInfosObj));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_WheelDisplayInfosObj), value);
		}
	}

	public unsafe EMotorPart LastMotorHitPart
	{
		get
		{
			return *(EMotorPart*)(NativePtr + __PropertyOffset_LastMotorHitPart);
		}
		set
		{
			*(EMotorPart*)(NativePtr + __PropertyOffset_LastMotorHitPart) = value;
		}
	}

	public FRootMotionMovementParams AccumulatedRootMotionInMotorRailMove
	{
		get
		{
			FastCheckIsValid();
			return _AccumulatedRootMotionInMotorRailMove ?? (_AccumulatedRootMotionInMotorRailMove = new FRootMotionMovementParams(NativePtr + __PropertyOffset_AccumulatedRootMotionInMotorRailMove, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FRootMotionMovementParams.StaticStruct(), NativePtr + __PropertyOffset_AccumulatedRootMotionInMotorRailMove, value.NativePtr);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroVehicleMovementComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroVehicleMovementComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void UpdateMotorRailMoveTransform(float DeltaSeconds, FTransformDouble TargetTransform, bool bApplyRootMotion = true, bool bSweep = true)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = TargetTransform;
		__UpdateMotorRailMoveTransform_Internal(NativePtr, DeltaSeconds, in reference, bApplyRootMotion, bSweep);
	}

	public void TryMotorcyclingOneStep(int Index)
	{
		__TryMotorcyclingOneStep_Internal(NativePtr, Index);
	}

	public void SetSimulatedMotorWheelInfos(ref TArray<FMotorWheelDisplayInfo>? In)
	{
		__SetSimulatedMotorWheelInfos_Internal(NativePtr, (In ?? new TArray<FMotorWheelDisplayInfo>()).NativePtr);
	}

	public void SetRecordTimeLengthAndPeriod(float InMaxTimeLength, float InPeriod)
	{
		__SetRecordTimeLengthAndPeriod_Internal(NativePtr, InMaxTimeLength, InPeriod);
	}

	public void SetMovementMode(EKuroVehicleMovementMode NewMovementMode, byte NewCustomMode = 0)
	{
		__SetMovementMode_Internal(NativePtr, NewMovementMode, NewCustomMode);
	}

	public void SetMotorSubState(EMotorSubState NewSubState)
	{
		__SetMotorSubState_Internal(NativePtr, NewSubState);
	}

	public void SetMotorRotateSpeed(FVector Axis, float SpeedRad)
	{
		__SetMotorRotateSpeed_Internal(NativePtr, Axis, SpeedRad);
	}

	public void SetMotorInput(FVector InputDirect, float FrontBraking = 0f, float BackBraking = 0f, FVector? AirRotateInput = null)
	{
		__SetMotorInput_Internal(NativePtr, InputDirect, FrontBraking, BackBraking, AirRotateInput ?? new FVector(0f, 0f, 0f));
	}

	public void SetMotionLockMask(bool enable, byte Mask)
	{
		__SetMotionLockMask_Internal(NativePtr, enable, Mask);
	}

	public void ResetMotorRailMoveData()
	{
		__ResetMotorRailMoveData_Internal(NativePtr);
	}

	public void ResetMotorcycle()
	{
		__ResetMotorcycle_Internal(NativePtr);
	}

	public void ResetBaseMovement()
	{
		__ResetBaseMovement_Internal(NativePtr);
	}

	public unsafe float MoveMotorcycle(FVector LocationDelta, FQuat QuatDelta, bool bSweep = true)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = QuatDelta;
		return __MoveMotorcycle_Internal(NativePtr, LocationDelta, in reference, bSweep);
	}

	public void MotorRemoveSubConfig(FName KeyName)
	{
		__MotorRemoveSubConfig_Internal(NativePtr, KeyName);
	}

	public void MotorRefreshSubConfig()
	{
		__MotorRefreshSubConfig_Internal(NativePtr);
	}

	public void MotorInitBaseConfig(UMotorcycleConfigs? BaseConfig)
	{
		__MotorInitBaseConfig_Internal(NativePtr, BaseConfig?.NativePtr ?? IntPtr.Zero);
	}

	public void MotorAddSubConfig(FName KeyName, int Priority, TArray<FName>? PropertyNames, UMotorcycleConfigs? SubConfig)
	{
		__MotorAddSubConfig_Internal(NativePtr, KeyName, Priority, (PropertyNames ?? new TArray<FName>()).NativePtr, SubConfig?.NativePtr ?? IntPtr.Zero);
	}

	public void KuroShipping_HandlePassiveImpact(UPrimitiveComponent? HitComponent, AActor? OtherActor, UPrimitiveComponent? OtherComp, FVector NormalImpulse, in FHitResult? Hit)
	{
		__KuroShipping_HandlePassiveImpact_Internal(NativePtr, HitComponent?.NativePtr ?? IntPtr.Zero, OtherActor?.NativePtr ?? IntPtr.Zero, OtherComp?.NativePtr ?? IntPtr.Zero, NormalImpulse, (Hit ?? new FHitResult()).NativePtr);
	}

	public void Kuro_SetGravityDirect(FVector InGravityDirect)
	{
		__Kuro_SetGravityDirect_Internal(NativePtr, InGravityDirect);
	}

	public FVector Kuro_GetGravityDirect()
	{
		return __Kuro_GetGravityDirect_Internal(NativePtr);
	}

	public FVector Kuro_GetGravity()
	{
		return __Kuro_GetGravity_Internal(NativePtr);
	}

	public unsafe bool IsValidTransform(FTransformDouble Trans, TArray<AActor>? IgnoreActors)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = Trans;
		return __IsValidTransform_Internal(NativePtr, in reference, (IgnoreActors ?? new TArray<AActor>()).NativePtr);
	}

	public void InitVehicleShapes()
	{
		__InitVehicleShapes_Internal(NativePtr);
	}

	public void IgnoreMoveFriction(float Duration)
	{
		__IgnoreMoveFriction_Internal(NativePtr, Duration);
	}

	public unsafe void GetRecordInfo(ref int CurrentIndex, ref int RecordLength)
	{
		fixed (int* ptr = &CurrentIndex)
		{
			void* ptr2 = ptr;
			fixed (int* ptr3 = &RecordLength)
			{
				void* ptr4 = ptr3;
				__GetRecordInfo_Internal(NativePtr, ref CurrentIndex, ref RecordLength);
			}
		}
	}

	public unsafe string GetRecordDataString(int Index)
	{
		return FString.ToStringAndDeleteNativePtr(__GetRecordDataString_Internal(NativePtr, Index));
	}

	public FVector GetMotorNormal()
	{
		return __GetMotorNormal_Internal(NativePtr);
	}

	public FVector GetMotorInputDirect()
	{
		return __GetMotorInputDirect_Internal(NativePtr);
	}

	public float GetMaxAcceleration()
	{
		return __GetMaxAcceleration_Internal(NativePtr);
	}

	public bool GetFrontMotorHitResult(ref FHitResult? OutHit)
	{
		return __GetFrontMotorHitResult_Internal(NativePtr, (OutHit ?? new FHitResult()).NativePtr);
	}

	public FVector GetCurrentMotorRearPulling()
	{
		return __GetCurrentMotorRearPulling_Internal(NativePtr);
	}

	public float GetCurrentMotorPower()
	{
		return __GetCurrentMotorPower_Internal(NativePtr);
	}

	public FVector GetCurrentMotorFrontPulling()
	{
		return __GetCurrentMotorFrontPulling_Internal(NativePtr);
	}

	public void GetBaseMovement(ref TArray<UPrimitiveComponent>? Out)
	{
		__GetBaseMovement_Internal(NativePtr, (Out ?? new TArray<UPrimitiveComponent>()).NativePtr);
	}

	public bool GetBackMotorHitResult(ref FHitResult? OutHit)
	{
		return __GetBackMotorHitResult_Internal(NativePtr, (OutHit ?? new FHitResult()).NativePtr);
	}

	public void EnableFixFlyMode(bool enable, EFixFlyModeType Type)
	{
		__EnableFixFlyMode_Internal(NativePtr, enable, Type);
	}

	public void ClearAllMotorRecord()
	{
		__ClearAllMotorRecord_Internal(NativePtr);
	}

	public float BackToRecordByTimeDelta(float DeltaTime)
	{
		return __BackToRecordByTimeDelta_Internal(NativePtr, DeltaTime);
	}

	public void BackToRecord(int Index)
	{
		__BackToRecord_Internal(NativePtr, Index);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateMotorRailMoveTransform_Internal(nint @this, float DeltaSeconds, in FTransformDouble TargetTransform, bool bApplyRootMotion, bool bSweep);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TryMotorcyclingOneStep_Internal(nint @this, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSimulatedMotorWheelInfos_Internal(nint @this, nint In);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRecordTimeLengthAndPeriod_Internal(nint @this, float InMaxTimeLength, float InPeriod);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMovementMode_Internal(nint @this, TEnumAsByte<EKuroVehicleMovementMode> NewMovementMode, byte NewCustomMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMotorSubState_Internal(nint @this, EMotorSubState NewSubState);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMotorRotateSpeed_Internal(nint @this, FVector Axis, float SpeedRad);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMotorInput_Internal(nint @this, FVector InputDirect, float FrontBraking, float BackBraking, FVector AirRotateInput);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMotionLockMask_Internal(nint @this, bool enable, byte Mask);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetMotorRailMoveData_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetMotorcycle_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetBaseMovement_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __MoveMotorcycle_Internal(nint @this, FVector LocationDelta, in FQuat QuatDelta, bool bSweep);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MotorRemoveSubConfig_Internal(nint @this, FName KeyName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MotorRefreshSubConfig_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MotorInitBaseConfig_Internal(nint @this, nint BaseConfig);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MotorAddSubConfig_Internal(nint @this, FName KeyName, int Priority, nint PropertyNames, nint SubConfig);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KuroShipping_HandlePassiveImpact_Internal(nint @this, nint HitComponent, nint OtherActor, nint OtherComp, FVector NormalImpulse, nint Hit);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Kuro_SetGravityDirect_Internal(nint @this, FVector InGravityDirect);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __Kuro_GetGravityDirect_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __Kuro_GetGravity_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsValidTransform_Internal(nint @this, in FTransformDouble Trans, nint IgnoreActors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitVehicleShapes_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __IgnoreMoveFriction_Internal(nint @this, float Duration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetRecordInfo_Internal(nint @this, ref int CurrentIndex, ref int RecordLength);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetRecordDataString_Internal(nint @this, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetMotorNormal_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetMotorInputDirect_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetMaxAcceleration_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetFrontMotorHitResult_Internal(nint @this, nint OutHit);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetCurrentMotorRearPulling_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetCurrentMotorPower_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetCurrentMotorFrontPulling_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetBaseMovement_Internal(nint @this, nint Out);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetBackMotorHitResult_Internal(nint @this, nint OutHit);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EnableFixFlyMode_Internal(nint @this, bool enable, EFixFlyModeType Type);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearAllMotorRecord_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __BackToRecordByTimeDelta_Internal(nint @this, float DeltaTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BackToRecord_Internal(nint @this, int Index);

	static UKuroVehicleMovementComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroVehicle.KuroVehicleMovementComponent");
	}

	protected UKuroVehicleMovementComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
