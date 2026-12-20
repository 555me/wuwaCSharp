#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.SequenceInfo")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 56)]
public class FSequenceInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/LGUI.SequenceInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_LevelSequence;

	private FSoftObjectPath? _LevelSequence;

	internal static int __PropertyOffset_bUseAsHardRef;

	internal static int __PropertyOffset_ChildrenInteractiveDuringPlaying;

	internal static int __PropertyOffset_BlockAllEventWhilePlaying;

	internal static int __PropertyOffset_PlaySetting;

	private FMovieSceneSequencePlaybackSettings? _PlaySetting;

	public FSoftObjectPath LevelSequence
	{
		get
		{
			FastCheckIsValid();
			return _LevelSequence ?? (_LevelSequence = new FSoftObjectPath(NativePtr + __PropertyOffset_LevelSequence, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), NativePtr + __PropertyOffset_LevelSequence, value.NativePtr);
		}
	}

	public unsafe bool bUseAsHardRef
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseAsHardRef);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseAsHardRef) = value;
		}
	}

	public unsafe bool ChildrenInteractiveDuringPlaying
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ChildrenInteractiveDuringPlaying);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ChildrenInteractiveDuringPlaying) = value;
		}
	}

	public unsafe bool BlockAllEventWhilePlaying
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_BlockAllEventWhilePlaying);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_BlockAllEventWhilePlaying) = value;
		}
	}

	public FMovieSceneSequencePlaybackSettings PlaySetting
	{
		get
		{
			FastCheckIsValid();
			return _PlaySetting ?? (_PlaySetting = new FMovieSceneSequencePlaybackSettings(NativePtr + __PropertyOffset_PlaySetting, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMovieSceneSequencePlaybackSettings.StaticStruct(), NativePtr + __PropertyOffset_PlaySetting, value.NativePtr);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/LGUI.SequenceInfo", ref _ScriptStructPtr);
	}

	public FSequenceInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSequenceInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSequenceInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSequenceInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSequenceInfo(Pointer, MemoryOwner);
	}
}
