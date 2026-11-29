#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieSceneSequencePlayer")]
[UnrealStructLayout(1816, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1816)]
public abstract class UMovieSceneSequencePlayer : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieScene.MovieSceneSequencePlayer";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnPlay;

	private FOnMovieSceneSequencePlayerEvent? _OnPlay;

	internal static int __PropertyOffset_OnPlayReverse;

	private FOnMovieSceneSequencePlayerEvent? _OnPlayReverse;

	internal static int __PropertyOffset_OnStop;

	private FOnMovieSceneSequencePlayerEvent? _OnStop;

	internal static int __PropertyOffset_OnPause;

	private FOnMovieSceneSequencePlayerEvent? _OnPause;

	internal static int __PropertyOffset_OnInterrupt;

	private FOnMovieSceneSequencePlayerEvent? _OnInterrupt;

	internal static int __PropertyOffset_OnFinished;

	private FOnMovieSceneSequencePlayerEvent? _OnFinished;

	internal static int __PropertyOffset_bReversePlayback;

	internal static byte __PropertyMask_bReversePlayback;

	internal static int __PropertyOffset_KeyFrames;

	private TArray<int>? _KeyFrames;

	internal static int __PropertyOffset_Sequence;

	internal static int __PropertyOffset_StartTime;

	private FFrameNumber? _StartTime;

	internal static int __PropertyOffset_DurationFrames;

	internal static int __PropertyOffset_DurationSubFrames;

	internal static int __PropertyOffset_CurrentNumLoops;

	internal static int __PropertyOffset_PlaybackSettings;

	private FMovieSceneSequencePlaybackSettings? _PlaybackSettings;

	public FOnMovieSceneSequencePlayerEvent OnPlay
	{
		get
		{
			FastCheckIsValid();
			return _OnPlay ?? (_OnPlay = new FOnMovieSceneSequencePlayerEvent(NativePtr + __PropertyOffset_OnPlay, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPlay, value?.NativePtr ?? 0);
		}
	}

	public FOnMovieSceneSequencePlayerEvent OnPlayReverse
	{
		get
		{
			FastCheckIsValid();
			return _OnPlayReverse ?? (_OnPlayReverse = new FOnMovieSceneSequencePlayerEvent(NativePtr + __PropertyOffset_OnPlayReverse, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPlayReverse, value?.NativePtr ?? 0);
		}
	}

	public FOnMovieSceneSequencePlayerEvent OnStop
	{
		get
		{
			FastCheckIsValid();
			return _OnStop ?? (_OnStop = new FOnMovieSceneSequencePlayerEvent(NativePtr + __PropertyOffset_OnStop, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnStop, value?.NativePtr ?? 0);
		}
	}

	public FOnMovieSceneSequencePlayerEvent OnPause
	{
		get
		{
			FastCheckIsValid();
			return _OnPause ?? (_OnPause = new FOnMovieSceneSequencePlayerEvent(NativePtr + __PropertyOffset_OnPause, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPause, value?.NativePtr ?? 0);
		}
	}

	public FOnMovieSceneSequencePlayerEvent OnInterrupt
	{
		get
		{
			FastCheckIsValid();
			return _OnInterrupt ?? (_OnInterrupt = new FOnMovieSceneSequencePlayerEvent(NativePtr + __PropertyOffset_OnInterrupt, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnInterrupt, value?.NativePtr ?? 0);
		}
	}

	public FOnMovieSceneSequencePlayerEvent OnFinished
	{
		get
		{
			FastCheckIsValid();
			return _OnFinished ?? (_OnFinished = new FOnMovieSceneSequencePlayerEvent(NativePtr + __PropertyOffset_OnFinished, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnFinished, value?.NativePtr ?? 0);
		}
	}

	public unsafe bool bReversePlayback
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bReversePlayback) & __PropertyMask_bReversePlayback) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bReversePlayback) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bReversePlayback) & ~__PropertyMask_bReversePlayback) | (value ? __PropertyMask_bReversePlayback : 0));
		}
	}

	public TArray<int> KeyFrames
	{
		get
		{
			FastCheckIsValid();
			return _KeyFrames ?? (_KeyFrames = new TArray<int>(NativePtr + __PropertyOffset_KeyFrames, this));
		}
		set
		{
			KeyFrames.CopyAssign(value);
		}
	}

	public unsafe UMovieSceneSequence? Sequence
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMovieSceneSequence>((void**)(NativePtr + __PropertyOffset_Sequence));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Sequence), value);
		}
	}

	public FFrameNumber StartTime
	{
		get
		{
			FastCheckIsValid();
			return _StartTime ?? (_StartTime = new FFrameNumber(NativePtr + __PropertyOffset_StartTime, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FFrameNumber.StaticStruct(), NativePtr + __PropertyOffset_StartTime, value.NativePtr);
		}
	}

	public unsafe int DurationFrames
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_DurationFrames);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_DurationFrames) = value;
		}
	}

	public unsafe float DurationSubFrames
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DurationSubFrames);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DurationSubFrames) = value;
		}
	}

	public unsafe int CurrentNumLoops
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CurrentNumLoops);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CurrentNumLoops) = value;
		}
	}

	public FMovieSceneSequencePlaybackSettings PlaybackSettings
	{
		get
		{
			FastCheckIsValid();
			return _PlaybackSettings ?? (_PlaybackSettings = new FMovieSceneSequencePlaybackSettings(NativePtr + __PropertyOffset_PlaybackSettings, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMovieSceneSequencePlaybackSettings.StaticStruct(), NativePtr + __PropertyOffset_PlaybackSettings, value.NativePtr);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void StopAtCurrentTime()
	{
		__StopAtCurrentTime_Internal(NativePtr);
	}

	public void Stop()
	{
		__Stop_Internal(NativePtr);
	}

	public void SetTimeRange(float StartTime, float Duration)
	{
		__SetTimeRange_Internal(NativePtr, StartTime, Duration);
	}

	public void SetPlayRate(float PlayRate)
	{
		__SetPlayRate_Internal(NativePtr, PlayRate);
	}

	public void SetPlaybackPositionWithNoEval(FMovieSceneSequencePlaybackParams? PlaybackParams)
	{
		__SetPlaybackPositionWithNoEval_Internal(NativePtr, (PlaybackParams ?? new FMovieSceneSequencePlaybackParams()).NativePtr);
	}

	public void SetPlaybackPosition(FMovieSceneSequencePlaybackParams? PlaybackParams)
	{
		__SetPlaybackPosition_Internal(NativePtr, (PlaybackParams ?? new FMovieSceneSequencePlaybackParams()).NativePtr);
	}

	public void SetKeyFrames(in TArray<int>? InKeyFrames)
	{
		__SetKeyFrames_Internal(NativePtr, (InKeyFrames ?? new TArray<int>()).NativePtr);
	}

	public void SetFrameRate(FFrameRate FrameRate)
	{
		__SetFrameRate_Internal(NativePtr, FrameRate);
	}

	public void SetFrameRange(int StartFrame, int Duration, float SubFrames = 0f)
	{
		__SetFrameRange_Internal(NativePtr, StartFrame, Duration, SubFrames);
	}

	public void SetDisableCameraCuts(bool bInDisableCameraCuts)
	{
		__SetDisableCameraCuts_Internal(NativePtr, bInDisableCameraCuts);
	}

	public void ScrubToSeconds(float TimeInSeconds)
	{
		__ScrubToSeconds_Internal(NativePtr, TimeInSeconds);
	}

	public unsafe bool ScrubToMarkedFrame(string InLabel)
	{
		FString InLabel2 = FString.AllocTemp(InLabel);
		bool result = __ScrubToMarkedFrame_Internal(NativePtr, in InLabel2);
		FString.NativeDestruct(&InLabel2);
		return result;
	}

	public void ScrubToFrame(FFrameTime? NewPosition)
	{
		__ScrubToFrame_Internal(NativePtr, (NewPosition ?? new FFrameTime()).NativePtr);
	}

	public void Scrub()
	{
		__Scrub_Internal(NativePtr);
	}

	public void RPC_OnStopEvent(FFrameTime? StoppedTime)
	{
		__RPC_OnStopEvent_Internal(NativePtr, (StoppedTime ?? new FFrameTime()).NativePtr);
	}

	public void RPC_ExplicitServerUpdateEvent(EUpdatePositionMethod Method, FFrameTime? RelevantTime)
	{
		__RPC_ExplicitServerUpdateEvent_Internal(NativePtr, Method, (RelevantTime ?? new FFrameTime()).NativePtr);
	}

	public void PlayToWithEventSweep(FMovieSceneSequencePlaybackParams? PlaybackParams)
	{
		__PlayToWithEventSweep_Internal(NativePtr, (PlaybackParams ?? new FMovieSceneSequencePlaybackParams()).NativePtr);
	}

	public void PlayToSeconds(float TimeInSeconds)
	{
		__PlayToSeconds_Internal(NativePtr, TimeInSeconds);
	}

	public unsafe bool PlayToMarkedFrame(string InLabel)
	{
		FString InLabel2 = FString.AllocTemp(InLabel);
		bool result = __PlayToMarkedFrame_Internal(NativePtr, in InLabel2);
		FString.NativeDestruct(&InLabel2);
		return result;
	}

	public void PlayToFrame(FFrameTime? NewPosition)
	{
		__PlayToFrame_Internal(NativePtr, (NewPosition ?? new FFrameTime()).NativePtr);
	}

	public unsafe void PlayTo_Loop(FMovieSceneSequencePlaybackParams? InPlaybackParams, string StartMarkedFrame)
	{
		FString StartMarkedFrame2 = FString.AllocTemp(StartMarkedFrame);
		__PlayTo_Loop_Internal(NativePtr, (InPlaybackParams ?? new FMovieSceneSequencePlaybackParams()).NativePtr, in StartMarkedFrame2);
		FString.NativeDestruct(&StartMarkedFrame2);
	}

	public void PlayTo_Circle(FMovieSceneSequencePlaybackParams? InPlaybackParams, bool InAutoDirect = false, bool InIsForward = true)
	{
		__PlayTo_Circle_Internal(NativePtr, (InPlaybackParams ?? new FMovieSceneSequencePlaybackParams()).NativePtr, InAutoDirect, InIsForward);
	}

	public void PlayTo(FMovieSceneSequencePlaybackParams? PlaybackParams)
	{
		__PlayTo_Internal(NativePtr, (PlaybackParams ?? new FMovieSceneSequencePlaybackParams()).NativePtr);
	}

	public void PlayReverseLooping(int NumLoops = -1)
	{
		__PlayReverseLooping_Internal(NativePtr, NumLoops);
	}

	public void PlayReverse()
	{
		__PlayReverse_Internal(NativePtr);
	}

	public void PlayLooping(int NumLoops = -1)
	{
		__PlayLooping_Internal(NativePtr, NumLoops);
	}

	public void Play()
	{
		__Play_Internal(NativePtr);
	}

	public void PauseOnNextFrame()
	{
		__PauseOnNextFrame_Internal(NativePtr);
	}

	public void Pause()
	{
		__Pause_Internal(NativePtr);
	}

	public void JumpToSeconds(float TimeInSeconds)
	{
		__JumpToSeconds_Internal(NativePtr, TimeInSeconds);
	}

	public unsafe bool JumpToMarkedFrame(string InLabel)
	{
		FString InLabel2 = FString.AllocTemp(InLabel);
		bool result = __JumpToMarkedFrame_Internal(NativePtr, in InLabel2);
		FString.NativeDestruct(&InLabel2);
		return result;
	}

	public void JumpToFrame(FFrameTime? NewPosition)
	{
		__JumpToFrame_Internal(NativePtr, (NewPosition ?? new FFrameTime()).NativePtr);
	}

	public bool IsStopped()
	{
		return __IsStopped_Internal(NativePtr);
	}

	public bool IsReversed()
	{
		return __IsReversed_Internal(NativePtr);
	}

	public bool IsPlaying()
	{
		return __IsPlaying_Internal(NativePtr);
	}

	public bool IsPaused()
	{
		return __IsPaused_Internal(NativePtr);
	}

	public void GoToEndAndStop(EUpdatePositionMethod UpdateMethod = EUpdatePositionMethod.Jump)
	{
		__GoToEndAndStop_Internal(NativePtr, UpdateMethod);
	}

	public FQualifiedFrameTime GetStartTime()
	{
		return new FQualifiedFrameTime(__GetStartTime_Internal(NativePtr), null);
	}

	public float GetPlayRate()
	{
		return __GetPlayRate_Internal(NativePtr);
	}

	public TArray<FMovieSceneObjectBindingID> GetObjectBindings(UObject? InObject)
	{
		return new TArray<FMovieSceneObjectBindingID>(__GetObjectBindings_Internal(NativePtr, InObject?.NativePtr ?? IntPtr.Zero), null);
	}

	public FFrameRate GetFrameRate()
	{
		return __GetFrameRate_Internal(NativePtr);
	}

	public int GetFrameDuration()
	{
		return __GetFrameDuration_Internal(NativePtr);
	}

	public FQualifiedFrameTime GetEndTime()
	{
		return new FQualifiedFrameTime(__GetEndTime_Internal(NativePtr), null);
	}

	public FQualifiedFrameTime GetDuration()
	{
		return new FQualifiedFrameTime(__GetDuration_Internal(NativePtr), null);
	}

	public bool GetDisableCameraCuts()
	{
		return __GetDisableCameraCuts_Internal(NativePtr);
	}

	public FQualifiedFrameTime GetCurrentTime()
	{
		return new FQualifiedFrameTime(__GetCurrentTime_Internal(NativePtr), null);
	}

	public TArray<UObject> GetBoundObjects(FMovieSceneObjectBindingID? ObjectBinding)
	{
		return new TArray<UObject>(__GetBoundObjects_Internal(NativePtr, (ObjectBinding ?? new FMovieSceneObjectBindingID()).NativePtr), null);
	}

	public void ClearKeyFrames()
	{
		__ClearKeyFrames_Internal(NativePtr);
	}

	public void CleanPauseOnFrame()
	{
		__CleanPauseOnFrame_Internal(NativePtr);
	}

	public void ChangePlaybackDirection()
	{
		__ChangePlaybackDirection_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopAtCurrentTime_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Stop_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTimeRange_Internal(nint @this, float StartTime, float Duration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPlayRate_Internal(nint @this, float PlayRate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPlaybackPositionWithNoEval_Internal(nint @this, nint PlaybackParams);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPlaybackPosition_Internal(nint @this, nint PlaybackParams);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKeyFrames_Internal(nint @this, nint InKeyFrames);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFrameRate_Internal(nint @this, FFrameRate FrameRate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFrameRange_Internal(nint @this, int StartFrame, int Duration, float SubFrames);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDisableCameraCuts_Internal(nint @this, bool bInDisableCameraCuts);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrubToSeconds_Internal(nint @this, float TimeInSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ScrubToMarkedFrame_Internal(nint @this, in FString InLabel);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrubToFrame_Internal(nint @this, nint NewPosition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Scrub_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RPC_OnStopEvent_Internal(nint @this, nint StoppedTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RPC_ExplicitServerUpdateEvent_Internal(nint @this, EUpdatePositionMethod Method, nint RelevantTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayToWithEventSweep_Internal(nint @this, nint PlaybackParams);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayToSeconds_Internal(nint @this, float TimeInSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __PlayToMarkedFrame_Internal(nint @this, in FString InLabel);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayToFrame_Internal(nint @this, nint NewPosition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayTo_Loop_Internal(nint @this, nint InPlaybackParams, in FString StartMarkedFrame);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayTo_Circle_Internal(nint @this, nint InPlaybackParams, bool InAutoDirect, bool InIsForward);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayTo_Internal(nint @this, nint PlaybackParams);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayReverseLooping_Internal(nint @this, int NumLoops);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayReverse_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayLooping_Internal(nint @this, int NumLoops);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Play_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PauseOnNextFrame_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Pause_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __JumpToSeconds_Internal(nint @this, float TimeInSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __JumpToMarkedFrame_Internal(nint @this, in FString InLabel);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __JumpToFrame_Internal(nint @this, nint NewPosition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsStopped_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsReversed_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPlaying_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPaused_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GoToEndAndStop_Internal(nint @this, EUpdatePositionMethod UpdateMethod);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetStartTime_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetPlayRate_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetObjectBindings_Internal(nint @this, nint InObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FFrameRate __GetFrameRate_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetFrameDuration_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetEndTime_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDuration_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetDisableCameraCuts_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCurrentTime_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetBoundObjects_Internal(nint @this, nint ObjectBinding);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearKeyFrames_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CleanPauseOnFrame_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ChangePlaybackDirection_Internal(nint @this);

	static UMovieSceneSequencePlayer()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MovieScene.MovieSceneSequencePlayer");
	}

	protected UMovieSceneSequencePlayer()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UMovieSceneSequencePlayer(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
