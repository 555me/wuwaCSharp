#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieSceneTrackEvaluationFieldEntry")]
[UnrealStructLayout(32, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 32)]
public class FMovieSceneTrackEvaluationFieldEntry : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/MovieScene.MovieSceneTrackEvaluationFieldEntry";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Section;

	internal static int __PropertyOffset_Range;

	private FFrameNumberRange? _Range;

	internal static int __PropertyOffset_ForcedTime;

	private FFrameNumber? _ForcedTime;

	internal static int __PropertyOffset_LegacySortOrder;

	public unsafe UMovieSceneSection? Section
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMovieSceneSection>((void**)(NativePtr + __PropertyOffset_Section));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Section), value);
		}
	}

	public FFrameNumberRange Range
	{
		get
		{
			FastCheckIsValid();
			return _Range ?? (_Range = new FFrameNumberRange(NativePtr + __PropertyOffset_Range, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FFrameNumberRange.StaticStruct(), NativePtr + __PropertyOffset_Range, value.NativePtr);
		}
	}

	public FFrameNumber ForcedTime
	{
		get
		{
			FastCheckIsValid();
			return _ForcedTime ?? (_ForcedTime = new FFrameNumber(NativePtr + __PropertyOffset_ForcedTime, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FFrameNumber.StaticStruct(), NativePtr + __PropertyOffset_ForcedTime, value.NativePtr);
		}
	}

	public unsafe short LegacySortOrder
	{
		get
		{
			return *(short*)(NativePtr + __PropertyOffset_LegacySortOrder);
		}
		set
		{
			*(short*)(NativePtr + __PropertyOffset_LegacySortOrder) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/MovieScene.MovieSceneTrackEvaluationFieldEntry", ref _ScriptStructPtr);
	}

	public FMovieSceneTrackEvaluationFieldEntry()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMovieSceneTrackEvaluationFieldEntry(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMovieSceneTrackEvaluationFieldEntry(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMovieSceneTrackEvaluationFieldEntry(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMovieSceneTrackEvaluationFieldEntry(Pointer, MemoryOwner);
	}
}
