#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MediaAssets.MediaPlayer")]
[UnrealStructLayout(320, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 320)]
public class UMediaPlayer : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MediaAssets.MediaPlayer";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnEndReached;

	private FOnMediaPlayerMediaEvent? _OnEndReached;

	internal static int __PropertyOffset_OnMediaClosed;

	private FOnMediaPlayerMediaEvent? _OnMediaClosed;

	internal static int __PropertyOffset_OnMediaOpened;

	private FOnMediaPlayerMediaOpened? _OnMediaOpened;

	internal static int __PropertyOffset_OnMediaOpenFailed;

	private FOnMediaPlayerMediaOpenFailed? _OnMediaOpenFailed;

	internal static int __PropertyOffset_OnPlaybackResumed;

	private FOnMediaPlayerMediaEvent? _OnPlaybackResumed;

	internal static int __PropertyOffset_OnPlaybackSuspended;

	private FOnMediaPlayerMediaEvent? _OnPlaybackSuspended;

	internal static int __PropertyOffset_OnSeekCompleted;

	private FOnMediaPlayerMediaEvent? _OnSeekCompleted;

	internal static int __PropertyOffset_OnTracksChanged;

	private FOnMediaPlayerMediaEvent? _OnTracksChanged;

	internal static int __PropertyOffset_CacheAhead;

	private FTimespan? _CacheAhead;

	internal static int __PropertyOffset_CacheBehind;

	private FTimespan? _CacheBehind;

	internal static int __PropertyOffset_CacheBehindGame;

	private FTimespan? _CacheBehindGame;

	internal static int __PropertyOffset_NativeAudioOut;

	internal static int __PropertyOffset_PlayOnOpen;

	internal static int __PropertyOffset_Shuffle;

	internal static byte __PropertyMask_Shuffle;

	internal static int __PropertyOffset_Loop;

	internal static byte __PropertyMask_Loop;

	internal static int __PropertyOffset_PlaylistIndex;

	internal static int __PropertyOffset_TimeDelay;

	private FTimespan? _TimeDelay;

	internal static int __PropertyOffset_HorizontalFieldOfView;

	internal static int __PropertyOffset_VerticalFieldOfView;

	internal static int __PropertyOffset_ViewRotation;

	internal static int __PropertyOffset_PlayerGuid;

	public FOnMediaPlayerMediaEvent OnEndReached
	{
		get
		{
			FastCheckIsValid();
			return _OnEndReached ?? (_OnEndReached = new FOnMediaPlayerMediaEvent(NativePtr + __PropertyOffset_OnEndReached, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnEndReached, value?.NativePtr ?? 0);
		}
	}

	public FOnMediaPlayerMediaEvent OnMediaClosed
	{
		get
		{
			FastCheckIsValid();
			return _OnMediaClosed ?? (_OnMediaClosed = new FOnMediaPlayerMediaEvent(NativePtr + __PropertyOffset_OnMediaClosed, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnMediaClosed, value?.NativePtr ?? 0);
		}
	}

	public FOnMediaPlayerMediaOpened OnMediaOpened
	{
		get
		{
			FastCheckIsValid();
			return _OnMediaOpened ?? (_OnMediaOpened = new FOnMediaPlayerMediaOpened(NativePtr + __PropertyOffset_OnMediaOpened, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnMediaOpened, value?.NativePtr ?? 0);
		}
	}

	public FOnMediaPlayerMediaOpenFailed OnMediaOpenFailed
	{
		get
		{
			FastCheckIsValid();
			return _OnMediaOpenFailed ?? (_OnMediaOpenFailed = new FOnMediaPlayerMediaOpenFailed(NativePtr + __PropertyOffset_OnMediaOpenFailed, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnMediaOpenFailed, value?.NativePtr ?? 0);
		}
	}

	public FOnMediaPlayerMediaEvent OnPlaybackResumed
	{
		get
		{
			FastCheckIsValid();
			return _OnPlaybackResumed ?? (_OnPlaybackResumed = new FOnMediaPlayerMediaEvent(NativePtr + __PropertyOffset_OnPlaybackResumed, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPlaybackResumed, value?.NativePtr ?? 0);
		}
	}

	public FOnMediaPlayerMediaEvent OnPlaybackSuspended
	{
		get
		{
			FastCheckIsValid();
			return _OnPlaybackSuspended ?? (_OnPlaybackSuspended = new FOnMediaPlayerMediaEvent(NativePtr + __PropertyOffset_OnPlaybackSuspended, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPlaybackSuspended, value?.NativePtr ?? 0);
		}
	}

	public FOnMediaPlayerMediaEvent OnSeekCompleted
	{
		get
		{
			FastCheckIsValid();
			return _OnSeekCompleted ?? (_OnSeekCompleted = new FOnMediaPlayerMediaEvent(NativePtr + __PropertyOffset_OnSeekCompleted, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnSeekCompleted, value?.NativePtr ?? 0);
		}
	}

	public FOnMediaPlayerMediaEvent OnTracksChanged
	{
		get
		{
			FastCheckIsValid();
			return _OnTracksChanged ?? (_OnTracksChanged = new FOnMediaPlayerMediaEvent(NativePtr + __PropertyOffset_OnTracksChanged, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnTracksChanged, value?.NativePtr ?? 0);
		}
	}

	public FTimespan CacheAhead
	{
		get
		{
			FastCheckIsValid();
			return _CacheAhead ?? (_CacheAhead = new FTimespan(NativePtr + __PropertyOffset_CacheAhead, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FTimespan.StaticStruct(), NativePtr + __PropertyOffset_CacheAhead, value.NativePtr);
		}
	}

	public FTimespan CacheBehind
	{
		get
		{
			FastCheckIsValid();
			return _CacheBehind ?? (_CacheBehind = new FTimespan(NativePtr + __PropertyOffset_CacheBehind, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FTimespan.StaticStruct(), NativePtr + __PropertyOffset_CacheBehind, value.NativePtr);
		}
	}

	public FTimespan CacheBehindGame
	{
		get
		{
			FastCheckIsValid();
			return _CacheBehindGame ?? (_CacheBehindGame = new FTimespan(NativePtr + __PropertyOffset_CacheBehindGame, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FTimespan.StaticStruct(), NativePtr + __PropertyOffset_CacheBehindGame, value.NativePtr);
		}
	}

	public unsafe bool NativeAudioOut
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_NativeAudioOut);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_NativeAudioOut) = value;
		}
	}

	public unsafe bool PlayOnOpen
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_PlayOnOpen);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_PlayOnOpen) = value;
		}
	}

	public unsafe bool Shuffle
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_Shuffle) & __PropertyMask_Shuffle) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_Shuffle) = (byte)((*(byte*)(NativePtr + __PropertyOffset_Shuffle) & ~__PropertyMask_Shuffle) | (value ? __PropertyMask_Shuffle : 0));
		}
	}

	public unsafe bool Loop
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_Loop) & __PropertyMask_Loop) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_Loop) = (byte)((*(byte*)(NativePtr + __PropertyOffset_Loop) & ~__PropertyMask_Loop) | (value ? __PropertyMask_Loop : 0));
		}
	}

	public unsafe int PlaylistIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PlaylistIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PlaylistIndex) = value;
		}
	}

	public FTimespan TimeDelay
	{
		get
		{
			FastCheckIsValid();
			return _TimeDelay ?? (_TimeDelay = new FTimespan(NativePtr + __PropertyOffset_TimeDelay, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FTimespan.StaticStruct(), NativePtr + __PropertyOffset_TimeDelay, value.NativePtr);
		}
	}

	public unsafe float HorizontalFieldOfView
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_HorizontalFieldOfView);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_HorizontalFieldOfView) = value;
		}
	}

	public unsafe float VerticalFieldOfView
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_VerticalFieldOfView);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_VerticalFieldOfView) = value;
		}
	}

	public unsafe FRotator ViewRotation
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_ViewRotation);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_ViewRotation) = value;
		}
	}

	public unsafe FGuid PlayerGuid
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_PlayerGuid);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_PlayerGuid) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMediaPlayer()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMediaPlayer(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public bool SupportsSeeking()
	{
		return __SupportsSeeking_Internal(NativePtr);
	}

	public bool SupportsScrubbing()
	{
		return __SupportsScrubbing_Internal(NativePtr);
	}

	public bool SupportsRate(float Rate, bool Unthinned)
	{
		return __SupportsRate_Internal(NativePtr, Rate, Unthinned);
	}

	public bool SetViewRotation(in FRotator Rotation, bool Absolute)
	{
		return __SetViewRotation_Internal(NativePtr, in Rotation, Absolute);
	}

	public bool SetViewField(float Horizontal, float Vertical, bool Absolute)
	{
		return __SetViewField_Internal(NativePtr, Horizontal, Vertical, Absolute);
	}

	public bool SetVideoTrackFrameRate(int TrackIndex, int FormatIndex, float FrameRate)
	{
		return __SetVideoTrackFrameRate_Internal(NativePtr, TrackIndex, FormatIndex, FrameRate);
	}

	public void SetTimeDelay(FTimespan? TimeDelay)
	{
		__SetTimeDelay_Internal(NativePtr, (TimeDelay ?? new FTimespan()).NativePtr);
	}

	public bool SetRate(float Rate)
	{
		return __SetRate_Internal(NativePtr, Rate);
	}

	public bool SetNativeVolume(float Volume)
	{
		return __SetNativeVolume_Internal(NativePtr, Volume);
	}

	public void SetMediaOptions(UMediaSource? Options)
	{
		__SetMediaOptions_Internal(NativePtr, Options?.NativePtr ?? IntPtr.Zero);
	}

	public bool SetLooping(bool Looping)
	{
		return __SetLooping_Internal(NativePtr, Looping);
	}

	public void SetDesiredPlayerName(FName PlayerName)
	{
		__SetDesiredPlayerName_Internal(NativePtr, PlayerName);
	}

	public void SetBlockOnTime(in FTimespan? Time)
	{
		__SetBlockOnTime_Internal(NativePtr, (Time ?? new FTimespan()).NativePtr);
	}

	public bool Seek(in FTimespan? Time)
	{
		return __Seek_Internal(NativePtr, (Time ?? new FTimespan()).NativePtr);
	}

	public bool Rewind()
	{
		return __Rewind_Internal(NativePtr);
	}

	public bool Reopen()
	{
		return __Reopen_Internal(NativePtr);
	}

	public bool Previous()
	{
		return __Previous_Internal(NativePtr);
	}

	public void PlayAndSeek()
	{
		__PlayAndSeek_Internal(NativePtr);
	}

	public bool Play()
	{
		return __Play_Internal(NativePtr);
	}

	public bool Pause()
	{
		return __Pause_Internal(NativePtr);
	}

	public unsafe bool OpenUrl(string Url)
	{
		FString Url2 = FString.AllocTemp(Url);
		bool result = __OpenUrl_Internal(NativePtr, in Url2);
		FString.NativeDestruct(&Url2);
		return result;
	}

	public bool OpenSource(UMediaSource? MediaSource)
	{
		return __OpenSource_Internal(NativePtr, MediaSource?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe bool OpenFile(string FilePath)
	{
		FString FilePath2 = FString.AllocTemp(FilePath);
		bool result = __OpenFile_Internal(NativePtr, in FilePath2);
		FString.NativeDestruct(&FilePath2);
		return result;
	}

	public bool Next()
	{
		return __Next_Internal(NativePtr);
	}

	public bool IsReady()
	{
		return __IsReady_Internal(NativePtr);
	}

	public bool IsPreparing()
	{
		return __IsPreparing_Internal(NativePtr);
	}

	public bool IsPlaying()
	{
		return __IsPlaying_Internal(NativePtr);
	}

	public bool IsPaused()
	{
		return __IsPaused_Internal(NativePtr);
	}

	public bool IsLooping()
	{
		return __IsLooping_Internal(NativePtr);
	}

	public bool IsInAsync()
	{
		return __IsInAsync_Internal(NativePtr);
	}

	public bool IsConnecting()
	{
		return __IsConnecting_Internal(NativePtr);
	}

	public bool IsClosed()
	{
		return __IsClosed_Internal(NativePtr);
	}

	public bool IsBuffering()
	{
		return __IsBuffering_Internal(NativePtr);
	}

	public bool HasError()
	{
		return __HasError_Internal(NativePtr);
	}

	public FRotator GetViewRotation()
	{
		return __GetViewRotation_Internal(NativePtr);
	}

	public unsafe string GetVideoTrackType(int TrackIndex, int FormatIndex)
	{
		return FString.ToStringAndDeleteNativePtr(__GetVideoTrackType_Internal(NativePtr, TrackIndex, FormatIndex));
	}

	public FFloatRange GetVideoTrackFrameRates(int TrackIndex, int FormatIndex)
	{
		return __GetVideoTrackFrameRates_Internal(NativePtr, TrackIndex, FormatIndex);
	}

	public float GetVideoTrackFrameRate(int TrackIndex, int FormatIndex)
	{
		return __GetVideoTrackFrameRate_Internal(NativePtr, TrackIndex, FormatIndex);
	}

	public FIntPoint GetVideoTrackDimensions(int TrackIndex, int FormatIndex)
	{
		return __GetVideoTrackDimensions_Internal(NativePtr, TrackIndex, FormatIndex);
	}

	public float GetVideoTrackAspectRatio(int TrackIndex, int FormatIndex)
	{
		return __GetVideoTrackAspectRatio_Internal(NativePtr, TrackIndex, FormatIndex);
	}

	public float GetVerticalFieldOfView()
	{
		return __GetVerticalFieldOfView_Internal(NativePtr);
	}

	public unsafe string GetUrl()
	{
		return FString.ToStringAndDeleteNativePtr(__GetUrl_Internal(NativePtr));
	}

	public FTimespan GetTimeDelay()
	{
		return new FTimespan(__GetTimeDelay_Internal(NativePtr), null);
	}

	public FTimespan GetTime()
	{
		return new FTimespan(__GetTime_Internal(NativePtr), null);
	}

	public void GetSupportedRates(ref TArray<FFloatRange>? OutRates, bool Unthinned)
	{
		__GetSupportedRates_Internal(NativePtr, (OutRates ?? new TArray<FFloatRange>()).NativePtr, Unthinned);
	}

	public float GetRate()
	{
		return __GetRate_Internal(NativePtr);
	}

	public int GetPlaylistIndex()
	{
		return __GetPlaylistIndex_Internal(NativePtr);
	}

	public FName GetPlayerName()
	{
		return __GetPlayerName_Internal(NativePtr);
	}

	public FText GetMediaName()
	{
		return new FText(__GetMediaName_Internal(NativePtr), null);
	}

	public float GetHorizontalFieldOfView()
	{
		return __GetHorizontalFieldOfView_Internal(NativePtr);
	}

	public FTimespan GetDuration()
	{
		return new FTimespan(__GetDuration_Internal(NativePtr), null);
	}

	public FName GetDesiredPlayerName()
	{
		return __GetDesiredPlayerName_Internal(NativePtr);
	}

	public unsafe string GetAudioTrackType(int TrackIndex, int FormatIndex)
	{
		return FString.ToStringAndDeleteNativePtr(__GetAudioTrackType_Internal(NativePtr, TrackIndex, FormatIndex));
	}

	public int GetAudioTrackSampleRate(int TrackIndex, int FormatIndex)
	{
		return __GetAudioTrackSampleRate_Internal(NativePtr, TrackIndex, FormatIndex);
	}

	public int GetAudioTrackChannels(int TrackIndex, int FormatIndex)
	{
		return __GetAudioTrackChannels_Internal(NativePtr, TrackIndex, FormatIndex);
	}

	public void Close()
	{
		__Close_Internal(NativePtr);
	}

	public unsafe bool CanPlayUrl(string Url)
	{
		FString Url2 = FString.AllocTemp(Url);
		bool result = __CanPlayUrl_Internal(NativePtr, in Url2);
		FString.NativeDestruct(&Url2);
		return result;
	}

	public bool CanPlaySource(UMediaSource? MediaSource)
	{
		return __CanPlaySource_Internal(NativePtr, MediaSource?.NativePtr ?? IntPtr.Zero);
	}

	public bool CanPause()
	{
		return __CanPause_Internal(NativePtr);
	}

	public void AsyncClose()
	{
		__AsyncClose_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SupportsSeeking_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SupportsScrubbing_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SupportsRate_Internal(nint @this, float Rate, bool Unthinned);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetViewRotation_Internal(nint @this, in FRotator Rotation, bool Absolute);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetViewField_Internal(nint @this, float Horizontal, float Vertical, bool Absolute);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetVideoTrackFrameRate_Internal(nint @this, int TrackIndex, int FormatIndex, float FrameRate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTimeDelay_Internal(nint @this, nint TimeDelay);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetRate_Internal(nint @this, float Rate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetNativeVolume_Internal(nint @this, float Volume);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMediaOptions_Internal(nint @this, nint Options);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetLooping_Internal(nint @this, bool Looping);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDesiredPlayerName_Internal(nint @this, FName PlayerName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBlockOnTime_Internal(nint @this, nint Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Seek_Internal(nint @this, nint Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Rewind_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Reopen_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Previous_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayAndSeek_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Play_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Pause_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __OpenUrl_Internal(nint @this, in FString Url);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __OpenSource_Internal(nint @this, nint MediaSource);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __OpenFile_Internal(nint @this, in FString FilePath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Next_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsReady_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPreparing_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPlaying_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPaused_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsLooping_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsInAsync_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsConnecting_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsClosed_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsBuffering_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasError_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __GetViewRotation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetVideoTrackType_Internal(nint @this, int TrackIndex, int FormatIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FFloatRange __GetVideoTrackFrameRates_Internal(nint @this, int TrackIndex, int FormatIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetVideoTrackFrameRate_Internal(nint @this, int TrackIndex, int FormatIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntPoint __GetVideoTrackDimensions_Internal(nint @this, int TrackIndex, int FormatIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetVideoTrackAspectRatio_Internal(nint @this, int TrackIndex, int FormatIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetVerticalFieldOfView_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetUrl_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetTimeDelay_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetTime_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetSupportedRates_Internal(nint @this, nint OutRates, bool Unthinned);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetRate_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetPlaylistIndex_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FName __GetPlayerName_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetMediaName_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetHorizontalFieldOfView_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDuration_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FName __GetDesiredPlayerName_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetAudioTrackType_Internal(nint @this, int TrackIndex, int FormatIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetAudioTrackSampleRate_Internal(nint @this, int TrackIndex, int FormatIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetAudioTrackChannels_Internal(nint @this, int TrackIndex, int FormatIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Close_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CanPlayUrl_Internal(nint @this, in FString Url);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CanPlaySource_Internal(nint @this, nint MediaSource);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CanPause_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AsyncClose_Internal(nint @this);

	static UMediaPlayer()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MediaAssets.MediaPlayer");
	}

	protected UMediaPlayer(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
