#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieSceneSection")]
[UnrealStructLayout(320, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 320)]
public abstract class UMovieSceneSection : UMovieSceneSignedObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetRowIndex_FunctionParams
	{
		[FieldOffset(0)]
		public int NewRowIndex;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetPreRollFrames_FunctionParams
	{
		[FieldOffset(0)]
		public int InPreRollFrames;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetPostRollFrames_FunctionParams
	{
		[FieldOffset(0)]
		public int InPostRollFrames;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetOverlapPriority_FunctionParams
	{
		[FieldOffset(0)]
		public int NewPriority;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetIsLocked_FunctionParams
	{
		[FieldOffset(0)]
		public bool bInIsLocked;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetIsActive_FunctionParams
	{
		[FieldOffset(0)]
		public bool bInIsActive;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetCompletionMode_FunctionParams
	{
		[FieldOffset(0)]
		public EMovieSceneCompletionMode InCompletionMode;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsLocked_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsActive_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetStartFrame_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetRowIndex_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetPreRollFrames_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetPostRollFrames_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetOverlapPriority_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetEndFrame_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetCompletionMode_FunctionParams
	{
		[FieldOffset(0)]
		public EMovieSceneCompletionMode __Result;
	}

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

	private static nint __SetRowIndex_NativeFunctionPtr;

	private static nint __SetPreRollFrames_NativeFunctionPtr;

	private static nint __SetPostRollFrames_NativeFunctionPtr;

	private static nint __SetOverlapPriority_NativeFunctionPtr;

	private static nint __SetIsLocked_NativeFunctionPtr;

	private static nint __SetIsActive_NativeFunctionPtr;

	private static nint __SetCompletionMode_NativeFunctionPtr;

	private static nint __IsLocked_NativeFunctionPtr;

	private static nint __IsActive_NativeFunctionPtr;

	private static nint __GetStartFrame_NativeFunctionPtr;

	private static nint __GetRowIndex_NativeFunctionPtr;

	private static nint __GetPreRollFrames_NativeFunctionPtr;

	private static nint __GetPostRollFrames_NativeFunctionPtr;

	private static nint __GetOverlapPriority_NativeFunctionPtr;

	private static nint __GetEndFrame_NativeFunctionPtr;

	private static nint __GetCompletionMode_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe void SetRowIndex(int NewRowIndex)
	{
		__SetRowIndex_FunctionParams* ptr = (__SetRowIndex_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetRowIndex_NativeFunctionPtr, ptr);
		ptr->NewRowIndex = NewRowIndex;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetRowIndex_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetPreRollFrames(int InPreRollFrames)
	{
		__SetPreRollFrames_FunctionParams* ptr = (__SetPreRollFrames_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetPreRollFrames_NativeFunctionPtr, ptr);
		ptr->InPreRollFrames = InPreRollFrames;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetPreRollFrames_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetPostRollFrames(int InPostRollFrames)
	{
		__SetPostRollFrames_FunctionParams* ptr = (__SetPostRollFrames_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetPostRollFrames_NativeFunctionPtr, ptr);
		ptr->InPostRollFrames = InPostRollFrames;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetPostRollFrames_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetOverlapPriority(int NewPriority)
	{
		__SetOverlapPriority_FunctionParams* ptr = (__SetOverlapPriority_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetOverlapPriority_NativeFunctionPtr, ptr);
		ptr->NewPriority = NewPriority;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetOverlapPriority_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetIsLocked(bool bInIsLocked)
	{
		__SetIsLocked_FunctionParams* ptr = (__SetIsLocked_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetIsLocked_NativeFunctionPtr, ptr);
		ptr->bInIsLocked = bInIsLocked;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetIsLocked_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetIsActive(bool bInIsActive)
	{
		__SetIsActive_FunctionParams* ptr = (__SetIsActive_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetIsActive_NativeFunctionPtr, ptr);
		ptr->bInIsActive = bInIsActive;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetIsActive_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetCompletionMode(EMovieSceneCompletionMode InCompletionMode)
	{
		__SetCompletionMode_FunctionParams* ptr = (__SetCompletionMode_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetCompletionMode_NativeFunctionPtr, ptr);
		ptr->InCompletionMode = InCompletionMode;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetCompletionMode_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe bool IsLocked()
	{
		__IsLocked_FunctionParams* ptr = (__IsLocked_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsLocked_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __IsLocked_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool IsActive()
	{
		__IsActive_FunctionParams* ptr = (__IsActive_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsActive_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __IsActive_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe FFrameNumberRangeBound GetStartFrame()
	{
		__GetStartFrame_FunctionParams* ptr = (__GetStartFrame_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStartFrame_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetStartFrame_NativeFunctionPtr, ptr);
		return new FFrameNumberRangeBound((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe int GetRowIndex()
	{
		__GetRowIndex_FunctionParams* ptr = (__GetRowIndex_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetRowIndex_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetRowIndex_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe int GetPreRollFrames()
	{
		__GetPreRollFrames_FunctionParams* ptr = (__GetPreRollFrames_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetPreRollFrames_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetPreRollFrames_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe int GetPostRollFrames()
	{
		__GetPostRollFrames_FunctionParams* ptr = (__GetPostRollFrames_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetPostRollFrames_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetPostRollFrames_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe int GetOverlapPriority()
	{
		__GetOverlapPriority_FunctionParams* ptr = (__GetOverlapPriority_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetOverlapPriority_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetOverlapPriority_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe FFrameNumberRangeBound GetEndFrame()
	{
		__GetEndFrame_FunctionParams* ptr = (__GetEndFrame_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetEndFrame_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetEndFrame_NativeFunctionPtr, ptr);
		return new FFrameNumberRangeBound((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe EMovieSceneCompletionMode GetCompletionMode()
	{
		__GetCompletionMode_FunctionParams* ptr = (__GetCompletionMode_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetCompletionMode_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetCompletionMode_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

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
