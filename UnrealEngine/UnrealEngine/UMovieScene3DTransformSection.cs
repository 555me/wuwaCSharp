#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieSceneTracks.MovieScene3DTransformSection")]
[UnrealStructLayout(1944, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1944)]
public class UMovieScene3DTransformSection : UMovieSceneSection, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieSceneTracks.MovieScene3DTransformSection";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Translation;

	private TFixedArray<FMovieSceneFloatChannel>? _Translation;

	internal static int __PropertyOffset_Rotation;

	private TFixedArray<FMovieSceneFloatChannel>? _Rotation;

	internal static int __PropertyOffset_Scale;

	private TFixedArray<FMovieSceneFloatChannel>? _Scale;

	internal static int __PropertyOffset_ManualWeight;

	private FMovieSceneFloatChannel? _ManualWeight;

	internal static int __PropertyOffset_bUseQuaternionInterpolation;

	public TFixedArray<FMovieSceneFloatChannel> Translation
	{
		get
		{
			FastCheckIsValid();
			return _Translation ?? (_Translation = new TFixedArray<FMovieSceneFloatChannel>(NativePtr + __PropertyOffset_Translation, 3, this));
		}
		set
		{
			Translation.CopyAssign(value);
		}
	}

	public TFixedArray<FMovieSceneFloatChannel> Rotation
	{
		get
		{
			FastCheckIsValid();
			return _Rotation ?? (_Rotation = new TFixedArray<FMovieSceneFloatChannel>(NativePtr + __PropertyOffset_Rotation, 3, this));
		}
		set
		{
			Rotation.CopyAssign(value);
		}
	}

	public TFixedArray<FMovieSceneFloatChannel> Scale
	{
		get
		{
			FastCheckIsValid();
			return _Scale ?? (_Scale = new TFixedArray<FMovieSceneFloatChannel>(NativePtr + __PropertyOffset_Scale, 3, this));
		}
		set
		{
			Scale.CopyAssign(value);
		}
	}

	public FMovieSceneFloatChannel ManualWeight
	{
		get
		{
			FastCheckIsValid();
			return _ManualWeight ?? (_ManualWeight = new FMovieSceneFloatChannel(NativePtr + __PropertyOffset_ManualWeight, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMovieSceneFloatChannel.StaticStruct(), NativePtr + __PropertyOffset_ManualWeight, value.NativePtr);
		}
	}

	public unsafe bool bUseQuaternionInterpolation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseQuaternionInterpolation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseQuaternionInterpolation) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieScene3DTransformSection()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieScene3DTransformSection(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMovieScene3DTransformSection()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MovieSceneTracks.MovieScene3DTransformSection");
	}

	protected UMovieScene3DTransformSection(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
