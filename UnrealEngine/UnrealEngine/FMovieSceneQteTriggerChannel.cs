#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SequenceDialogue.MovieSceneQteTriggerChannel")]
[UnrealStructLayout(136, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 136)]
public class FMovieSceneQteTriggerChannel : FMovieSceneChannel, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public new const string __ObjectPath = "/Script/SequenceDialogue.MovieSceneQteTriggerChannel";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_KeyTimes;

	private TArray<FFrameNumber>? _KeyTimes;

	internal static int __PropertyOffset_KeyValues;

	private TArray<FMovieSceneQteParams>? _KeyValues;

	public TArray<FFrameNumber> KeyTimes
	{
		get
		{
			FastCheckIsValid();
			return _KeyTimes ?? (_KeyTimes = new TArray<FFrameNumber>(NativePtr + __PropertyOffset_KeyTimes, MemoryOwner ?? this));
		}
		set
		{
			KeyTimes.CopyAssign(value);
		}
	}

	public TArray<FMovieSceneQteParams> KeyValues
	{
		get
		{
			FastCheckIsValid();
			return _KeyValues ?? (_KeyValues = new TArray<FMovieSceneQteParams>(NativePtr + __PropertyOffset_KeyValues, MemoryOwner ?? this));
		}
		set
		{
			KeyValues.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/SequenceDialogue.MovieSceneQteTriggerChannel", ref _ScriptStructPtr);
	}

	public FMovieSceneQteTriggerChannel()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMovieSceneQteTriggerChannel(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMovieSceneQteTriggerChannel(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMovieSceneQteTriggerChannel(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMovieSceneQteTriggerChannel(Pointer, MemoryOwner);
	}
}
