using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieSceneTracks.MovieSceneFloatTrack")]
[UnrealStructLayout(328, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 328)]
public class UMovieSceneFloatTrack : UMovieScenePropertyTrack, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieSceneTracks.MovieSceneFloatTrack";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneFloatTrack()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneFloatTrack(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMovieSceneFloatTrack()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MovieSceneTracks.MovieSceneFloatTrack");
	}

	protected UMovieSceneFloatTrack(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
