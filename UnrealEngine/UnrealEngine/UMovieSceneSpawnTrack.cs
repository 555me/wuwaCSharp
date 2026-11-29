#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieSceneSpawnTrack")]
[UnrealStructLayout(240, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 240)]
public class UMovieSceneSpawnTrack : UMovieSceneTrack, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieScene.MovieSceneSpawnTrack";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Sections;

	private TArray<UMovieSceneSection>? _Sections;

	internal static int __PropertyOffset_ObjectGuid;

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

	public unsafe FGuid ObjectGuid
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_ObjectGuid);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_ObjectGuid) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneSpawnTrack()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneSpawnTrack(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMovieSceneSpawnTrack()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MovieScene.MovieSceneSpawnTrack");
	}

	protected UMovieSceneSpawnTrack(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
