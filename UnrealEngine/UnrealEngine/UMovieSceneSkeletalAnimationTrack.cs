#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieSceneTracks.MovieSceneSkeletalAnimationTrack")]
[UnrealStructLayout(320, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 320)]
public class UMovieSceneSkeletalAnimationTrack : UMovieSceneNameableTrack, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieSceneTracks.MovieSceneSkeletalAnimationTrack";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AnimationSections;

	private TArray<UMovieSceneSection>? _AnimationSections;

	internal static int __PropertyOffset_bUseLegacySectionIndexBlend;

	internal static int __PropertyOffset_bBlendFirstChildOfRoot;

	public TArray<UMovieSceneSection> AnimationSections
	{
		get
		{
			FastCheckIsValid();
			return _AnimationSections ?? (_AnimationSections = new TArray<UMovieSceneSection>(NativePtr + __PropertyOffset_AnimationSections, this));
		}
		set
		{
			AnimationSections.CopyAssign(value);
		}
	}

	public unsafe bool bUseLegacySectionIndexBlend
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseLegacySectionIndexBlend);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseLegacySectionIndexBlend) = value;
		}
	}

	public unsafe bool bBlendFirstChildOfRoot
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bBlendFirstChildOfRoot);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bBlendFirstChildOfRoot) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneSkeletalAnimationTrack()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneSkeletalAnimationTrack(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMovieSceneSkeletalAnimationTrack()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MovieSceneTracks.MovieSceneSkeletalAnimationTrack");
	}

	protected UMovieSceneSkeletalAnimationTrack(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
