#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieSceneTracks.MovieScenePropertyTrack")]
[UnrealStructLayout(328, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 328)]
public abstract class UMovieScenePropertyTrack : UMovieSceneNameableTrack, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieSceneTracks.MovieScenePropertyTrack";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SectionToKey;

	internal static int __PropertyOffset_Sections;

	private TArray<UMovieSceneSection>? _Sections;

	public unsafe UMovieSceneSection? SectionToKey
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMovieSceneSection>((void**)(NativePtr + __PropertyOffset_SectionToKey));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SectionToKey), value);
		}
	}

	public TArray<UMovieSceneSection> Sections
	{
		get
		{
			FastCheckIsValid();
			return _Sections ?? (_Sections = new TArray<UMovieSceneSection>(NativePtr + __PropertyOffset_Sections, this));
		}
		set
		{
			Sections.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UMovieScenePropertyTrack()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MovieSceneTracks.MovieScenePropertyTrack");
	}

	protected UMovieScenePropertyTrack()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UMovieScenePropertyTrack(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
