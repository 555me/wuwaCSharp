#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SequenceDialogue.MovieSceneQteParams")]
[UnrealStructLayout(224, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 224)]
public class FMovieSceneQteParams : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/SequenceDialogue.MovieSceneQteParams";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_QteId;

	internal static int __PropertyOffset_IsGroupQte;

	internal static int __PropertyOffset_SubtitleId;

	internal static int __PropertyOffset_AttachActor;

	private FMovieSceneObjectBindingID? _AttachActor;

	internal static int __PropertyOffset_IsUpdateWithProgress;

	internal static int __PropertyOffset_LevelSequence;

	internal static int __PropertyOffset_SpineInfo;

	private FQteSpineInfo? _SpineInfo;

	internal static int __PropertyOffset_SubQteParams;

	private TArray<FMovieSceneSubQteParams>? _SubQteParams;

	public unsafe int QteId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_QteId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_QteId) = value;
		}
	}

	public unsafe bool IsGroupQte
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsGroupQte);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsGroupQte) = value;
		}
	}

	public unsafe int SubtitleId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SubtitleId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SubtitleId) = value;
		}
	}

	public FMovieSceneObjectBindingID AttachActor
	{
		get
		{
			FastCheckIsValid();
			return _AttachActor ?? (_AttachActor = new FMovieSceneObjectBindingID(NativePtr + __PropertyOffset_AttachActor, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMovieSceneObjectBindingID.StaticStruct(), NativePtr + __PropertyOffset_AttachActor, value.NativePtr);
		}
	}

	public unsafe bool IsUpdateWithProgress
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsUpdateWithProgress);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsUpdateWithProgress) = value;
		}
	}

	public unsafe ULevelSequence? LevelSequence
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULevelSequence>((void**)(NativePtr + __PropertyOffset_LevelSequence));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_LevelSequence), value);
		}
	}

	public FQteSpineInfo SpineInfo
	{
		get
		{
			FastCheckIsValid();
			return _SpineInfo ?? (_SpineInfo = new FQteSpineInfo(NativePtr + __PropertyOffset_SpineInfo, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FQteSpineInfo.StaticStruct(), NativePtr + __PropertyOffset_SpineInfo, value.NativePtr);
		}
	}

	public TArray<FMovieSceneSubQteParams> SubQteParams
	{
		get
		{
			FastCheckIsValid();
			return _SubQteParams ?? (_SubQteParams = new TArray<FMovieSceneSubQteParams>(NativePtr + __PropertyOffset_SubQteParams, MemoryOwner ?? this));
		}
		set
		{
			SubQteParams.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/SequenceDialogue.MovieSceneQteParams", ref _ScriptStructPtr);
	}

	public FMovieSceneQteParams()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMovieSceneQteParams(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMovieSceneQteParams(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMovieSceneQteParams(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMovieSceneQteParams(Pointer, MemoryOwner);
	}
}
