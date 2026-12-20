#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SequenceDialogue.MovieSceneSubQteParams")]
[UnrealStructLayout(128, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 128)]
public class FMovieSceneSubQteParams : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/SequenceDialogue.MovieSceneSubQteParams";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_SubQteId;

	internal static int __PropertyOffset_SpineInfo;

	private FQteSpineInfo? _SpineInfo;

	public unsafe int SubQteId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SubQteId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SubQteId) = value;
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

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/SequenceDialogue.MovieSceneSubQteParams", ref _ScriptStructPtr);
	}

	public FMovieSceneSubQteParams()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMovieSceneSubQteParams(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMovieSceneSubQteParams(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMovieSceneSubQteParams(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMovieSceneSubQteParams(Pointer, MemoryOwner);
	}
}
