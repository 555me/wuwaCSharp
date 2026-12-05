#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.AnimSingleNodeInstance")]
[UnrealStructLayout(2224, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2224)]
public class UAnimSingleNodeInstance : UAnimInstance, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.AnimSingleNodeInstance";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CurrentAsset;

	internal static int __PropertyOffset_CurrentRibbonAsset;

	internal static int __PropertyOffset_PostEvaluateAnimEvent;

	private FPostEvaluateAnimEvent? _PostEvaluateAnimEvent;

	public unsafe UAnimationAsset? CurrentAsset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimationAsset>((void**)(NativePtr + __PropertyOffset_CurrentAsset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CurrentAsset), value);
		}
	}

	public unsafe UAnimationAsset? CurrentRibbonAsset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimationAsset>((void**)(NativePtr + __PropertyOffset_CurrentRibbonAsset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CurrentRibbonAsset), value);
		}
	}

	public FPostEvaluateAnimEvent PostEvaluateAnimEvent
	{
		get
		{
			FastCheckIsValid();
			return _PostEvaluateAnimEvent ?? (_PostEvaluateAnimEvent = new FPostEvaluateAnimEvent(NativePtr + __PropertyOffset_PostEvaluateAnimEvent, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_PostEvaluateAnimEvent, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAnimSingleNodeInstance()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAnimSingleNodeInstance(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void StopAnim()
	{
		__StopAnim_Internal(NativePtr);
	}

	public void SetReverse(bool bInReverse)
	{
		__SetReverse_Internal(NativePtr, bInReverse);
	}

	public unsafe void SetPreviewCurveOverride(in FName PoseName, float Value, bool bRemoveIfZero)
	{
		fixed (FName* ptr = &PoseName)
		{
			void* ptr2 = ptr;
			__SetPreviewCurveOverride_Internal(NativePtr, in PoseName, Value, bRemoveIfZero);
		}
	}

	public void SetPositionWithPreviousTime(float InPosition, float InPreviousTime, bool bFireNotifies = true)
	{
		__SetPositionWithPreviousTime_Internal(NativePtr, InPosition, InPreviousTime, bFireNotifies);
	}

	public void SetPosition(float InPosition, bool bFireNotifies = true)
	{
		__SetPosition_Internal(NativePtr, InPosition, bFireNotifies);
	}

	public void SetPlayRate(float InPlayRate)
	{
		__SetPlayRate_Internal(NativePtr, InPlayRate);
	}

	public void SetPlaying(bool bIsPlaying)
	{
		__SetPlaying_Internal(NativePtr, bIsPlaying);
	}

	public void SetLooping(bool bIsLooping)
	{
		__SetLooping_Internal(NativePtr, bIsLooping);
	}

	public void SetBlendSpaceInput(in FVector InBlendInput)
	{
		__SetBlendSpaceInput_Internal(NativePtr, in InBlendInput);
	}

	public void SetAnimationRibbonAsset(UAnimationAsset? NewAsset)
	{
		__SetAnimationRibbonAsset_Internal(NativePtr, NewAsset?.NativePtr ?? IntPtr.Zero);
	}

	public void SetAnimationAsset(UAnimationAsset? NewAsset, bool bIsLooping = true, float InPlayRate = 1f)
	{
		__SetAnimationAsset_Internal(NativePtr, NewAsset?.NativePtr ?? IntPtr.Zero, bIsLooping, InPlayRate);
	}

	public void PlayAnim(bool bIsLooping = false, float InPlayRate = 1f, float InStartPosition = 0f)
	{
		__PlayAnim_Internal(NativePtr, bIsLooping, InPlayRate, InStartPosition);
	}

	public float GetLength()
	{
		return __GetLength_Internal(NativePtr);
	}

	public UAnimationAsset? GetAnimationAsset()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimationAsset>(__GetAnimationAsset_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopAnim_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetReverse_Internal(nint @this, bool bInReverse);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPreviewCurveOverride_Internal(nint @this, in FName PoseName, float Value, bool bRemoveIfZero);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPositionWithPreviousTime_Internal(nint @this, float InPosition, float InPreviousTime, bool bFireNotifies);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPosition_Internal(nint @this, float InPosition, bool bFireNotifies);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPlayRate_Internal(nint @this, float InPlayRate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPlaying_Internal(nint @this, bool bIsPlaying);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLooping_Internal(nint @this, bool bIsLooping);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBlendSpaceInput_Internal(nint @this, in FVector InBlendInput);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAnimationRibbonAsset_Internal(nint @this, nint NewAsset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAnimationAsset_Internal(nint @this, nint NewAsset, bool bIsLooping, float InPlayRate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayAnim_Internal(nint @this, bool bIsLooping, float InPlayRate, float InStartPosition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetLength_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAnimationAsset_Internal(nint @this);

	static UAnimSingleNodeInstance()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.AnimSingleNodeInstance");
	}

	protected UAnimSingleNodeInstance(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
