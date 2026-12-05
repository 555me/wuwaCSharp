using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRhythmGame.KuroRhythmGameShipController")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 144)]
public class UKuroRhythmGameShipController : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __StartTrackSwitch_FunctionParams
	{
		[FieldOffset(0)]
		public float TargetLateralOffset;

		[FieldOffset(4)]
		public float SwitchDuration;

		[FieldOffset(8)]
		public bool bInterrupt;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __StartJump_FunctionParams
	{
		[FieldOffset(0)]
		public float JumpDurationMs;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsTrackSwitching_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsMoving_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __Initialize_FunctionParams
	{
		[FieldOffset(0)]
		public nint InShipActor;

		[FieldOffset(8)]
		public nint InSpline;

		[FieldOffset(16)]
		public nint InGameManager;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetSplineLength_FunctionParams
	{
		[FieldOffset(0)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __GetShipUpVector_FunctionParams
	{
		[FieldOffset(0)]
		public FVector __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __GetShipRotation_FunctionParams
	{
		[FieldOffset(0)]
		public FRotator __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __GetShipRightVector_FunctionParams
	{
		[FieldOffset(0)]
		public FVector __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __GetShipPosition_FunctionParams
	{
		[FieldOffset(0)]
		public FVector __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __GetShipForwardVector_FunctionParams
	{
		[FieldOffset(0)]
		public FVector __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetMovementSpeed_FunctionParams
	{
		[FieldOffset(0)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetCurrentSplineDistance_FunctionParams
	{
		[FieldOffset(0)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetCurrentHorizontalRotation_FunctionParams
	{
		[FieldOffset(0)]
		public float __Result;
	}

	public new const string __ObjectPath = "/Script/KuroRhythmGame.KuroRhythmGameShipController";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ShipActor;

	internal static int __PropertyOffset_Spline;

	internal static int __PropertyOffset_GameManager;

	internal static int __PropertyOffset_MovementSpeed;

	internal static int __PropertyOffset_TargetMovementSpeed;

	internal static int __PropertyOffset_SpeedAcceleration;

	internal static int __PropertyOffset_CurrentSplineDistance;

	internal static int __PropertyOffset_bIsMoving;

	internal static int __PropertyOffset_LastGameplayTime;

	internal static int __PropertyOffset_bMovingTowardsEnd;

	internal static int __PropertyOffset_SplineLength;

	internal static int __PropertyOffset_bIsSwitchingTrack;

	internal static int __PropertyOffset_TrackSwitchTargetOffset;

	internal static int __PropertyOffset_TrackSwitchDuration;

	internal static int __PropertyOffset_TrackSwitchElapsedTime;

	internal static int __PropertyOffset_TrackSwitchStartOffset;

	internal static int __PropertyOffset_CurrentLateralOffset;

	private static nint __StopMovement_NativeFunctionPtr;

	private static nint __StartTrackSwitch_NativeFunctionPtr;

	private static nint __StartMovement_NativeFunctionPtr;

	private static nint __StartJump_NativeFunctionPtr;

	private static nint __ResumeMovement_NativeFunctionPtr;

	private static nint __ResetToStart_NativeFunctionPtr;

	private static nint __PauseMovement_NativeFunctionPtr;

	private static nint __IsTrackSwitching_NativeFunctionPtr;

	private static nint __IsMoving_NativeFunctionPtr;

	private static nint __Initialize_NativeFunctionPtr;

	private static nint __GetSplineLength_NativeFunctionPtr;

	private static nint __GetShipUpVector_NativeFunctionPtr;

	private static nint __GetShipRotation_NativeFunctionPtr;

	private static nint __GetShipRightVector_NativeFunctionPtr;

	private static nint __GetShipPosition_NativeFunctionPtr;

	private static nint __GetShipForwardVector_NativeFunctionPtr;

	private static nint __GetMovementSpeed_NativeFunctionPtr;

	private static nint __GetCurrentSplineDistance_NativeFunctionPtr;

	private static nint __GetCurrentHorizontalRotation_NativeFunctionPtr;

	public unsafe AActor? ShipActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_ShipActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ShipActor), value);
		}
	}

	public unsafe USplineComponent? Spline
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USplineComponent>((void**)(NativePtr + __PropertyOffset_Spline));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Spline), value);
		}
	}

	public unsafe UKuroRhythmGameManager? GameManager
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroRhythmGameManager>((void**)(NativePtr + __PropertyOffset_GameManager));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_GameManager), value);
		}
	}

	public unsafe float MovementSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MovementSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MovementSpeed) = value;
		}
	}

	public unsafe float TargetMovementSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TargetMovementSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TargetMovementSpeed) = value;
		}
	}

	public unsafe float SpeedAcceleration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpeedAcceleration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpeedAcceleration) = value;
		}
	}

	public unsafe float CurrentSplineDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CurrentSplineDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CurrentSplineDistance) = value;
		}
	}

	public unsafe bool bIsMoving
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsMoving);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsMoving) = value;
		}
	}

	public unsafe float LastGameplayTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LastGameplayTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LastGameplayTime) = value;
		}
	}

	public unsafe bool bMovingTowardsEnd
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bMovingTowardsEnd);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bMovingTowardsEnd) = value;
		}
	}

	public unsafe float SplineLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SplineLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SplineLength) = value;
		}
	}

	public unsafe bool bIsSwitchingTrack
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsSwitchingTrack);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsSwitchingTrack) = value;
		}
	}

	public unsafe float TrackSwitchTargetOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TrackSwitchTargetOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TrackSwitchTargetOffset) = value;
		}
	}

	public unsafe float TrackSwitchDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TrackSwitchDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TrackSwitchDuration) = value;
		}
	}

	public unsafe float TrackSwitchElapsedTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TrackSwitchElapsedTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TrackSwitchElapsedTime) = value;
		}
	}

	public unsafe float TrackSwitchStartOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TrackSwitchStartOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TrackSwitchStartOffset) = value;
		}
	}

	public unsafe float CurrentLateralOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CurrentLateralOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CurrentLateralOffset) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroRhythmGameShipController()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroRhythmGameShipController(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe void StopMovement()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __StopMovement_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void StartTrackSwitch(float TargetLateralOffset, float SwitchDuration = 0.3f, bool bInterrupt = false)
	{
		__StartTrackSwitch_FunctionParams* ptr = (__StartTrackSwitch_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__StartTrackSwitch_NativeFunctionPtr, ptr);
		ptr->TargetLateralOffset = TargetLateralOffset;
		ptr->SwitchDuration = SwitchDuration;
		ptr->bInterrupt = bInterrupt;
		UnrealReflectionUtils.CallUFunction(NativePtr, __StartTrackSwitch_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void StartMovement()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __StartMovement_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void StartJump(float JumpDurationMs)
	{
		__StartJump_FunctionParams* ptr = (__StartJump_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__StartJump_NativeFunctionPtr, ptr);
		ptr->JumpDurationMs = JumpDurationMs;
		UnrealReflectionUtils.CallUFunction(NativePtr, __StartJump_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void ResumeMovement()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __ResumeMovement_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void ResetToStart()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __ResetToStart_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void PauseMovement()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __PauseMovement_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe bool IsTrackSwitching()
	{
		__IsTrackSwitching_FunctionParams* ptr = (__IsTrackSwitching_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsTrackSwitching_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __IsTrackSwitching_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool IsMoving()
	{
		__IsMoving_FunctionParams* ptr = (__IsMoving_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsMoving_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __IsMoving_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void Initialize(AActor? InShipActor, USplineComponent? InSpline, UKuroRhythmGameManager? InGameManager)
	{
		__Initialize_FunctionParams* ptr = (__Initialize_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Initialize_NativeFunctionPtr, ptr);
		ptr->InShipActor = InShipActor?.NativePtr ?? IntPtr.Zero;
		ptr->InSpline = InSpline?.NativePtr ?? IntPtr.Zero;
		ptr->InGameManager = InGameManager?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(NativePtr, __Initialize_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe float GetSplineLength()
	{
		__GetSplineLength_FunctionParams* ptr = (__GetSplineLength_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSplineLength_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSplineLength_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe FVector GetShipUpVector()
	{
		__GetShipUpVector_FunctionParams* ptr = (__GetShipUpVector_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetShipUpVector_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetShipUpVector_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe FRotator GetShipRotation()
	{
		__GetShipRotation_FunctionParams* ptr = (__GetShipRotation_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetShipRotation_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetShipRotation_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe FVector GetShipRightVector()
	{
		__GetShipRightVector_FunctionParams* ptr = (__GetShipRightVector_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetShipRightVector_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetShipRightVector_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe FVector GetShipPosition()
	{
		__GetShipPosition_FunctionParams* ptr = (__GetShipPosition_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetShipPosition_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetShipPosition_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe FVector GetShipForwardVector()
	{
		__GetShipForwardVector_FunctionParams* ptr = (__GetShipForwardVector_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetShipForwardVector_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetShipForwardVector_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe float GetMovementSpeed()
	{
		__GetMovementSpeed_FunctionParams* ptr = (__GetMovementSpeed_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetMovementSpeed_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetMovementSpeed_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe float GetCurrentSplineDistance()
	{
		__GetCurrentSplineDistance_FunctionParams* ptr = (__GetCurrentSplineDistance_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetCurrentSplineDistance_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetCurrentSplineDistance_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe float GetCurrentHorizontalRotation()
	{
		__GetCurrentHorizontalRotation_FunctionParams* ptr = (__GetCurrentHorizontalRotation_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetCurrentHorizontalRotation_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetCurrentHorizontalRotation_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	static UKuroRhythmGameShipController()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRhythmGame.KuroRhythmGameShipController");
	}

	protected UKuroRhythmGameShipController(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
