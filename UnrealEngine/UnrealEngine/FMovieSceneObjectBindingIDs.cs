#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieSceneObjectBindingIDs")]
[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 16)]
public class FMovieSceneObjectBindingIDs : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/MovieScene.MovieSceneObjectBindingIDs";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_IDs;

	private TArray<FMovieSceneObjectBindingID>? _IDs;

	public TArray<FMovieSceneObjectBindingID> IDs
	{
		get
		{
			FastCheckIsValid();
			return _IDs ?? (_IDs = new TArray<FMovieSceneObjectBindingID>(NativePtr + __PropertyOffset_IDs, MemoryOwner ?? this));
		}
		set
		{
			IDs.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/MovieScene.MovieSceneObjectBindingIDs", ref _ScriptStructPtr);
	}

	public FMovieSceneObjectBindingIDs()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMovieSceneObjectBindingIDs(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMovieSceneObjectBindingIDs(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMovieSceneObjectBindingIDs(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMovieSceneObjectBindingIDs(Pointer, MemoryOwner);
	}
}
