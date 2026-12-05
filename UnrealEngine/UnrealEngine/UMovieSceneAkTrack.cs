#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AkAudio.MovieSceneAkTrack")]
[UnrealStructLayout(232, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 232)]
public abstract class UMovieSceneAkTrack : UMovieSceneTrack, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AkAudio.MovieSceneAkTrack";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Sections;

	private TArray<UMovieSceneSection>? _Sections;

	internal static int __PropertyOffset_bIsAMasterTrack;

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

	public unsafe bool bIsAMasterTrack
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsAMasterTrack);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsAMasterTrack) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UMovieSceneAkTrack()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AkAudio.MovieSceneAkTrack");
	}

	protected UMovieSceneAkTrack()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UMovieSceneAkTrack(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
