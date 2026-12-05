#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieSceneBoolSection")]
[UnrealStructLayout(480, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 480)]
public class UMovieSceneBoolSection : UMovieSceneSection, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieScene.MovieSceneBoolSection";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DefaultValue_DEPRECATED;

	internal static int __PropertyOffset_BoolCurve;

	private FMovieSceneBoolChannel? _BoolCurve;

	public unsafe bool DefaultValue_DEPRECATED
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_DefaultValue_DEPRECATED);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_DefaultValue_DEPRECATED) = value;
		}
	}

	public FMovieSceneBoolChannel BoolCurve
	{
		get
		{
			FastCheckIsValid();
			return _BoolCurve ?? (_BoolCurve = new FMovieSceneBoolChannel(NativePtr + __PropertyOffset_BoolCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMovieSceneBoolChannel.StaticStruct(), NativePtr + __PropertyOffset_BoolCurve, value.NativePtr);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneBoolSection()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneBoolSection(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMovieSceneBoolSection()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MovieScene.MovieSceneBoolSection");
	}

	protected UMovieSceneBoolSection(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
