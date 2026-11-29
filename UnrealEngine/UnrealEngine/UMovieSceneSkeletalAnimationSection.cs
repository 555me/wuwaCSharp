#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieSceneTracks.MovieSceneSkeletalAnimationSection")]
[UnrealStructLayout(832, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 832)]
public class UMovieSceneSkeletalAnimationSection : UMovieSceneSection, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieSceneTracks.MovieSceneSkeletalAnimationSection";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Params;

	private FMovieSceneSkeletalAnimationParams? _Params;

	internal static int __PropertyOffset_AnimSequence_DEPRECATED;

	internal static int __PropertyOffset_Animation_DEPRECATED;

	internal static int __PropertyOffset_StartOffset_DEPRECATED;

	internal static int __PropertyOffset_EndOffset_DEPRECATED;

	internal static int __PropertyOffset_PlayRate_DEPRECATED;

	internal static int __PropertyOffset_bReverse_DEPRECATED;

	internal static byte __PropertyMask_bReverse_DEPRECATED;

	internal static int __PropertyOffset_SlotName_DEPRECATED;

	internal static int __PropertyOffset_StartLocationOffset;

	internal static int __PropertyOffset_StartRotationOffset;

	internal static int __PropertyOffset_bMatchWithPrevious;

	internal static int __PropertyOffset_MatchedBoneName;

	internal static int __PropertyOffset_MatchedLocationOffset;

	internal static int __PropertyOffset_MatchedRotationOffset;

	internal static int __PropertyOffset_bMatchTranslation;

	internal static int __PropertyOffset_bMatchIncludeZHeight;

	internal static int __PropertyOffset_bMatchRotationYaw;

	internal static int __PropertyOffset_bMatchRotationPitch;

	internal static int __PropertyOffset_bMatchRotationRoll;

	internal static int __PropertyOffset_bMatchConnectedFrame;

	public FMovieSceneSkeletalAnimationParams Params
	{
		get
		{
			FastCheckIsValid();
			return _Params ?? (_Params = new FMovieSceneSkeletalAnimationParams(NativePtr + __PropertyOffset_Params, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMovieSceneSkeletalAnimationParams.StaticStruct(), NativePtr + __PropertyOffset_Params, value.NativePtr);
		}
	}

	public unsafe UAnimSequence? AnimSequence_DEPRECATED
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimSequence>((void**)(NativePtr + __PropertyOffset_AnimSequence_DEPRECATED));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AnimSequence_DEPRECATED), value);
		}
	}

	public unsafe UAnimSequenceBase? Animation_DEPRECATED
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimSequenceBase>((void**)(NativePtr + __PropertyOffset_Animation_DEPRECATED));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Animation_DEPRECATED), value);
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

	public unsafe float PlayRate_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PlayRate_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PlayRate_DEPRECATED) = value;
		}
	}

	public unsafe bool bReverse_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bReverse_DEPRECATED) & __PropertyMask_bReverse_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bReverse_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bReverse_DEPRECATED) & ~__PropertyMask_bReverse_DEPRECATED) | (value ? __PropertyMask_bReverse_DEPRECATED : 0));
		}
	}

	public unsafe FName SlotName_DEPRECATED
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_SlotName_DEPRECATED);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_SlotName_DEPRECATED) = value;
		}
	}

	public unsafe FVector StartLocationOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_StartLocationOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_StartLocationOffset) = value;
		}
	}

	public unsafe FRotator StartRotationOffset
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_StartRotationOffset);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_StartRotationOffset) = value;
		}
	}

	public unsafe bool bMatchWithPrevious
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bMatchWithPrevious);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bMatchWithPrevious) = value;
		}
	}

	public unsafe FName MatchedBoneName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_MatchedBoneName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_MatchedBoneName) = value;
		}
	}

	public unsafe FVector MatchedLocationOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_MatchedLocationOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_MatchedLocationOffset) = value;
		}
	}

	public unsafe FRotator MatchedRotationOffset
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_MatchedRotationOffset);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_MatchedRotationOffset) = value;
		}
	}

	public unsafe bool bMatchTranslation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bMatchTranslation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bMatchTranslation) = value;
		}
	}

	public unsafe bool bMatchIncludeZHeight
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bMatchIncludeZHeight);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bMatchIncludeZHeight) = value;
		}
	}

	public unsafe bool bMatchRotationYaw
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bMatchRotationYaw);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bMatchRotationYaw) = value;
		}
	}

	public unsafe bool bMatchRotationPitch
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bMatchRotationPitch);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bMatchRotationPitch) = value;
		}
	}

	public unsafe bool bMatchRotationRoll
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bMatchRotationRoll);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bMatchRotationRoll) = value;
		}
	}

	public unsafe bool bMatchConnectedFrame
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bMatchConnectedFrame);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bMatchConnectedFrame) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneSkeletalAnimationSection()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneSkeletalAnimationSection(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMovieSceneSkeletalAnimationSection()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MovieSceneTracks.MovieSceneSkeletalAnimationSection");
	}

	protected UMovieSceneSkeletalAnimationSection(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
