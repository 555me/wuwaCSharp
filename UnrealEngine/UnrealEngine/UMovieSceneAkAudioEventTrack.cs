using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AkAudio.MovieSceneAkAudioEventTrack")]
[UnrealStructLayout(240, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 240)]
public class UMovieSceneAkAudioEventTrack : UMovieSceneAkTrack, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AkAudio.MovieSceneAkAudioEventTrack";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneAkAudioEventTrack()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneAkAudioEventTrack(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMovieSceneAkAudioEventTrack()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AkAudio.MovieSceneAkAudioEventTrack");
	}

	protected UMovieSceneAkAudioEventTrack(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
