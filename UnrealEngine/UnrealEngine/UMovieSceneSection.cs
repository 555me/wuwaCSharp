#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieSceneSection")]
[UnrealStructLayout(320, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 320)]
public abstract class UMovieSceneSection : UMovieSceneSignedObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieScene.MovieSceneSection";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_EvalOptions;

	private FMovieSceneSectionEvalOptions? _EvalOptions;

	internal static int __PropertyOffset_PreRollFrames;

	private FFrameNumber? _PreRollFrames;

	internal static int __PropertyOffset_PostRollFrames;

	private FFrameNumber? _PostRollFrames;

	internal static int __PropertyOffset_RowIndex;

	internal static int __PropertyOffset_OverlapPriority;

	internal static int __PropertyOffset_bIsActive;

	internal static byte __PropertyMask_bIsActive;

	internal static int __PropertyOffset_bIsLocked;

	internal static byte __PropertyMask_bIsLocked;

	internal static int __PropertyOffset_StartTime_DEPRECATED;

	internal static int __PropertyOffset_EndTime_DEPRECATED;

	internal static int __PropertyOffset_PreRollTime_DEPRECATED;

	internal static int __PropertyOffset_PostRollTime_DEPRECATED;

	internal static int __PropertyOffset_bIsInfinite_DEPRECATED;

	internal static byte __PropertyMask_bIsInfinite_DEPRECATED;

	internal static int __PropertyOffset_bSupportsInfiniteRange;

	public FMovieSceneSectionEvalOptions EvalOptions
	{
		get
		{
			FastCheckIsValid();
			return _EvalOptions ?? (_EvalOptions = new FMovieSceneSectionEvalOptions(NativePtr + __PropertyOffset_EvalOptions, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMovieSceneSectionEvalOptions.StaticStruct(), NativePtr + __PropertyOffset_EvalOptions, value.NativePtr);
		}
	}

	public FFrameNumber PreRollFrames
	{
		get
		{
			FastCheckIsValid();
			return _PreRollFrames ?? (_PreRollFrames = new FFrameNumber(NativePtr + __PropertyOffset_PreRollFrames, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FFrameNumber.StaticStruct(), NativePtr + __PropertyOffset_PreRollFrames, value.NativePtr);
		}
	}

	public FFrameNumber PostRollFrames
	{
		get
		{
			FastCheckIsValid();
			return _PostRollFrames ?? (_PostRollFrames = new FFrameNumber(NativePtr + __PropertyOffset_PostRollFrames, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FFrameNumber.StaticStruct(), NativePtr + __PropertyOffset_PostRollFrames, value.NativePtr);
		}
	}

	public unsafe int RowIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_RowIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_RowIndex) = value;
		}
	}

	public unsafe int OverlapPriority
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_OverlapPriority);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_OverlapPriority) = value;
		}
	}

	public unsafe bool bIsActive
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsActive) & __PropertyMask_bIsActive) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsActive) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsActive) & ~__PropertyMask_bIsActive) | (value ? __PropertyMask_bIsActive : 0));
		}
	}

	public unsafe bool bIsLocked
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsLocked) & __PropertyMask_bIsLocked) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsLocked) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsLocked) & ~__PropertyMask_bIsLocked) | (value ? __PropertyMask_bIsLocked : 0));
		}
	}

	public unsafe float StartTime_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StartTime_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StartTime_DEPRECATED) = value;
		}
	}

	public unsafe float EndTime_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_EndTime_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_EndTime_DEPRECATED) = value;
		}
	}

	public unsafe float PreRollTime_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PreRollTime_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PreRollTime_DEPRECATED) = value;
		}
	}

	public unsafe float PostRollTime_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PostRollTime_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PostRollTime_DEPRECATED) = value;
		}
	}

	public unsafe bool bIsInfinite_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsInfinite_DEPRECATED) & __PropertyMask_bIsInfinite_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsInfinite_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsInfinite_DEPRECATED) & ~__PropertyMask_bIsInfinite_DEPRECATED) | (value ? __PropertyMask_bIsInfinite_DEPRECATED : 0));
		}
	}

	public unsafe bool bSupportsInfiniteRange
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSupportsInfiniteRange);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSupportsInfiniteRange) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void SetRowIndex(int NewRowIndex)
	{
		__SetRowIndex_Internal(NativePtr, NewRowIndex);
	}

	public void SetPreRollFrames(int InPreRollFrames)
	{
		__SetPreRollFrames_Internal(NativePtr, InPreRollFrames);
	}

	public void SetPostRollFrames(int InPostRollFrames)
	{
		__SetPostRollFrames_Internal(NativePtr, InPostRollFrames);
	}

	public void SetOverlapPriority(int NewPriority)
	{
		__SetOverlapPriority_Internal(NativePtr, NewPriority);
	}

	public void SetIsLocked(bool bInIsLocked)
	{
		__SetIsLocked_Internal(NativePtr, bInIsLocked);
	}

	public void SetIsActive(bool bInIsActive)
	{
		__SetIsActive_Internal(NativePtr, bInIsActive);
	}

	public void SetCompletionMode(EMovieSceneCompletionMode InCompletionMode)
	{
		__SetCompletionMode_Internal(NativePtr, InCompletionMode);
	}

	public bool IsLocked()
	{
		return __IsLocked_Internal(NativePtr);
	}

	public bool IsActive()
	{
		return __IsActive_Internal(NativePtr);
	}

	public FFrameNumberRangeBound GetStartFrame()
	{
		return new FFrameNumberRangeBound(__GetStartFrame_Internal(NativePtr), null);
	}

	public int GetRowIndex()
	{
		return __GetRowIndex_Internal(NativePtr);
	}

	public int GetPreRollFrames()
	{
		return __GetPreRollFrames_Internal(NativePtr);
	}

	public int GetPostRollFrames()
	{
		return __GetPostRollFrames_Internal(NativePtr);
	}

	public int GetOverlapPriority()
	{
		return __GetOverlapPriority_Internal(NativePtr);
	}

	public FFrameNumberRangeBound GetEndFrame()
	{
		return new FFrameNumberRangeBound(__GetEndFrame_Internal(NativePtr), null);
	}

	public EMovieSceneCompletionMode GetCompletionMode()
	{
		return __GetCompletionMode_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRowIndex_Internal(nint @this, int NewRowIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPreRollFrames_Internal(nint @this, int InPreRollFrames);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPostRollFrames_Internal(nint @this, int InPostRollFrames);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOverlapPriority_Internal(nint @this, int NewPriority);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsLocked_Internal(nint @this, bool bInIsLocked);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsActive_Internal(nint @this, bool bInIsActive);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCompletionMode_Internal(nint @this, EMovieSceneCompletionMode InCompletionMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsLocked_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsActive_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetStartFrame_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetRowIndex_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetPreRollFrames_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetPostRollFrames_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetOverlapPriority_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetEndFrame_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EMovieSceneCompletionMode __GetCompletionMode_Internal(nint @this);

	static UMovieSceneSection()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MovieScene.MovieSceneSection");
	}

	protected UMovieSceneSection()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UMovieSceneSection(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
