using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRhythmGame.KuroRhythmGameShipController")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 144)]
public class UKuroRhythmGameShipController : UObject, IUnrealUObject, IUnrealObject
{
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

	public void StopMovement()
	{
		__StopMovement_Internal(NativePtr);
	}

	public void StartTrackSwitch(float TargetLateralOffset, float SwitchDuration = 0.3f, bool bInterrupt = false)
	{
		__StartTrackSwitch_Internal(NativePtr, TargetLateralOffset, SwitchDuration, bInterrupt);
	}

	public void StartMovement()
	{
		__StartMovement_Internal(NativePtr);
	}

	public void StartJump(float JumpDurationMs)
	{
		__StartJump_Internal(NativePtr, JumpDurationMs);
	}

	public void ResumeMovement()
	{
		__ResumeMovement_Internal(NativePtr);
	}

	public void ResetToStart()
	{
		__ResetToStart_Internal(NativePtr);
	}

	public void PauseMovement()
	{
		__PauseMovement_Internal(NativePtr);
	}

	public bool IsTrackSwitching()
	{
		return __IsTrackSwitching_Internal(NativePtr);
	}

	public bool IsMoving()
	{
		return __IsMoving_Internal(NativePtr);
	}

	public void Initialize(AActor? InShipActor, USplineComponent? InSpline, UKuroRhythmGameManager? InGameManager)
	{
		__Initialize_Internal(NativePtr, InShipActor?.NativePtr ?? IntPtr.Zero, InSpline?.NativePtr ?? IntPtr.Zero, InGameManager?.NativePtr ?? IntPtr.Zero);
	}

	public float GetSplineLength()
	{
		return __GetSplineLength_Internal(NativePtr);
	}

	public FVector GetShipUpVector()
	{
		return __GetShipUpVector_Internal(NativePtr);
	}

	public FRotator GetShipRotation()
	{
		return __GetShipRotation_Internal(NativePtr);
	}

	public FVector GetShipRightVector()
	{
		return __GetShipRightVector_Internal(NativePtr);
	}

	public FVector GetShipPosition()
	{
		return __GetShipPosition_Internal(NativePtr);
	}

	public FVector GetShipForwardVector()
	{
		return __GetShipForwardVector_Internal(NativePtr);
	}

	public float GetMovementSpeed()
	{
		return __GetMovementSpeed_Internal(NativePtr);
	}

	public float GetCurrentSplineDistance()
	{
		return __GetCurrentSplineDistance_Internal(NativePtr);
	}

	public float GetCurrentHorizontalRotation()
	{
		return __GetCurrentHorizontalRotation_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopMovement_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StartTrackSwitch_Internal(nint @this, float TargetLateralOffset, float SwitchDuration, bool bInterrupt);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StartMovement_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StartJump_Internal(nint @this, float JumpDurationMs);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResumeMovement_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetToStart_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PauseMovement_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsTrackSwitching_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsMoving_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Initialize_Internal(nint @this, nint InShipActor, nint InSpline, nint InGameManager);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetSplineLength_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetShipUpVector_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __GetShipRotation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetShipRightVector_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetShipPosition_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetShipForwardVector_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetMovementSpeed_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetCurrentSplineDistance_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetCurrentHorizontalRotation_Internal(nint @this);

	static UKuroRhythmGameShipController()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRhythmGame.KuroRhythmGameShipController");
	}

	protected UKuroRhythmGameShipController(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
