#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.AbpLogicParams")]
[UnrealStructLayout(608, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 608)]
public class UAbpLogicParams : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAnim.AbpLogicParams";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AcceptedNewBeHitRef;

	internal static int __PropertyOffset_BeHitAnimRef;

	internal static int __PropertyOffset_EnterFkRef;

	internal static int __PropertyOffset_DoubleHitInAirRef;

	internal static int __PropertyOffset_BeHitDirectRef;

	internal static int __PropertyOffset_BeHitLocationRef;

	internal static int __PropertyOffset_BeHitSocketNameRef;

	internal static int __PropertyOffset_BeHitBoneRef;

	internal static int __PropertyOffset_HitInfo;

	private FBoneFeedbackAnimHitInfo? _HitInfo;

	internal static int __PropertyOffset_CharMoveStateRef;

	internal static int __PropertyOffset_CharPositionStateRef;

	internal static int __PropertyOffset_CharCameraStateRef;

	internal static int __PropertyOffset_BattleIdleTimeRef;

	internal static int __PropertyOffset_DegMovementSlopeRef;

	internal static int __PropertyOffset_SightDirectRef;

	internal static int __PropertyOffset_RagQuitStateRef;

	internal static int __PropertyOffset_IsJumpRef;

	internal static int __PropertyOffset_AccelerationRef;

	internal static int __PropertyOffset_IsMovingRef;

	internal static int __PropertyOffset_SpeedRef;

	internal static int __PropertyOffset_InputDirectRef;

	internal static int __PropertyOffset_InputRotatorRef;

	internal static int __PropertyOffset_bUpdateInputRotatorRef;

	internal static int __PropertyOffset_IsFallingIntoWaterRef;

	internal static int __PropertyOffset_GroundedTimeRef;

	internal static int __PropertyOffset_HasMoveInputRef;

	internal static int __PropertyOffset_ClimbInfoRef;

	private FClimbInfoStruct? _ClimbInfoRef;

	internal static int __PropertyOffset_ClimbStateRef;

	private FClimbStateStruct? _ClimbStateRef;

	internal static int __PropertyOffset_ClimbOnWallAngleRef;

	internal static int __PropertyOffset_SprintSwimOffsetRef;

	internal static int __PropertyOffset_SprintSwimOffsetLerpSpeedRef;

	internal static int __PropertyOffset_SlideForwardRef;

	internal static int __PropertyOffset_SlideSwitchThisFrameRef;

	internal static int __PropertyOffset_SlideStandModeRef;

	internal static int __PropertyOffset_JumpUpRateRef;

	internal static int __PropertyOffset_ForceExitStateStopRef;

	internal static int __PropertyOffset_ExtraFaceBSRotatorRef;

	internal static int __PropertyOffset_SkillTarget;

	internal static int __PropertyOffset_HateTarget;

	internal static int __PropertyOffset_LastActiveSkillTime;

	internal static int __PropertyOffset_SitDownDirect;

	internal static int __PropertyOffset_StandUpDirect;

	internal static int __PropertyOffset_bSitDown;

	internal static int __PropertyOffset_SitDownType;

	internal static int __PropertyOffset_IsDriver;

	internal static int __PropertyOffset_IsOnVehicle;

	internal static int __PropertyOffset_IsOnVehicleWithOther;

	internal static int __PropertyOffset_IsLeavingVehicle;

	internal static int __PropertyOffset_VehicleType;

	internal static int __PropertyOffset_IsVehicleImpact;

	internal static int __PropertyOffset_VehicleCollisionAngle;

	internal static int __PropertyOffset_VehicleCollisionStrength;

	internal static int __PropertyOffset_YawInPassengerCoordinate;

	internal static int __PropertyOffset_VehicleVelocity;

	internal static int __PropertyOffset_bIsInPerformingPlot;

	internal static int __PropertyOffset_bIsInSequence;

	internal static int __PropertyOffset_bIsInSplineMove;

	internal static int __PropertyOffset_bIsInUiCamera;

	internal static int __PropertyOffset_LeftHandIKTargetCS;

	private FIKTarget? _LeftHandIKTargetCS;

	internal static int __PropertyOffset_RightHandIKTargetCS;

	private FIKTarget? _RightHandIKTargetCS;

	internal static int __PropertyOffset_bDisableBlink;

	internal static int __PropertyOffset_bIgnoreMontageBlinkCurve;

	internal static int __PropertyOffset_bSwingState;

	internal static int __PropertyOffset_SwingStateType;

	internal static int __PropertyOffset_FloatingLocalDirectionRef;

	internal static int __PropertyOffset_FloatingMoveMixRef;

	internal static int __PropertyOffset_HookTargetLocation;

	internal static int __PropertyOffset_bIsRailSlideMove;

	internal static int __PropertyOffset_RailSlideAnimType;

	internal static int __PropertyOffset_bIsAirRailSlideMove;

	internal static int __PropertyOffset_RailSlideJumpType;

	internal static int __PropertyOffset_bUseLandAnimation;

	internal static int __PropertyOffset_bInAssistedWalking;

	internal static int __PropertyOffset_bHelpedAssistedWalk;

	internal static int __PropertyOffset_bSkipEnterAssistedWalkAnim;

	internal static int __PropertyOffset_AssistedWalkAnimRate;

	internal static int __PropertyOffset_QuadrupedFrontTurnAngle;

	internal static int __PropertyOffset_QuadrupedSmoothedTurnAngle;

	internal static int __PropertyOffset_QuadrupedRawTurnAngleNormalized;

	internal static int __PropertyOffset_QuadrupedTurnStartAngle;

	internal static int __PropertyOffset_QuadrupedLeanAlpha;

	internal static int __PropertyOffset_SelfiePhotoArmAngle;

	public unsafe bool AcceptedNewBeHitRef
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_AcceptedNewBeHitRef);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_AcceptedNewBeHitRef) = value;
		}
	}

	public unsafe int BeHitAnimRef
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_BeHitAnimRef);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_BeHitAnimRef) = value;
		}
	}

	public unsafe bool EnterFkRef
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_EnterFkRef);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_EnterFkRef) = value;
		}
	}

	public unsafe bool DoubleHitInAirRef
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_DoubleHitInAirRef);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_DoubleHitInAirRef) = value;
		}
	}

	public unsafe FVector BeHitDirectRef
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_BeHitDirectRef);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_BeHitDirectRef) = value;
		}
	}

	public unsafe FVector BeHitLocationRef
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_BeHitLocationRef);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_BeHitLocationRef) = value;
		}
	}

	public unsafe FName BeHitSocketNameRef
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_BeHitSocketNameRef);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_BeHitSocketNameRef) = value;
		}
	}

	public unsafe FName BeHitBoneRef
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_BeHitBoneRef);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_BeHitBoneRef) = value;
		}
	}

	public FBoneFeedbackAnimHitInfo HitInfo
	{
		get
		{
			FastCheckIsValid();
			return _HitInfo ?? (_HitInfo = new FBoneFeedbackAnimHitInfo(NativePtr + __PropertyOffset_HitInfo, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FBoneFeedbackAnimHitInfo.StaticStruct(), NativePtr + __PropertyOffset_HitInfo, value.NativePtr);
		}
	}

	public unsafe ECharMoveStateType CharMoveStateRef
	{
		get
		{
			return *(ECharMoveStateType*)(NativePtr + __PropertyOffset_CharMoveStateRef);
		}
		set
		{
			*(ECharMoveStateType*)(NativePtr + __PropertyOffset_CharMoveStateRef) = value;
		}
	}

	public unsafe ECharPositionStateType CharPositionStateRef
	{
		get
		{
			return *(ECharPositionStateType*)(NativePtr + __PropertyOffset_CharPositionStateRef);
		}
		set
		{
			*(ECharPositionStateType*)(NativePtr + __PropertyOffset_CharPositionStateRef) = value;
		}
	}

	public unsafe ECharViewDirectionStateType CharCameraStateRef
	{
		get
		{
			return *(ECharViewDirectionStateType*)(NativePtr + __PropertyOffset_CharCameraStateRef);
		}
		set
		{
			*(ECharViewDirectionStateType*)(NativePtr + __PropertyOffset_CharCameraStateRef) = value;
		}
	}

	public unsafe float BattleIdleTimeRef
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BattleIdleTimeRef);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BattleIdleTimeRef) = value;
		}
	}

	public unsafe float DegMovementSlopeRef
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DegMovementSlopeRef);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DegMovementSlopeRef) = value;
		}
	}

	public unsafe FVector SightDirectRef
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_SightDirectRef);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_SightDirectRef) = value;
		}
	}

	public unsafe bool RagQuitStateRef
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_RagQuitStateRef);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_RagQuitStateRef) = value;
		}
	}

	public unsafe bool IsJumpRef
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsJumpRef);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsJumpRef) = value;
		}
	}

	public unsafe FVector AccelerationRef
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_AccelerationRef);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_AccelerationRef) = value;
		}
	}

	public unsafe bool IsMovingRef
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsMovingRef);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsMovingRef) = value;
		}
	}

	public unsafe float SpeedRef
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpeedRef);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpeedRef) = value;
		}
	}

	public unsafe FVector InputDirectRef
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_InputDirectRef);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_InputDirectRef) = value;
		}
	}

	public unsafe FRotator InputRotatorRef
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_InputRotatorRef);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_InputRotatorRef) = value;
		}
	}

	public unsafe bool bUpdateInputRotatorRef
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUpdateInputRotatorRef);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUpdateInputRotatorRef) = value;
		}
	}

	public unsafe bool IsFallingIntoWaterRef
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsFallingIntoWaterRef);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsFallingIntoWaterRef) = value;
		}
	}

	public unsafe float GroundedTimeRef
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GroundedTimeRef);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GroundedTimeRef) = value;
		}
	}

	public unsafe bool HasMoveInputRef
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_HasMoveInputRef);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_HasMoveInputRef) = value;
		}
	}

	public FClimbInfoStruct ClimbInfoRef
	{
		get
		{
			FastCheckIsValid();
			return _ClimbInfoRef ?? (_ClimbInfoRef = new FClimbInfoStruct(NativePtr + __PropertyOffset_ClimbInfoRef, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FClimbInfoStruct.StaticStruct(), NativePtr + __PropertyOffset_ClimbInfoRef, value.NativePtr);
		}
	}

	public FClimbStateStruct ClimbStateRef
	{
		get
		{
			FastCheckIsValid();
			return _ClimbStateRef ?? (_ClimbStateRef = new FClimbStateStruct(NativePtr + __PropertyOffset_ClimbStateRef, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FClimbStateStruct.StaticStruct(), NativePtr + __PropertyOffset_ClimbStateRef, value.NativePtr);
		}
	}

	public unsafe float ClimbOnWallAngleRef
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ClimbOnWallAngleRef);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ClimbOnWallAngleRef) = value;
		}
	}

	public unsafe float SprintSwimOffsetRef
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SprintSwimOffsetRef);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SprintSwimOffsetRef) = value;
		}
	}

	public unsafe float SprintSwimOffsetLerpSpeedRef
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SprintSwimOffsetLerpSpeedRef);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SprintSwimOffsetLerpSpeedRef) = value;
		}
	}

	public unsafe FVector SlideForwardRef
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_SlideForwardRef);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_SlideForwardRef) = value;
		}
	}

	public unsafe bool SlideSwitchThisFrameRef
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_SlideSwitchThisFrameRef);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_SlideSwitchThisFrameRef) = value;
		}
	}

	public unsafe bool SlideStandModeRef
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_SlideStandModeRef);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_SlideStandModeRef) = value;
		}
	}

	public unsafe float JumpUpRateRef
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_JumpUpRateRef);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_JumpUpRateRef) = value;
		}
	}

	public unsafe bool ForceExitStateStopRef
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ForceExitStateStopRef);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ForceExitStateStopRef) = value;
		}
	}

	public unsafe FRotator ExtraFaceBSRotatorRef
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_ExtraFaceBSRotatorRef);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_ExtraFaceBSRotatorRef) = value;
		}
	}

	public unsafe AActor? SkillTarget
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_SkillTarget));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SkillTarget), value);
		}
	}

	public unsafe AActor? HateTarget
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_HateTarget));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_HateTarget), value);
		}
	}

	public unsafe float LastActiveSkillTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LastActiveSkillTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LastActiveSkillTime) = value;
		}
	}

	public unsafe int SitDownDirect
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SitDownDirect);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SitDownDirect) = value;
		}
	}

	public unsafe int StandUpDirect
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StandUpDirect);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StandUpDirect) = value;
		}
	}

	public unsafe bool bSitDown
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSitDown);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSitDown) = value;
		}
	}

	public unsafe int SitDownType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SitDownType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SitDownType) = value;
		}
	}

	public unsafe bool IsDriver
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsDriver);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsDriver) = value;
		}
	}

	public unsafe bool IsOnVehicle
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsOnVehicle);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsOnVehicle) = value;
		}
	}

	public unsafe bool IsOnVehicleWithOther
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsOnVehicleWithOther);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsOnVehicleWithOther) = value;
		}
	}

	public unsafe bool IsLeavingVehicle
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsLeavingVehicle);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsLeavingVehicle) = value;
		}
	}

	public unsafe int VehicleType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_VehicleType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_VehicleType) = value;
		}
	}

	public unsafe bool IsVehicleImpact
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsVehicleImpact);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsVehicleImpact) = value;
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

	public unsafe float YawInPassengerCoordinate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_YawInPassengerCoordinate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_YawInPassengerCoordinate) = value;
		}
	}

	public unsafe FVector VehicleVelocity
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_VehicleVelocity);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_VehicleVelocity) = value;
		}
	}

	public unsafe bool bIsInPerformingPlot
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsInPerformingPlot);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsInPerformingPlot) = value;
		}
	}

	public unsafe bool bIsInSequence
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsInSequence);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsInSequence) = value;
		}
	}

	public unsafe bool bIsInSplineMove
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsInSplineMove);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsInSplineMove) = value;
		}
	}

	public unsafe bool bIsInUiCamera
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsInUiCamera);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsInUiCamera) = value;
		}
	}

	public FIKTarget LeftHandIKTargetCS
	{
		get
		{
			FastCheckIsValid();
			return _LeftHandIKTargetCS ?? (_LeftHandIKTargetCS = new FIKTarget(NativePtr + __PropertyOffset_LeftHandIKTargetCS, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FIKTarget.StaticStruct(), NativePtr + __PropertyOffset_LeftHandIKTargetCS, value.NativePtr);
		}
	}

	public FIKTarget RightHandIKTargetCS
	{
		get
		{
			FastCheckIsValid();
			return _RightHandIKTargetCS ?? (_RightHandIKTargetCS = new FIKTarget(NativePtr + __PropertyOffset_RightHandIKTargetCS, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FIKTarget.StaticStruct(), NativePtr + __PropertyOffset_RightHandIKTargetCS, value.NativePtr);
		}
	}

	public unsafe bool bDisableBlink
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDisableBlink);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDisableBlink) = value;
		}
	}

	public unsafe bool bIgnoreMontageBlinkCurve
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIgnoreMontageBlinkCurve);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIgnoreMontageBlinkCurve) = value;
		}
	}

	public unsafe bool bSwingState
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSwingState);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSwingState) = value;
		}
	}

	public unsafe ESwingStateType SwingStateType
	{
		get
		{
			return *(ESwingStateType*)(NativePtr + __PropertyOffset_SwingStateType);
		}
		set
		{
			*(ESwingStateType*)(NativePtr + __PropertyOffset_SwingStateType) = value;
		}
	}

	public unsafe FVector FloatingLocalDirectionRef
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_FloatingLocalDirectionRef);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_FloatingLocalDirectionRef) = value;
		}
	}

	public unsafe float FloatingMoveMixRef
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FloatingMoveMixRef);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FloatingMoveMixRef) = value;
		}
	}

	public unsafe FVector HookTargetLocation
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_HookTargetLocation);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_HookTargetLocation) = value;
		}
	}

	public unsafe bool bIsRailSlideMove
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsRailSlideMove);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsRailSlideMove) = value;
		}
	}

	public unsafe ERailSlideAnimType RailSlideAnimType
	{
		get
		{
			return *(ERailSlideAnimType*)(NativePtr + __PropertyOffset_RailSlideAnimType);
		}
		set
		{
			*(ERailSlideAnimType*)(NativePtr + __PropertyOffset_RailSlideAnimType) = value;
		}
	}

	public unsafe bool bIsAirRailSlideMove
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsAirRailSlideMove);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsAirRailSlideMove) = value;
		}
	}

	public unsafe ERailSlideJumpType RailSlideJumpType
	{
		get
		{
			return *(ERailSlideJumpType*)(NativePtr + __PropertyOffset_RailSlideJumpType);
		}
		set
		{
			*(ERailSlideJumpType*)(NativePtr + __PropertyOffset_RailSlideJumpType) = value;
		}
	}

	public unsafe bool bUseLandAnimation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseLandAnimation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseLandAnimation) = value;
		}
	}

	public unsafe bool bInAssistedWalking
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bInAssistedWalking);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bInAssistedWalking) = value;
		}
	}

	public unsafe bool bHelpedAssistedWalk
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bHelpedAssistedWalk);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bHelpedAssistedWalk) = value;
		}
	}

	public unsafe bool bSkipEnterAssistedWalkAnim
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSkipEnterAssistedWalkAnim);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSkipEnterAssistedWalkAnim) = value;
		}
	}

	public unsafe float AssistedWalkAnimRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AssistedWalkAnimRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AssistedWalkAnimRate) = value;
		}
	}

	public unsafe float QuadrupedFrontTurnAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_QuadrupedFrontTurnAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_QuadrupedFrontTurnAngle) = value;
		}
	}

	public unsafe float QuadrupedSmoothedTurnAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_QuadrupedSmoothedTurnAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_QuadrupedSmoothedTurnAngle) = value;
		}
	}

	public unsafe float QuadrupedRawTurnAngleNormalized
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_QuadrupedRawTurnAngleNormalized);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_QuadrupedRawTurnAngleNormalized) = value;
		}
	}

	public unsafe float QuadrupedTurnStartAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_QuadrupedTurnStartAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_QuadrupedTurnStartAngle) = value;
		}
	}

	public unsafe float QuadrupedLeanAlpha
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_QuadrupedLeanAlpha);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_QuadrupedLeanAlpha) = value;
		}
	}

	public unsafe float SelfiePhotoArmAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SelfiePhotoArmAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SelfiePhotoArmAngle) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAbpLogicParams()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAbpLogicParams(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UAbpLogicParams()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAnim.AbpLogicParams");
	}

	protected UAbpLogicParams(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
