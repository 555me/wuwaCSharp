using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/BP_ABPLogicParams.BP_ABPLogicParams_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_ABPLogicParams_C : UObject, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/BP_ABPLogicParams.BP_ABPLogicParams_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AcceptedNewBeHitRef;

	internal static int __PropertyOffset_BeHitAnimRef;

	internal static int __PropertyOffset_EnterFkRef;

	internal static int __PropertyOffset_DoubleHitInAirRef;

	internal static int __PropertyOffset_BeHitDirectRef;

	internal static int __PropertyOffset_BeHitLocationRef;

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

	internal static int __PropertyOffset_IsFallingIntoWaterRef;

	internal static int __PropertyOffset_GroundedTimeRef;

	internal static int __PropertyOffset_HasMoveInputRef;

	internal static int __PropertyOffset_ClimbInfoRef;

	internal static int __PropertyOffset_ClimbStateRef;

	internal static int __PropertyOffset_ClimbRadiusRef;

	internal static int __PropertyOffset_InputRotatorRef;

	internal static int __PropertyOffset_ClimbOnWallAngleRef;

	internal static int __PropertyOffset_SprintSwimOffsetRef;

	internal static int __PropertyOffset_SprintSwimOffsetLerpSpeedRef;

	internal static int __PropertyOffset_SlideForwardRef;

	internal static int __PropertyOffset_SlideSwitchThisFrameRef;

	internal static int __PropertyOffset_SlideStandModeRef;

	internal static int __PropertyOffset_JumpUpRateRef;

	internal static int __PropertyOffset_LookAtRef;

	internal static int __PropertyOffset_EnableBlendSpaceLookAtRef;

	internal static int __PropertyOffset_IsDriver;

	internal static int __PropertyOffset_IsOnVehicle;

	internal static int __PropertyOffset_LeftHandIKTargetCS;

	private FIKTarget? _LeftHandIKTargetCS;

	internal static int __PropertyOffset_RightHandIKTargetCS;

	private FIKTarget? _RightHandIKTargetCS;

	internal static int __PropertyOffset_StateLowerBlend;

	internal static int __PropertyOffset_StateLeftArmBlend;

	internal static int __PropertyOffset_StateRightArmBlend;

	internal static int __PropertyOffset_IsHoldingHands;

	internal static int __PropertyOffset_IsBeHoldingHands;

	internal static int __PropertyOffset_IsHoldingHandsReachable;

	internal static int __PropertyOffset_IsAcceptingInvitation;

	internal static int __PropertyOffset_DisableBlinkRef;

	internal static int __PropertyOffset_IsOnVehicleWithOther;

	internal static int __PropertyOffset_VehicleType;

	internal static int __PropertyOffset_IgnoreMontageBlinkCurve;

	internal static int __PropertyOffset_IsRegionMoveModeRef;

	internal static int __PropertyOffset_DisableHumanIkRef;

	internal static int __PropertyOffset_TurnYawRateRef;

	internal static int __PropertyOffset_EnableAdditiveTurnRef;

	internal static int __PropertyOffset_ExtraFaceBSRotator;

	public unsafe bool AcceptedNewBeHitRef
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AcceptedNewBeHitRef);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AcceptedNewBeHitRef) = value;
		}
	}

	public unsafe TEnumAsByte<EHitAnim> BeHitAnimRef
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EHitAnim>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BeHitAnimRef));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BeHitAnimRef), value);
		}
	}

	public unsafe bool EnterFkRef
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnterFkRef);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnterFkRef) = value;
		}
	}

	public unsafe bool DoubleHitInAirRef
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DoubleHitInAirRef);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DoubleHitInAirRef) = value;
		}
	}

	public unsafe FVector BeHitDirectRef
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BeHitDirectRef));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BeHitDirectRef), value);
		}
	}

	public unsafe FVector BeHitLocationRef
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BeHitLocationRef));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BeHitLocationRef), value);
		}
	}

	public unsafe TEnumAsByte<ECharState> CharMoveStateRef
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECharState>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharMoveStateRef));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharMoveStateRef), value);
		}
	}

	public unsafe TEnumAsByte<ECharParentMoveState> CharPositionStateRef
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECharParentMoveState>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharPositionStateRef));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharPositionStateRef), value);
		}
	}

	public unsafe TEnumAsByte<ECharViewDirectionState> CharCameraStateRef
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECharViewDirectionState>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharCameraStateRef));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharCameraStateRef), value);
		}
	}

	public unsafe float BattleIdleTimeRef
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BattleIdleTimeRef);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BattleIdleTimeRef) = value;
		}
	}

	public unsafe float DegMovementSlopeRef
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DegMovementSlopeRef);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DegMovementSlopeRef) = value;
		}
	}

	public unsafe FVector SightDirectRef
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightDirectRef));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightDirectRef), value);
		}
	}

	public unsafe bool RagQuitStateRef
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RagQuitStateRef);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RagQuitStateRef) = value;
		}
	}

	public unsafe bool IsJumpRef
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsJumpRef);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsJumpRef) = value;
		}
	}

	public unsafe FVector AccelerationRef
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AccelerationRef));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AccelerationRef), value);
		}
	}

	public unsafe bool IsMovingRef
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsMovingRef);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsMovingRef) = value;
		}
	}

	public unsafe float SpeedRef
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpeedRef);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpeedRef) = value;
		}
	}

	public unsafe FVector InputDirectRef
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputDirectRef));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputDirectRef), value);
		}
	}

	public unsafe bool IsFallingIntoWaterRef
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFallingIntoWaterRef);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFallingIntoWaterRef) = value;
		}
	}

	public unsafe float GroundedTimeRef
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroundedTimeRef);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroundedTimeRef) = value;
		}
	}

	public unsafe bool HasMoveInputRef
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HasMoveInputRef);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HasMoveInputRef) = value;
		}
	}

	public unsafe SClimbInfo ClimbInfoRef
	{
		get
		{
			return Unsafe.Read<SClimbInfo>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ClimbInfoRef));
		}
		set
		{
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ClimbInfoRef), value);
		}
	}

	public unsafe SClimbState ClimbStateRef
	{
		get
		{
			return Unsafe.Read<SClimbState>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ClimbStateRef));
		}
		set
		{
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ClimbStateRef), value);
		}
	}

	public unsafe float ClimbRadiusRef
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ClimbRadiusRef);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ClimbRadiusRef) = value;
		}
	}

	public unsafe FRotator InputRotatorRef
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputRotatorRef));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputRotatorRef), value);
		}
	}

	public unsafe float ClimbOnWallAngleRef
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ClimbOnWallAngleRef);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ClimbOnWallAngleRef) = value;
		}
	}

	public unsafe float SprintSwimOffsetRef
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SprintSwimOffsetRef);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SprintSwimOffsetRef) = value;
		}
	}

	public unsafe float SprintSwimOffsetLerpSpeedRef
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SprintSwimOffsetLerpSpeedRef);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SprintSwimOffsetLerpSpeedRef) = value;
		}
	}

	public unsafe FVector SlideForwardRef
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SlideForwardRef));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SlideForwardRef), value);
		}
	}

	public unsafe bool SlideSwitchThisFrameRef
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SlideSwitchThisFrameRef);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SlideSwitchThisFrameRef) = value;
		}
	}

	public unsafe bool SlideStandModeRef
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SlideStandModeRef);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SlideStandModeRef) = value;
		}
	}

	public unsafe float JumpUpRateRef
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_JumpUpRateRef);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_JumpUpRateRef) = value;
		}
	}

	public unsafe FVector2D LookAtRef
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LookAtRef));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LookAtRef), value);
		}
	}

	public unsafe bool EnableBlendSpaceLookAtRef
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableBlendSpaceLookAtRef);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableBlendSpaceLookAtRef) = value;
		}
	}

	public unsafe bool IsDriver
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsDriver);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsDriver) = value;
		}
	}

	public unsafe bool IsOnVehicle
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsOnVehicle);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsOnVehicle) = value;
		}
	}

	public FIKTarget LeftHandIKTargetCS
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FIKTarget obj = _LeftHandIKTargetCS;
			if (obj == null)
			{
				FIKTarget val = new FIKTarget(((UnrealObject)this).NativePtr + __PropertyOffset_LeftHandIKTargetCS, (UnrealObject)(object)this);
				FIKTarget val2 = val;
				_LeftHandIKTargetCS = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FIKTarget.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_LeftHandIKTargetCS, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FIKTarget RightHandIKTargetCS
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FIKTarget obj = _RightHandIKTargetCS;
			if (obj == null)
			{
				FIKTarget val = new FIKTarget(((UnrealObject)this).NativePtr + __PropertyOffset_RightHandIKTargetCS, (UnrealObject)(object)this);
				FIKTarget val2 = val;
				_RightHandIKTargetCS = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FIKTarget.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_RightHandIKTargetCS, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool StateLowerBlend
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_StateLowerBlend);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_StateLowerBlend) = value;
		}
	}

	public unsafe bool StateLeftArmBlend
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_StateLeftArmBlend);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_StateLeftArmBlend) = value;
		}
	}

	public unsafe bool StateRightArmBlend
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_StateRightArmBlend);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_StateRightArmBlend) = value;
		}
	}

	public unsafe bool IsHoldingHands
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHoldingHands);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHoldingHands) = value;
		}
	}

	public unsafe bool IsBeHoldingHands
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsBeHoldingHands);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsBeHoldingHands) = value;
		}
	}

	public unsafe bool IsHoldingHandsReachable
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHoldingHandsReachable);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHoldingHandsReachable) = value;
		}
	}

	public unsafe bool IsAcceptingInvitation
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAcceptingInvitation);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAcceptingInvitation) = value;
		}
	}

	public unsafe bool DisableBlinkRef
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisableBlinkRef);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisableBlinkRef) = value;
		}
	}

	public unsafe bool IsOnVehicleWithOther
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsOnVehicleWithOther);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsOnVehicleWithOther) = value;
		}
	}

	public unsafe int VehicleType
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleType);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleType) = value;
		}
	}

	public unsafe bool IgnoreMontageBlinkCurve
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreMontageBlinkCurve);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreMontageBlinkCurve) = value;
		}
	}

	public unsafe bool IsRegionMoveModeRef
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsRegionMoveModeRef);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsRegionMoveModeRef) = value;
		}
	}

	public unsafe bool DisableHumanIkRef
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisableHumanIkRef);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisableHumanIkRef) = value;
		}
	}

	public unsafe float TurnYawRateRef
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TurnYawRateRef);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TurnYawRateRef) = value;
		}
	}

	public unsafe bool EnableAdditiveTurnRef
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableAdditiveTurnRef);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableAdditiveTurnRef) = value;
		}
	}

	public unsafe FRotator ExtraFaceBSRotator
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExtraFaceBSRotator));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExtraFaceBSRotator), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/BaseCharacter/BP_ABPLogicParams.BP_ABPLogicParams_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_ABPLogicParams_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_ABPLogicParams_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_ABPLogicParams_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
