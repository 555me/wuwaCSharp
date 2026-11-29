#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SpinePlugin.TrackEntry")]
[UnrealStructLayout(152, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 152)]
public class UTrackEntry : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/SpinePlugin.TrackEntry";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AnimationStart;

	private FSpineAnimationStartDelegate? _AnimationStart;

	internal static int __PropertyOffset_AnimationInterrupt;

	private FSpineAnimationInterruptDelegate? _AnimationInterrupt;

	internal static int __PropertyOffset_AnimationComplete;

	private FSpineAnimationCompleteDelegate? _AnimationComplete;

	internal static int __PropertyOffset_AnimationEnd;

	private FSpineAnimationEndDelegate? _AnimationEnd;

	internal static int __PropertyOffset_AnimationDispose;

	private FSpineAnimationDisposeDelegate? _AnimationDispose;

	public FSpineAnimationStartDelegate AnimationStart
	{
		get
		{
			FastCheckIsValid();
			return _AnimationStart ?? (_AnimationStart = new FSpineAnimationStartDelegate(NativePtr + __PropertyOffset_AnimationStart, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_AnimationStart, value?.NativePtr ?? 0);
		}
	}

	public FSpineAnimationInterruptDelegate AnimationInterrupt
	{
		get
		{
			FastCheckIsValid();
			return _AnimationInterrupt ?? (_AnimationInterrupt = new FSpineAnimationInterruptDelegate(NativePtr + __PropertyOffset_AnimationInterrupt, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_AnimationInterrupt, value?.NativePtr ?? 0);
		}
	}

	public FSpineAnimationCompleteDelegate AnimationComplete
	{
		get
		{
			FastCheckIsValid();
			return _AnimationComplete ?? (_AnimationComplete = new FSpineAnimationCompleteDelegate(NativePtr + __PropertyOffset_AnimationComplete, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_AnimationComplete, value?.NativePtr ?? 0);
		}
	}

	public FSpineAnimationEndDelegate AnimationEnd
	{
		get
		{
			FastCheckIsValid();
			return _AnimationEnd ?? (_AnimationEnd = new FSpineAnimationEndDelegate(NativePtr + __PropertyOffset_AnimationEnd, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_AnimationEnd, value?.NativePtr ?? 0);
		}
	}

	public FSpineAnimationDisposeDelegate AnimationDispose
	{
		get
		{
			FastCheckIsValid();
			return _AnimationDispose ?? (_AnimationDispose = new FSpineAnimationDisposeDelegate(NativePtr + __PropertyOffset_AnimationDispose, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_AnimationDispose, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UTrackEntry()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UTrackEntry(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetTrackTime(float trackTime)
	{
		__SetTrackTime_Internal(NativePtr, trackTime);
	}

	public void SetTrackEnd(float trackEnd)
	{
		__SetTrackEnd_Internal(NativePtr, trackEnd);
	}

	public void SetTimeScale(float timeScale)
	{
		__SetTimeScale_Internal(NativePtr, timeScale);
	}

	public void SetMixTime(float mixTime)
	{
		__SetMixTime_Internal(NativePtr, mixTime);
	}

	public void SetMixDuration(float mixDuration)
	{
		__SetMixDuration_Internal(NativePtr, mixDuration);
	}

	public void SetLoop(bool loop)
	{
		__SetLoop_Internal(NativePtr, loop);
	}

	public void SetEventThreshold(float eventThreshold)
	{
		__SetEventThreshold_Internal(NativePtr, eventThreshold);
	}

	public void SetDrawOrderThreshold(float drawOrderThreshold)
	{
		__SetDrawOrderThreshold_Internal(NativePtr, drawOrderThreshold);
	}

	public void SetDelay(float delay)
	{
		__SetDelay_Internal(NativePtr, delay);
	}

	public void SetAttachmentThreshold(float attachmentThreshold)
	{
		__SetAttachmentThreshold_Internal(NativePtr, attachmentThreshold);
	}

	public void SetAnimationStart(float animationStart)
	{
		__SetAnimationStart_Internal(NativePtr, animationStart);
	}

	public void SetAnimationLast(float animationLast)
	{
		__SetAnimationLast_Internal(NativePtr, animationLast);
	}

	public void SetAnimationEnd(float animationEnd)
	{
		__SetAnimationEnd_Internal(NativePtr, animationEnd);
	}

	public void SetAlpha(float alpha)
	{
		__SetAlpha_Internal(NativePtr, alpha);
	}

	public bool isValidAnimation()
	{
		return __isValidAnimation_Internal(NativePtr);
	}

	public float GetTrackTime()
	{
		return __GetTrackTime_Internal(NativePtr);
	}

	public int GetTrackIndex()
	{
		return __GetTrackIndex_Internal(NativePtr);
	}

	public float GetTrackEnd()
	{
		return __GetTrackEnd_Internal(NativePtr);
	}

	public float GetTimeScale()
	{
		return __GetTimeScale_Internal(NativePtr);
	}

	public float GetMixTime()
	{
		return __GetMixTime_Internal(NativePtr);
	}

	public float GetMixDuration()
	{
		return __GetMixDuration_Internal(NativePtr);
	}

	public bool GetLoop()
	{
		return __GetLoop_Internal(NativePtr);
	}

	public float GetEventThreshold()
	{
		return __GetEventThreshold_Internal(NativePtr);
	}

	public float GetDrawOrderThreshold()
	{
		return __GetDrawOrderThreshold_Internal(NativePtr);
	}

	public float GetDelay()
	{
		return __GetDelay_Internal(NativePtr);
	}

	public float GetAttachmentThreshold()
	{
		return __GetAttachmentThreshold_Internal(NativePtr);
	}

	public float GetAnimationStart()
	{
		return __GetAnimationStart_Internal(NativePtr);
	}

	public unsafe string getAnimationName()
	{
		return FString.ToStringAndDeleteNativePtr(__getAnimationName_Internal(NativePtr));
	}

	public float GetAnimationLast()
	{
		return __GetAnimationLast_Internal(NativePtr);
	}

	public float GetAnimationEnd()
	{
		return __GetAnimationEnd_Internal(NativePtr);
	}

	public float getAnimationDuration()
	{
		return __getAnimationDuration_Internal(NativePtr);
	}

	public float GetAlpha()
	{
		return __GetAlpha_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTrackTime_Internal(nint @this, float trackTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTrackEnd_Internal(nint @this, float trackEnd);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTimeScale_Internal(nint @this, float timeScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMixTime_Internal(nint @this, float mixTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMixDuration_Internal(nint @this, float mixDuration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLoop_Internal(nint @this, bool loop);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEventThreshold_Internal(nint @this, float eventThreshold);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDrawOrderThreshold_Internal(nint @this, float drawOrderThreshold);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDelay_Internal(nint @this, float delay);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAttachmentThreshold_Internal(nint @this, float attachmentThreshold);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAnimationStart_Internal(nint @this, float animationStart);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAnimationLast_Internal(nint @this, float animationLast);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAnimationEnd_Internal(nint @this, float animationEnd);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAlpha_Internal(nint @this, float alpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __isValidAnimation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetTrackTime_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetTrackIndex_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetTrackEnd_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetTimeScale_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetMixTime_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetMixDuration_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetLoop_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetEventThreshold_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetDrawOrderThreshold_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetDelay_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetAttachmentThreshold_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetAnimationStart_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __getAnimationName_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetAnimationLast_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetAnimationEnd_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __getAnimationDuration_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetAlpha_Internal(nint @this);

	static UTrackEntry()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SpinePlugin.TrackEntry");
	}

	protected UTrackEntry(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
