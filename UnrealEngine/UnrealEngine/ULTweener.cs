#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LTween.LTweener")]
[UnrealStructLayout(312, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 312)]
public abstract class ULTweener : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LTween.LTweener";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnStartCallBack;

	private FLTweenerDynamicDelegate? _OnStartCallBack;

	internal static int __PropertyOffset_OnUpdateCallBack;

	private FLTweenerDynamicDelegate? _OnUpdateCallBack;

	internal static int __PropertyOffset_OnCompleteCallBack;

	private FLTweenerDynamicDelegate? _OnCompleteCallBack;

	public FLTweenerDynamicDelegate OnStartCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnStartCallBack ?? (_OnStartCallBack = new FLTweenerDynamicDelegate(NativePtr + __PropertyOffset_OnStartCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnStartCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLTweenerDynamicDelegate OnUpdateCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnUpdateCallBack ?? (_OnUpdateCallBack = new FLTweenerDynamicDelegate(NativePtr + __PropertyOffset_OnUpdateCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnUpdateCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLTweenerDynamicDelegate OnCompleteCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnCompleteCallBack ?? (_OnCompleteCallBack = new FLTweenerDynamicDelegate(NativePtr + __PropertyOffset_OnCompleteCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnCompleteCallBack, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULTweener? SetSpeed(float newSpeed)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__SetSpeed_Internal(NativePtr, newSpeed));
	}

	public ULTweener? SetEaseCurve(UCurveFloat? newCurve)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__SetEaseCurve_Internal(NativePtr, newCurve?.NativePtr ?? IntPtr.Zero));
	}

	public ULTweener? SetEase(LTweenEase easetype)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__SetEase_Internal(NativePtr, easetype));
	}

	public void SetDuration(float newDuration)
	{
		__SetDuration_Internal(NativePtr, newDuration);
	}

	public ULTweener? SetDelay(float newDelay)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__SetDelay_Internal(NativePtr, newDelay));
	}

	public ULTweener? SetCurveFloat(UCurveFloat? newCurveFloat)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__SetCurveFloat_Internal(NativePtr, newCurveFloat?.NativePtr ?? IntPtr.Zero));
	}

	public void Resume()
	{
		__Resume_Internal(NativePtr);
	}

	public void Pause()
	{
		__Pause_Internal(NativePtr);
	}

	public ULTweener? OnUpdate(in FTweenerFloatDynamicDelegate? newUpdate)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__OnUpdate_Internal(NativePtr, newUpdate?.NativePtr ?? 0));
	}

	public ULTweener? OnStart(in FTweenerSimpleDynamicDelegate? newStart)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__OnStart_Internal(NativePtr, newStart?.NativePtr ?? 0));
	}

	public ULTweener? OnCycleComplete(in FTweenerSimpleDynamicDelegate? newCycleComplete)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__OnCycleComplete_Internal(NativePtr, newCycleComplete?.NativePtr ?? 0));
	}

	public ULTweener? OnComplete(in FTweenerSimpleDynamicDelegate? newComplete)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__OnComplete_Internal(NativePtr, newComplete?.NativePtr ?? 0));
	}

	public void KillWithCompleteCallback()
	{
		__KillWithCompleteCallback_Internal(NativePtr);
	}

	public void Kill(bool callComplete = false)
	{
		__Kill_Internal(NativePtr, callComplete);
	}

	public float GetSpeed()
	{
		return __GetSpeed_Internal(NativePtr);
	}

	public int GetLoopCycleCount()
	{
		return __GetLoopCycleCount_Internal(NativePtr);
	}

	public int GetLoopCount()
	{
		return __GetLoopCount_Internal(NativePtr);
	}

	public void ForceComplete()
	{
		__ForceComplete_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SetSpeed_Internal(nint @this, float newSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SetEaseCurve_Internal(nint @this, nint newCurve);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SetEase_Internal(nint @this, LTweenEase easetype);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDuration_Internal(nint @this, float newDuration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SetDelay_Internal(nint @this, float newDelay);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SetCurveFloat_Internal(nint @this, nint newCurveFloat);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Resume_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Pause_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __OnUpdate_Internal(nint @this, nint newUpdate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __OnStart_Internal(nint @this, nint newStart);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __OnCycleComplete_Internal(nint @this, nint newCycleComplete);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __OnComplete_Internal(nint @this, nint newComplete);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KillWithCompleteCallback_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Kill_Internal(nint @this, bool callComplete);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetSpeed_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetLoopCycleCount_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetLoopCount_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ForceComplete_Internal(nint @this);

	static ULTweener()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LTween.LTweener");
	}

	protected ULTweener()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected ULTweener(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
