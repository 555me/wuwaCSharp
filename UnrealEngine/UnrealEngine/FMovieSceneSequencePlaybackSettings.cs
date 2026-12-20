using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieSceneSequencePlaybackSettings")]
[UnrealStructLayout(20, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 20)]
public class FMovieSceneSequencePlaybackSettings : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/MovieScene.MovieSceneSequencePlaybackSettings";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bAutoPlay;

	internal static byte __PropertyMask_bAutoPlay;

	internal static int __PropertyOffset_PlayRate;

	internal static int __PropertyOffset_StartTime;

	internal static int __PropertyOffset_bRandomStartTime;

	internal static byte __PropertyMask_bRandomStartTime;

	internal static int __PropertyOffset_bRestoreState;

	internal static byte __PropertyMask_bRestoreState;

	internal static int __PropertyOffset_bDisableMovementInput;

	internal static byte __PropertyMask_bDisableMovementInput;

	internal static int __PropertyOffset_bDisableLookAtInput;

	internal static byte __PropertyMask_bDisableLookAtInput;

	internal static int __PropertyOffset_bHidePlayer;

	internal static byte __PropertyMask_bHidePlayer;

	internal static int __PropertyOffset_bHideHud;

	internal static byte __PropertyMask_bHideHud;

	internal static int __PropertyOffset_bDisableCameraCuts;

	internal static byte __PropertyMask_bDisableCameraCuts;

	internal static int __PropertyOffset_bPauseAtEnd;

	internal static byte __PropertyMask_bPauseAtEnd;

	public unsafe bool bAutoPlay
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAutoPlay) & __PropertyMask_bAutoPlay) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAutoPlay) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAutoPlay) & ~__PropertyMask_bAutoPlay) | (value ? __PropertyMask_bAutoPlay : 0));
		}
	}

	public unsafe float PlayRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PlayRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PlayRate) = value;
		}
	}

	public unsafe float StartTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StartTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StartTime) = value;
		}
	}

	public unsafe bool bRandomStartTime
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRandomStartTime) & __PropertyMask_bRandomStartTime) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRandomStartTime) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRandomStartTime) & ~__PropertyMask_bRandomStartTime) | (value ? __PropertyMask_bRandomStartTime : 0));
		}
	}

	public unsafe bool bRestoreState
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRestoreState) & __PropertyMask_bRestoreState) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRestoreState) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRestoreState) & ~__PropertyMask_bRestoreState) | (value ? __PropertyMask_bRestoreState : 0));
		}
	}

	public unsafe bool bDisableMovementInput
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisableMovementInput) & __PropertyMask_bDisableMovementInput) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisableMovementInput) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisableMovementInput) & ~__PropertyMask_bDisableMovementInput) | (value ? __PropertyMask_bDisableMovementInput : 0));
		}
	}

	public unsafe bool bDisableLookAtInput
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisableLookAtInput) & __PropertyMask_bDisableLookAtInput) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisableLookAtInput) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisableLookAtInput) & ~__PropertyMask_bDisableLookAtInput) | (value ? __PropertyMask_bDisableLookAtInput : 0));
		}
	}

	public unsafe bool bHidePlayer
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHidePlayer) & __PropertyMask_bHidePlayer) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHidePlayer) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHidePlayer) & ~__PropertyMask_bHidePlayer) | (value ? __PropertyMask_bHidePlayer : 0));
		}
	}

	public unsafe bool bHideHud
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHideHud) & __PropertyMask_bHideHud) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHideHud) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHideHud) & ~__PropertyMask_bHideHud) | (value ? __PropertyMask_bHideHud : 0));
		}
	}

	public unsafe bool bDisableCameraCuts
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisableCameraCuts) & __PropertyMask_bDisableCameraCuts) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisableCameraCuts) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisableCameraCuts) & ~__PropertyMask_bDisableCameraCuts) | (value ? __PropertyMask_bDisableCameraCuts : 0));
		}
	}

	public unsafe bool bPauseAtEnd
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bPauseAtEnd) & __PropertyMask_bPauseAtEnd) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bPauseAtEnd) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bPauseAtEnd) & ~__PropertyMask_bPauseAtEnd) | (value ? __PropertyMask_bPauseAtEnd : 0));
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/MovieScene.MovieSceneSequencePlaybackSettings", ref _ScriptStructPtr);
	}

	public FMovieSceneSequencePlaybackSettings()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMovieSceneSequencePlaybackSettings(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMovieSceneSequencePlaybackSettings(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMovieSceneSequencePlaybackSettings(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMovieSceneSequencePlaybackSettings(Pointer, MemoryOwner);
	}
}
