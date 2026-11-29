#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieSceneTracks.MovieSceneMechanismEventChannel")]
[UnrealStructLayout(136, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 136)]
public class FMovieSceneMechanismEventChannel : FMovieSceneChannel, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieSceneTracks.MovieSceneMechanismEventChannel";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_KeyTimes;

	private TArray<FFrameNumber>? _KeyTimes;

	internal static int __PropertyOffset_KeyValues;

	private TArray<FMovieSceneMechanismEvent>? _KeyValues;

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

	public TArray<FMovieSceneMechanismEvent> KeyValues
	{
		get
		{
			FastCheckIsValid();
			return _KeyValues ?? (_KeyValues = new TArray<FMovieSceneMechanismEvent>(NativePtr + __PropertyOffset_KeyValues, MemoryOwner ?? this));
		}
		set
		{
			KeyValues.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/MovieSceneTracks.MovieSceneMechanismEventChannel", ref _ScriptStructPtr);
	}

	public FMovieSceneMechanismEventChannel()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMovieSceneMechanismEventChannel(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMovieSceneMechanismEventChannel(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMovieSceneMechanismEventChannel(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMovieSceneMechanismEventChannel(Pointer, MemoryOwner);
	}
}
