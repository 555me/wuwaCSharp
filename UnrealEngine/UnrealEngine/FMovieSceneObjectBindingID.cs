using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[HasGetTypeHash]
[UnrealObjectPath("/Script/MovieScene.MovieSceneObjectBindingID")]
[UnrealStructLayout(24, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FMovieSceneObjectBindingID : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/MovieScene.MovieSceneObjectBindingID";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_SequenceID;

	internal static int __PropertyOffset_Guid;

	public unsafe int SequenceID
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SequenceID);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SequenceID) = value;
		}
	}

	public unsafe FGuid Guid
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_Guid);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_Guid) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/MovieScene.MovieSceneObjectBindingID", ref _ScriptStructPtr);
	}

	public FMovieSceneObjectBindingID()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMovieSceneObjectBindingID(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMovieSceneObjectBindingID(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMovieSceneObjectBindingID(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMovieSceneObjectBindingID(Pointer, MemoryOwner);
	}
}
