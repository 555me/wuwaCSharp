#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieSceneTracks.MovieSceneSkeletalAnimationParams")]
[UnrealStructLayout(264, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 264)]
public class FMovieSceneSkeletalAnimationParams : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/MovieSceneTracks.MovieSceneSkeletalAnimationParams";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Animation;

	internal static int __PropertyOffset_FirstLoopStartFrameOffset;

	private FFrameNumber? _FirstLoopStartFrameOffset;

	internal static int __PropertyOffset_StartFrameOffset;

	private FFrameNumber? _StartFrameOffset;

	internal static int __PropertyOffset_EndFrameOffset;

	private FFrameNumber? _EndFrameOffset;

	internal static int __PropertyOffset_PlayRate;

	internal static int __PropertyOffset_bReverse;

	internal static byte __PropertyMask_bReverse;

	internal static int __PropertyOffset_SlotName;

	internal static int __PropertyOffset_Weight;

	private FMovieSceneFloatChannel? _Weight;

	internal static int __PropertyOffset_bSkipAnimNotifiers;

	internal static int __PropertyOffset_bForceCustomMode;

	internal static int __PropertyOffset_StartOffset_DEPRECATED;

	internal static int __PropertyOffset_EndOffset_DEPRECATED;

	internal static int __PropertyOffset_KuroAnimLinkTag;

	internal static int __PropertyOffset_bAnimLoop;

	internal static int __PropertyOffset_bAnimMatch;

	internal static int __PropertyOffset_AnimMatchAngle;

	internal static int __PropertyOffset_bForceResetWeight;

	internal static int __PropertyOffset_bLockAnimFrameRate;

	internal static int __PropertyOffset_LockedAnimFrameRate;

	internal static int __PropertyOffset_bLockRootMotionFrameRate;

	public unsafe UAnimSequenceBase? Animation
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimSequenceBase>((void**)(NativePtr + __PropertyOffset_Animation));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Animation), value);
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

	public unsafe float PlayRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PlayRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PlayRate) = value;
		}
	}

	public unsafe bool bReverse
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bReverse) & __PropertyMask_bReverse) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bReverse) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bReverse) & ~__PropertyMask_bReverse) | (value ? __PropertyMask_bReverse : 0));
		}
	}

	public unsafe FName SlotName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_SlotName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_SlotName) = value;
		}
	}

	public FMovieSceneFloatChannel Weight
	{
		get
		{
			FastCheckIsValid();
			return _Weight ?? (_Weight = new FMovieSceneFloatChannel(NativePtr + __PropertyOffset_Weight, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMovieSceneFloatChannel.StaticStruct(), NativePtr + __PropertyOffset_Weight, value.NativePtr);
		}
	}

	public unsafe bool bSkipAnimNotifiers
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSkipAnimNotifiers);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSkipAnimNotifiers) = value;
		}
	}

	public unsafe bool bForceCustomMode
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bForceCustomMode);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bForceCustomMode) = value;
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

	public unsafe float EndOffset_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_EndOffset_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_EndOffset_DEPRECATED) = value;
		}
	}

	public unsafe FName KuroAnimLinkTag
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_KuroAnimLinkTag);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_KuroAnimLinkTag) = value;
		}
	}

	public unsafe bool bAnimLoop
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAnimLoop);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAnimLoop) = value;
		}
	}

	public unsafe bool bAnimMatch
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAnimMatch);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAnimMatch) = value;
		}
	}

	public unsafe float AnimMatchAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AnimMatchAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AnimMatchAngle) = value;
		}
	}

	public unsafe bool bForceResetWeight
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bForceResetWeight);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bForceResetWeight) = value;
		}
	}

	public unsafe bool bLockAnimFrameRate
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bLockAnimFrameRate);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bLockAnimFrameRate) = value;
		}
	}

	public unsafe float LockedAnimFrameRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LockedAnimFrameRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LockedAnimFrameRate) = value;
		}
	}

	public unsafe bool bLockRootMotionFrameRate
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bLockRootMotionFrameRate);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bLockRootMotionFrameRate) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/MovieSceneTracks.MovieSceneSkeletalAnimationParams", ref _ScriptStructPtr);
	}

	public FMovieSceneSkeletalAnimationParams()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMovieSceneSkeletalAnimationParams(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMovieSceneSkeletalAnimationParams(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMovieSceneSkeletalAnimationParams(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMovieSceneSkeletalAnimationParams(Pointer, MemoryOwner);
	}
}
