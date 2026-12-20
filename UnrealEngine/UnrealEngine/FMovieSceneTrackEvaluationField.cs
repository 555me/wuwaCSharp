#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieSceneTrackEvaluationField")]
[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 16)]
public class FMovieSceneTrackEvaluationField : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/MovieScene.MovieSceneTrackEvaluationField";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Entries;

	private TArray<FMovieSceneTrackEvaluationFieldEntry>? _Entries;

	public TArray<FMovieSceneTrackEvaluationFieldEntry> Entries
	{
		get
		{
			FastCheckIsValid();
			return _Entries ?? (_Entries = new TArray<FMovieSceneTrackEvaluationFieldEntry>(NativePtr + __PropertyOffset_Entries, MemoryOwner ?? this));
		}
		set
		{
			Entries.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/MovieScene.MovieSceneTrackEvaluationField", ref _ScriptStructPtr);
	}

	public FMovieSceneTrackEvaluationField()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMovieSceneTrackEvaluationField(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMovieSceneTrackEvaluationField(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMovieSceneTrackEvaluationField(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMovieSceneTrackEvaluationField(Pointer, MemoryOwner);
	}
}
