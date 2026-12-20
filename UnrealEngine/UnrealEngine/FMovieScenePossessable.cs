#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieScenePossessable")]
[UnrealStructLayout(112, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 112)]
public class FMovieScenePossessable : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/MovieScene.MovieScenePossessable";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Tags;

	private TArray<FName>? _Tags;

	internal static int __PropertyOffset_Guid;

	internal static int __PropertyOffset_Name;

	internal static int __PropertyOffset_ParentGuid;

	public TArray<FName> Tags
	{
		get
		{
			FastCheckIsValid();
			return _Tags ?? (_Tags = new TArray<FName>(NativePtr + __PropertyOffset_Tags, MemoryOwner ?? this));
		}
		set
		{
			Tags.CopyAssign(value);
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

	public unsafe string Name
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Name));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Name), value);
		}
	}

	public unsafe FGuid ParentGuid
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_ParentGuid);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_ParentGuid) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/MovieScene.MovieScenePossessable", ref _ScriptStructPtr);
	}

	public FMovieScenePossessable()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMovieScenePossessable(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMovieScenePossessable(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMovieScenePossessable(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMovieScenePossessable(Pointer, MemoryOwner);
	}
}
