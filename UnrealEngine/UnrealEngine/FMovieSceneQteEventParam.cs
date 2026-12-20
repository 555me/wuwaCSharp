#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SequenceDialogue.MovieSceneQteEventParam")]
[UnrealStructLayout(184, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 184)]
public class FMovieSceneQteEventParam : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/SequenceDialogue.MovieSceneQteEventParam";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_QteId;

	internal static int __PropertyOffset_SubtitleId;

	internal static int __PropertyOffset_AttachActor;

	internal static int __PropertyOffset_IsGroupQte;

	internal static int __PropertyOffset_IsTriggerType;

	internal static int __PropertyOffset_StartFrame;

	private FFrameTime? _StartFrame;

	internal static int __PropertyOffset_EndFrame;

	private FFrameTime? _EndFrame;

	internal static int __PropertyOffset_SpineInfo;

	private FQteSpineInfo? _SpineInfo;

	internal static int __PropertyOffset_IsUpdateWithProgress;

	internal static int __PropertyOffset_NeedPauseSequence;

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

	public unsafe AActor? AttachActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_AttachActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AttachActor), value);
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

	public unsafe bool IsTriggerType
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsTriggerType);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsTriggerType) = value;
		}
	}

	public FFrameTime StartFrame
	{
		get
		{
			FastCheckIsValid();
			return _StartFrame ?? (_StartFrame = new FFrameTime(NativePtr + __PropertyOffset_StartFrame, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FFrameTime.StaticStruct(), NativePtr + __PropertyOffset_StartFrame, value.NativePtr);
		}
	}

	public FFrameTime EndFrame
	{
		get
		{
			FastCheckIsValid();
			return _EndFrame ?? (_EndFrame = new FFrameTime(NativePtr + __PropertyOffset_EndFrame, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FFrameTime.StaticStruct(), NativePtr + __PropertyOffset_EndFrame, value.NativePtr);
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

	public unsafe bool NeedPauseSequence
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_NeedPauseSequence);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_NeedPauseSequence) = value;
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
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/SequenceDialogue.MovieSceneQteEventParam", ref _ScriptStructPtr);
	}

	public FMovieSceneQteEventParam()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMovieSceneQteEventParam(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMovieSceneQteEventParam(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMovieSceneQteEventParam(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMovieSceneQteEventParam(Pointer, MemoryOwner);
	}
}
