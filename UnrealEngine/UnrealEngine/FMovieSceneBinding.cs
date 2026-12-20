#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieSceneBinding")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 56)]
public class FMovieSceneBinding : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/MovieScene.MovieSceneBinding";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ObjectGuid;

	internal static int __PropertyOffset_BindingName;

	internal static int __PropertyOffset_Tracks;

	private TArray<UMovieSceneTrack>? _Tracks;

	public unsafe FGuid ObjectGuid
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_ObjectGuid);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_ObjectGuid) = value;
		}
	}

	public unsafe string BindingName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_BindingName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_BindingName), value);
		}
	}

	public TArray<UMovieSceneTrack> Tracks
	{
		get
		{
			FastCheckIsValid();
			return _Tracks ?? (_Tracks = new TArray<UMovieSceneTrack>(NativePtr + __PropertyOffset_Tracks, MemoryOwner ?? this));
		}
		set
		{
			Tracks.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/MovieScene.MovieSceneBinding", ref _ScriptStructPtr);
	}

	public FMovieSceneBinding()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMovieSceneBinding(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMovieSceneBinding(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMovieSceneBinding(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMovieSceneBinding(Pointer, MemoryOwner);
	}
}
