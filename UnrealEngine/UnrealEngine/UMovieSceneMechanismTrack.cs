#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMechanismSequenceRuntime.MovieSceneMechanismTrack")]
[UnrealStructLayout(256, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 256)]
public class UMovieSceneMechanismTrack : UMovieSceneNameableTrack, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroMechanismSequenceRuntime.MovieSceneMechanismTrack";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Sections;

	private TArray<UMovieSceneSection>? _Sections;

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

	public UMovieSceneMechanismTrack()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneMechanismTrack(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMovieSceneMechanismTrack()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroMechanismSequenceRuntime.MovieSceneMechanismTrack");
	}

	protected UMovieSceneMechanismTrack(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
