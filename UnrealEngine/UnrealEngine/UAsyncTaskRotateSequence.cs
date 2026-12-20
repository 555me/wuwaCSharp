#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGAS.AsyncTaskRotateSequence")]
[UnrealStructLayout(496, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 496)]
public class UAsyncTaskRotateSequence : UGameplayTask, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGAS.AsyncTaskRotateSequence";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnShootStepFired;

	private FOnRotateStepSignature? _OnShootStepFired;

	internal static int __PropertyOffset_OnSequenceFinished;

	private FOnRotateSequenceFinishedSignature? _OnSequenceFinished;

	internal static int __PropertyOffset_AimToleranceDeg;

	internal static int __PropertyOffset_AimSpeedDegPerSec;

	internal static int __PropertyOffset_PostFireDelay;

	internal static int __PropertyOffset_TimeDilation;

	internal static int __PropertyOffset_bEaseOut;

	internal static byte __PropertyMask_bEaseOut;

	internal static int __PropertyOffset_bEaseIn;

	internal static byte __PropertyMask_bEaseIn;

	internal static int __PropertyOffset_bForceShortestRoute;

	internal static byte __PropertyMask_bForceShortestRoute;

	internal static int __PropertyOffset_RotateOffset;

	public FOnRotateStepSignature OnShootStepFired
	{
		get
		{
			FastCheckIsValid();
			return _OnShootStepFired ?? (_OnShootStepFired = new FOnRotateStepSignature(NativePtr + __PropertyOffset_OnShootStepFired, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnShootStepFired, value?.NativePtr ?? 0);
		}
	}

	public FOnRotateSequenceFinishedSignature OnSequenceFinished
	{
		get
		{
			FastCheckIsValid();
			return _OnSequenceFinished ?? (_OnSequenceFinished = new FOnRotateSequenceFinishedSignature(NativePtr + __PropertyOffset_OnSequenceFinished, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnSequenceFinished, value?.NativePtr ?? 0);
		}
	}

	public unsafe float AimToleranceDeg
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AimToleranceDeg);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AimToleranceDeg) = value;
		}
	}

	public unsafe float AimSpeedDegPerSec
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AimSpeedDegPerSec);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AimSpeedDegPerSec) = value;
		}
	}

	public unsafe float PostFireDelay
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PostFireDelay);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PostFireDelay) = value;
		}
	}

	public unsafe float TimeDilation
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TimeDilation);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TimeDilation) = value;
		}
	}

	public unsafe bool bEaseOut
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEaseOut) & __PropertyMask_bEaseOut) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEaseOut) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEaseOut) & ~__PropertyMask_bEaseOut) | (value ? __PropertyMask_bEaseOut : 0));
		}
	}

	public unsafe bool bEaseIn
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEaseIn) & __PropertyMask_bEaseIn) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEaseIn) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEaseIn) & ~__PropertyMask_bEaseIn) | (value ? __PropertyMask_bEaseIn : 0));
		}
	}

	public unsafe bool bForceShortestRoute
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForceShortestRoute) & __PropertyMask_bForceShortestRoute) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForceShortestRoute) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForceShortestRoute) & ~__PropertyMask_bForceShortestRoute) | (value ? __PropertyMask_bForceShortestRoute : 0));
		}
	}

	public unsafe FRotator RotateOffset
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_RotateOffset);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_RotateOffset) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAsyncTaskRotateSequence()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAsyncTaskRotateSequence(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static UAsyncTaskRotateSequence? StartRotateSequenceByTranslation(IGameplayTaskOwnerInterface? TaskOwner, USceneComponent? InAimPivot, in TArray<FVector>? InTargets, float AimSpeedDegPerSec = 30f, float AimToleranceDeg = 0.01f, bool bEaseIn = true, bool bEaseOut = true, bool bForceShortestRoute = false, float PostFireDelay = 0.05f, FRotator RotateOffset = default(FRotator), float TimeDilation = 1f)
	{
		FScriptInterface TaskOwner2 = new FScriptInterface(TaskOwner, TaskOwner?.InterfaceOffset() ?? 0);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAsyncTaskRotateSequence>(__StartRotateSequenceByTranslation_Internal(in TaskOwner2, InAimPivot?.NativePtr ?? IntPtr.Zero, (InTargets ?? new TArray<FVector>()).NativePtr, AimSpeedDegPerSec, AimToleranceDeg, bEaseIn, bEaseOut, bForceShortestRoute, PostFireDelay, RotateOffset, TimeDilation));
	}

	public static UAsyncTaskRotateSequence? StartRotateSequenceByActor(IGameplayTaskOwnerInterface? TaskOwner, USceneComponent? InAimPivot, in TArray<AActor>? InTargets, float AimSpeedDegPerSec = 30f, float AimToleranceDeg = 0.01f, bool bEaseIn = true, bool bEaseOut = true, bool bForceShortestRoute = false, float PostFireDelay = 0.05f, FRotator RotateOffset = default(FRotator), float TimeDilation = 1f)
	{
		FScriptInterface TaskOwner2 = new FScriptInterface(TaskOwner, TaskOwner?.InterfaceOffset() ?? 0);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAsyncTaskRotateSequence>(__StartRotateSequenceByActor_Internal(in TaskOwner2, InAimPivot?.NativePtr ?? IntPtr.Zero, (InTargets ?? new TArray<AActor>()).NativePtr, AimSpeedDegPerSec, AimToleranceDeg, bEaseIn, bEaseOut, bForceShortestRoute, PostFireDelay, RotateOffset, TimeDilation));
	}

	public void OnAimLatentFinished()
	{
		__OnAimLatentFinished_Internal(NativePtr);
	}

	public static UAsyncTaskRotateSequence? D_StartRotateSequenceByTranslation(IGameplayTaskOwnerInterface? TaskOwner, USceneComponent? InAimPivot, in TArray<FVectorDouble>? InTargets, float AimSpeedDegPerSec = 30f, float AimToleranceDeg = 0.01f, bool bEaseIn = true, bool bEaseOut = true, bool bForceShortestRoute = false, float PostFireDelay = 0.05f, FRotator RotateOffset = default(FRotator), float TimeDilation = 1f)
	{
		FScriptInterface TaskOwner2 = new FScriptInterface(TaskOwner, TaskOwner?.InterfaceOffset() ?? 0);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAsyncTaskRotateSequence>(__D_StartRotateSequenceByTranslation_Internal(in TaskOwner2, InAimPivot?.NativePtr ?? IntPtr.Zero, (InTargets ?? new TArray<FVectorDouble>()).NativePtr, AimSpeedDegPerSec, AimToleranceDeg, bEaseIn, bEaseOut, bForceShortestRoute, PostFireDelay, RotateOffset, TimeDilation));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __StartRotateSequenceByTranslation_Internal(in FScriptInterface TaskOwner, nint InAimPivot, nint InTargets, float AimSpeedDegPerSec, float AimToleranceDeg, bool bEaseIn, bool bEaseOut, bool bForceShortestRoute, float PostFireDelay, FRotator RotateOffset, float TimeDilation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __StartRotateSequenceByActor_Internal(in FScriptInterface TaskOwner, nint InAimPivot, nint InTargets, float AimSpeedDegPerSec, float AimToleranceDeg, bool bEaseIn, bool bEaseOut, bool bForceShortestRoute, float PostFireDelay, FRotator RotateOffset, float TimeDilation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnAimLatentFinished_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __D_StartRotateSequenceByTranslation_Internal(in FScriptInterface TaskOwner, nint InAimPivot, nint InTargets, float AimSpeedDegPerSec, float AimToleranceDeg, bool bEaseIn, bool bEaseOut, bool bForceShortestRoute, float PostFireDelay, FRotator RotateOffset, float TimeDilation);

	static UAsyncTaskRotateSequence()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGAS.AsyncTaskRotateSequence");
	}

	protected UAsyncTaskRotateSequence(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
