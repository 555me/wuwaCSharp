#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieSceneTracks.MovieSceneEventChannel")]
[UnrealStructLayout(136, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 136)]
public class FMovieSceneEventChannel : FMovieSceneChannel, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieSceneTracks.MovieSceneEventChannel";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_KeyTimes;

	private TArray<FFrameNumber>? _KeyTimes;

	internal static int __PropertyOffset_KeyValues;

	private TArray<FMovieSceneEvent>? _KeyValues;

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

	public TArray<FMovieSceneEvent> KeyValues
	{
		get
		{
			FastCheckIsValid();
			return _KeyValues ?? (_KeyValues = new TArray<FMovieSceneEvent>(NativePtr + __PropertyOffset_KeyValues, MemoryOwner ?? this));
		}
		set
		{
			KeyValues.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/MovieSceneTracks.MovieSceneEventChannel", ref _ScriptStructPtr);
	}

	public FMovieSceneEventChannel()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMovieSceneEventChannel(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMovieSceneEventChannel(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMovieSceneEventChannel(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMovieSceneEventChannel(Pointer, MemoryOwner);
	}
}
