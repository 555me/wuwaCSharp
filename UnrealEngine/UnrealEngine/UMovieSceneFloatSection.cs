#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieSceneTracks.MovieSceneFloatSection")]
[UnrealStructLayout(488, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 488)]
public class UMovieSceneFloatSection : UMovieSceneSection, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieSceneTracks.MovieSceneFloatSection";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_FloatCurve;

	private FMovieSceneFloatChannel? _FloatCurve;

	public FMovieSceneFloatChannel FloatCurve
	{
		get
		{
			FastCheckIsValid();
			return _FloatCurve ?? (_FloatCurve = new FMovieSceneFloatChannel(NativePtr + __PropertyOffset_FloatCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMovieSceneFloatChannel.StaticStruct(), NativePtr + __PropertyOffset_FloatCurve, value.NativePtr);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneFloatSection()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneFloatSection(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMovieSceneFloatSection()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MovieSceneTracks.MovieSceneFloatSection");
	}

	protected UMovieSceneFloatSection(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
