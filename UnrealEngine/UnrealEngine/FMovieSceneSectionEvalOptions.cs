using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieSceneSectionEvalOptions")]
[UnrealStructLayout(2, 1, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 2)]
public class FMovieSceneSectionEvalOptions : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/MovieScene.MovieSceneSectionEvalOptions";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bCanEditCompletionMode;

	internal static int __PropertyOffset_CompletionMode;

	public unsafe bool bCanEditCompletionMode
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCanEditCompletionMode);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCanEditCompletionMode) = value;
		}
	}

	public unsafe EMovieSceneCompletionMode CompletionMode
	{
		get
		{
			return *(EMovieSceneCompletionMode*)(NativePtr + __PropertyOffset_CompletionMode);
		}
		set
		{
			*(EMovieSceneCompletionMode*)(NativePtr + __PropertyOffset_CompletionMode) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/MovieScene.MovieSceneSectionEvalOptions", ref _ScriptStructPtr);
	}

	public FMovieSceneSectionEvalOptions()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMovieSceneSectionEvalOptions(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMovieSceneSectionEvalOptions(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMovieSceneSectionEvalOptions(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMovieSceneSectionEvalOptions(Pointer, MemoryOwner);
	}
}
