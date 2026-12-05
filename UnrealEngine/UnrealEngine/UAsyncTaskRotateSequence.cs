#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGAS.AsyncTaskRotateSequence")]
[UnrealStructLayout(496, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 496)]
public class UAsyncTaskRotateSequence : UGameplayTask, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __StartRotateSequenceByTranslation_FunctionParams
	{
		[FieldOffset(0)]
		public FScriptInterface TaskOwner;

		[FieldOffset(16)]
		public nint InAimPivot;

		[FieldOffset(24)]
		public byte InTargets;

		[FieldOffset(40)]
		public float AimSpeedDegPerSec;

		[FieldOffset(44)]
		public float AimToleranceDeg;

		[FieldOffset(48)]
		public bool bEaseIn;

		[FieldOffset(49)]
		public bool bEaseOut;

		[FieldOffset(50)]
		public bool bForceShortestRoute;

		[FieldOffset(52)]
		public float PostFireDelay;

		[FieldOffset(56)]
		public FRotator RotateOffset;

		[FieldOffset(68)]
		public float TimeDilation;

		[FieldOffset(72)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __StartRotateSequenceByActor_FunctionParams
	{
		[FieldOffset(0)]
		public FScriptInterface TaskOwner;

		[FieldOffset(16)]
		public nint InAimPivot;

		[FieldOffset(24)]
		public byte InTargets;

		[FieldOffset(40)]
		public float AimSpeedDegPerSec;

		[FieldOffset(44)]
		public float AimToleranceDeg;

		[FieldOffset(48)]
		public bool bEaseIn;

		[FieldOffset(49)]
		public bool bEaseOut;

		[FieldOffset(50)]
		public bool bForceShortestRoute;

		[FieldOffset(52)]
		public float PostFireDelay;

		[FieldOffset(56)]
		public FRotator RotateOffset;

		[FieldOffset(68)]
		public float TimeDilation;

		[FieldOffset(72)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __D_StartRotateSequenceByTranslation_FunctionParams
	{
		[FieldOffset(0)]
		public FScriptInterface TaskOwner;

		[FieldOffset(16)]
		public nint InAimPivot;

		[FieldOffset(24)]
		public byte InTargets;

		[FieldOffset(40)]
		public float AimSpeedDegPerSec;

		[FieldOffset(44)]
		public float AimToleranceDeg;

		[FieldOffset(48)]
		public bool bEaseIn;

		[FieldOffset(49)]
		public bool bEaseOut;

		[FieldOffset(50)]
		public bool bForceShortestRoute;

		[FieldOffset(52)]
		public float PostFireDelay;

		[FieldOffset(56)]
		public FRotator RotateOffset;

		[FieldOffset(68)]
		public float TimeDilation;

		[FieldOffset(72)]
		public nint __Result;
	}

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

	private static nint __StartRotateSequenceByTranslation_NativeFunctionPtr;

	private static nint __StartRotateSequenceByActor_NativeFunctionPtr;

	private static nint __OnAimLatentFinished_NativeFunctionPtr;

	private static nint __D_StartRotateSequenceByTranslation_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe static UAsyncTaskRotateSequence? StartRotateSequenceByTranslation(IGameplayTaskOwnerInterface? TaskOwner, USceneComponent? InAimPivot, in TArray<FVector>? InTargets, float AimSpeedDegPerSec = 30f, float AimToleranceDeg = 0.01f, bool bEaseIn = true, bool bEaseOut = true, bool bForceShortestRoute = false, float PostFireDelay = 0.05f, FRotator RotateOffset = default(FRotator), float TimeDilation = 1f)
	{
		__StartRotateSequenceByTranslation_FunctionParams* ptr = (__StartRotateSequenceByTranslation_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__StartRotateSequenceByTranslation_NativeFunctionPtr, ptr);
		ptr->TaskOwner = new FScriptInterface(TaskOwner, TaskOwner?.InterfaceOffset() ?? 0);
		ptr->InAimPivot = InAimPivot?.NativePtr ?? IntPtr.Zero;
		TArray<FVector>? obj = InTargets;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InTargets));
		}
		ptr->AimSpeedDegPerSec = AimSpeedDegPerSec;
		ptr->AimToleranceDeg = AimToleranceDeg;
		ptr->bEaseIn = bEaseIn;
		ptr->bEaseOut = bEaseOut;
		ptr->bForceShortestRoute = bForceShortestRoute;
		ptr->PostFireDelay = PostFireDelay;
		ptr->RotateOffset = RotateOffset;
		ptr->TimeDilation = TimeDilation;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __StartRotateSequenceByTranslation_NativeFunctionPtr, ptr);
		InTargets?.MoveAssign((nint)(&ptr->InTargets));
		UAsyncTaskRotateSequence? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAsyncTaskRotateSequence>(ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__StartRotateSequenceByTranslation_NativeFunctionPtr, ptr);
		return orCreateUObjectByNativePointer;
	}

	[SkipLocalsInit]
	public unsafe static UAsyncTaskRotateSequence? StartRotateSequenceByActor(IGameplayTaskOwnerInterface? TaskOwner, USceneComponent? InAimPivot, in TArray<AActor>? InTargets, float AimSpeedDegPerSec = 30f, float AimToleranceDeg = 0.01f, bool bEaseIn = true, bool bEaseOut = true, bool bForceShortestRoute = false, float PostFireDelay = 0.05f, FRotator RotateOffset = default(FRotator), float TimeDilation = 1f)
	{
		__StartRotateSequenceByActor_FunctionParams* ptr = (__StartRotateSequenceByActor_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__StartRotateSequenceByActor_NativeFunctionPtr, ptr);
		ptr->TaskOwner = new FScriptInterface(TaskOwner, TaskOwner?.InterfaceOffset() ?? 0);
		ptr->InAimPivot = InAimPivot?.NativePtr ?? IntPtr.Zero;
		TArray<AActor>? obj = InTargets;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InTargets));
		}
		ptr->AimSpeedDegPerSec = AimSpeedDegPerSec;
		ptr->AimToleranceDeg = AimToleranceDeg;
		ptr->bEaseIn = bEaseIn;
		ptr->bEaseOut = bEaseOut;
		ptr->bForceShortestRoute = bForceShortestRoute;
		ptr->PostFireDelay = PostFireDelay;
		ptr->RotateOffset = RotateOffset;
		ptr->TimeDilation = TimeDilation;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __StartRotateSequenceByActor_NativeFunctionPtr, ptr);
		InTargets?.MoveAssign((nint)(&ptr->InTargets));
		UAsyncTaskRotateSequence? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAsyncTaskRotateSequence>(ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__StartRotateSequenceByActor_NativeFunctionPtr, ptr);
		return orCreateUObjectByNativePointer;
	}

	[SkipLocalsInit]
	public unsafe void OnAimLatentFinished()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __OnAimLatentFinished_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static UAsyncTaskRotateSequence? D_StartRotateSequenceByTranslation(IGameplayTaskOwnerInterface? TaskOwner, USceneComponent? InAimPivot, in TArray<FVectorDouble>? InTargets, float AimSpeedDegPerSec = 30f, float AimToleranceDeg = 0.01f, bool bEaseIn = true, bool bEaseOut = true, bool bForceShortestRoute = false, float PostFireDelay = 0.05f, FRotator RotateOffset = default(FRotator), float TimeDilation = 1f)
	{
		__D_StartRotateSequenceByTranslation_FunctionParams* ptr = (__D_StartRotateSequenceByTranslation_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__D_StartRotateSequenceByTranslation_NativeFunctionPtr, ptr);
		ptr->TaskOwner = new FScriptInterface(TaskOwner, TaskOwner?.InterfaceOffset() ?? 0);
		ptr->InAimPivot = InAimPivot?.NativePtr ?? IntPtr.Zero;
		TArray<FVectorDouble>? obj = InTargets;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InTargets));
		}
		ptr->AimSpeedDegPerSec = AimSpeedDegPerSec;
		ptr->AimToleranceDeg = AimToleranceDeg;
		ptr->bEaseIn = bEaseIn;
		ptr->bEaseOut = bEaseOut;
		ptr->bForceShortestRoute = bForceShortestRoute;
		ptr->PostFireDelay = PostFireDelay;
		ptr->RotateOffset = RotateOffset;
		ptr->TimeDilation = TimeDilation;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __D_StartRotateSequenceByTranslation_NativeFunctionPtr, ptr);
		InTargets?.MoveAssign((nint)(&ptr->InTargets));
		UAsyncTaskRotateSequence? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAsyncTaskRotateSequence>(ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__D_StartRotateSequenceByTranslation_NativeFunctionPtr, ptr);
		return orCreateUObjectByNativePointer;
	}

	static UAsyncTaskRotateSequence()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGAS.AsyncTaskRotateSequence");
	}

	protected UAsyncTaskRotateSequence(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
