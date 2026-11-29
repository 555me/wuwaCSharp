using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieSceneTracks.MovieSceneCinematicShotTrack")]
[UnrealStructLayout(248, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 248)]
public class UMovieSceneCinematicShotTrack : UMovieSceneSubTrack, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieSceneTracks.MovieSceneCinematicShotTrack";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneCinematicShotTrack()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneCinematicShotTrack(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMovieSceneCinematicShotTrack()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MovieSceneTracks.MovieSceneCinematicShotTrack");
	}

	protected UMovieSceneCinematicShotTrack(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
