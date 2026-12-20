#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieSceneSectionParameters")]
[UnrealStructLayout(36, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 36)]
public class FMovieSceneSectionParameters : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/MovieScene.MovieSceneSectionParameters";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_StartFrameOffset;

	private FFrameNumber? _StartFrameOffset;

	internal static int __PropertyOffset_bCanLoop;

	internal static int __PropertyOffset_EndFrameOffset;

	private FFrameNumber? _EndFrameOffset;

	internal static int __PropertyOffset_FirstLoopStartFrameOffset;

	private FFrameNumber? _FirstLoopStartFrameOffset;

	internal static int __PropertyOffset_TimeScale;

	internal static int __PropertyOffset_HierarchicalBias;

	internal static int __PropertyOffset_StartOffset_DEPRECATED;

	internal static int __PropertyOffset_PrerollTime_DEPRECATED;

	internal static int __PropertyOffset_PostrollTime_DEPRECATED;

	public FFrameNumber StartFrameOffset
	{
		get
		{
			FastCheckIsValid();
			return _StartFrameOffset ?? (_StartFrameOffset = new FFrameNumber(NativePtr + __PropertyOffset_StartFrameOffset, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FFrameNumber.StaticStruct(), NativePtr + __PropertyOffset_StartFrameOffset, value.NativePtr);
		}
	}

	public unsafe bool bCanLoop
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCanLoop);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCanLoop) = value;
		}
	}

	public FFrameNumber EndFrameOffset
	{
		get
		{
			FastCheckIsValid();
			return _EndFrameOffset ?? (_EndFrameOffset = new FFrameNumber(NativePtr + __PropertyOffset_EndFrameOffset, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FFrameNumber.StaticStruct(), NativePtr + __PropertyOffset_EndFrameOffset, value.NativePtr);
		}
	}

	public FFrameNumber FirstLoopStartFrameOffset
	{
		get
		{
			FastCheckIsValid();
			return _FirstLoopStartFrameOffset ?? (_FirstLoopStartFrameOffset = new FFrameNumber(NativePtr + __PropertyOffset_FirstLoopStartFrameOffset, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FFrameNumber.StaticStruct(), NativePtr + __PropertyOffset_FirstLoopStartFrameOffset, value.NativePtr);
		}
	}

	public unsafe float TimeScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TimeScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TimeScale) = value;
		}
	}

	public unsafe int HierarchicalBias
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_HierarchicalBias);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_HierarchicalBias) = value;
		}
	}

	public unsafe float StartOffset_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StartOffset_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StartOffset_DEPRECATED) = value;
		}
	}

	public unsafe float PrerollTime_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PrerollTime_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PrerollTime_DEPRECATED) = value;
		}
	}

	public unsafe float PostrollTime_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PostrollTime_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PostrollTime_DEPRECATED) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/MovieScene.MovieSceneSectionParameters", ref _ScriptStructPtr);
	}

	public FMovieSceneSectionParameters()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMovieSceneSectionParameters(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMovieSceneSectionParameters(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMovieSceneSectionParameters(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMovieSceneSectionParameters(Pointer, MemoryOwner);
	}
}
