#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieSceneTracks.MovieSceneFadeSection")]
[UnrealStructLayout(504, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 504)]
public class UMovieSceneFadeSection : UMovieSceneSection, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieSceneTracks.MovieSceneFadeSection";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_FloatCurve;

	private FMovieSceneFloatChannel? _FloatCurve;

	internal static int __PropertyOffset_FadeColor;

	internal static int __PropertyOffset_bFadeAudio;

	internal static byte __PropertyMask_bFadeAudio;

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

	public unsafe FLinearColor FadeColor
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_FadeColor);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_FadeColor) = value;
		}
	}

	public unsafe bool bFadeAudio
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bFadeAudio) & __PropertyMask_bFadeAudio) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bFadeAudio) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bFadeAudio) & ~__PropertyMask_bFadeAudio) | (value ? __PropertyMask_bFadeAudio : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneFadeSection()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneFadeSection(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMovieSceneFadeSection()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MovieSceneTracks.MovieSceneFadeSection");
	}

	protected UMovieSceneFadeSection(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
