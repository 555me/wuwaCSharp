#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SpinePlugin.SpineSkeletonAnimationComponent")]
[UnrealStructLayout(624, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 624)]
public class USpineSkeletonAnimationComponent : USpineSkeletonComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/SpinePlugin.SpineSkeletonAnimationComponent";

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

	internal static int __PropertyOffset_PreviewAnimation;

	internal static int __PropertyOffset_PreviewSkin;

	internal static int __PropertyOffset_trackEntries;

	private TSet<UTrackEntry>? _trackEntries;

	internal static int __PropertyOffset_bAutoPlaying;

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

	public unsafe string PreviewAnimation
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_PreviewAnimation));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_PreviewAnimation), value);
		}
	}

	public unsafe string PreviewSkin
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_PreviewSkin));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_PreviewSkin), value);
		}
	}

	public TSet<UTrackEntry> trackEntries
	{
		get
		{
			FastCheckIsValid();
			return _trackEntries ?? (_trackEntries = new TSet<UTrackEntry>(NativePtr + __PropertyOffset_trackEntries, this));
		}
		set
		{
			trackEntries.CopyAssign(value);
		}
	}

	public unsafe bool bAutoPlaying
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAutoPlaying);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAutoPlaying) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USpineSkeletonAnimationComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USpineSkeletonAnimationComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetTimeScale(float timeScale)
	{
		__SetTimeScale_Internal(NativePtr, timeScale);
	}

	public void SetPlaybackTime(float InPlaybackTime, bool bCallDelegates = true)
	{
		__SetPlaybackTime_Internal(NativePtr, InPlaybackTime, bCallDelegates);
	}

	public UTrackEntry? SetEmptyAnimation(int trackIndex, float mixDuration)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UTrackEntry>(__SetEmptyAnimation_Internal(NativePtr, trackIndex, mixDuration));
	}

	public void SetAutoPlay(bool bInAutoPlays)
	{
		__SetAutoPlay_Internal(NativePtr, bInAutoPlays);
	}

	public unsafe UTrackEntry? SetAnimation(int trackIndex, string animationName, bool loop)
	{
		FString animationName2 = FString.AllocTemp(animationName);
		UTrackEntry? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UTrackEntry>(__SetAnimation_Internal(NativePtr, trackIndex, in animationName2, loop));
		FString.NativeDestruct(&animationName2);
		return orCreateUObjectByNativePointer;
	}

	public float GetTimeScale()
	{
		return __GetTimeScale_Internal(NativePtr);
	}

	public UTrackEntry? GetCurrent(int trackIndex)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UTrackEntry>(__GetCurrent_Internal(NativePtr, trackIndex));
	}

	public void ClearTracks()
	{
		__ClearTracks_Internal(NativePtr);
	}

	public void ClearTrack(int trackIndex)
	{
		__ClearTrack_Internal(NativePtr, trackIndex);
	}

	public UTrackEntry? AddEmptyAnimation(int trackIndex, float mixDuration, float delay)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UTrackEntry>(__AddEmptyAnimation_Internal(NativePtr, trackIndex, mixDuration, delay));
	}

	public unsafe UTrackEntry? AddAnimation(int trackIndex, string animationName, bool loop, float delay)
	{
		FString animationName2 = FString.AllocTemp(animationName);
		UTrackEntry? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UTrackEntry>(__AddAnimation_Internal(NativePtr, trackIndex, in animationName2, loop, delay));
		FString.NativeDestruct(&animationName2);
		return orCreateUObjectByNativePointer;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTimeScale_Internal(nint @this, float timeScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPlaybackTime_Internal(nint @this, float InPlaybackTime, bool bCallDelegates);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SetEmptyAnimation_Internal(nint @this, int trackIndex, float mixDuration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAutoPlay_Internal(nint @this, bool bInAutoPlays);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SetAnimation_Internal(nint @this, int trackIndex, in FString animationName, bool loop);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetTimeScale_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCurrent_Internal(nint @this, int trackIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearTracks_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearTrack_Internal(nint @this, int trackIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __AddEmptyAnimation_Internal(nint @this, int trackIndex, float mixDuration, float delay);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __AddAnimation_Internal(nint @this, int trackIndex, in FString animationName, bool loop, float delay);

	static USpineSkeletonAnimationComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SpinePlugin.SpineSkeletonAnimationComponent");
	}

	protected USpineSkeletonAnimationComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
