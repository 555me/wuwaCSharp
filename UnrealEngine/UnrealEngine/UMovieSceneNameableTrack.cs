using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieSceneNameableTrack")]
[UnrealStructLayout(232, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 232)]
public abstract class UMovieSceneNameableTrack : UMovieSceneTrack, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieScene.MovieSceneNameableTrack";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UMovieSceneNameableTrack()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MovieScene.MovieSceneNameableTrack");
	}

	protected UMovieSceneNameableTrack()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UMovieSceneNameableTrack(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
