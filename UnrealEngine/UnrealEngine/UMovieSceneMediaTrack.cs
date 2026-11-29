#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MediaCompositing.MovieSceneMediaTrack")]
[UnrealStructLayout(256, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 256)]
public class UMovieSceneMediaTrack : UMovieSceneNameableTrack, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MediaCompositing.MovieSceneMediaTrack";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MediaSections;

	private TArray<UMovieSceneSection>? _MediaSections;

	public TArray<UMovieSceneSection> MediaSections
	{
		get
		{
			FastCheckIsValid();
			return _MediaSections ?? (_MediaSections = new TArray<UMovieSceneSection>(NativePtr + __PropertyOffset_MediaSections, this));
		}
		set
		{
			MediaSections.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneMediaTrack()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneMediaTrack(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMovieSceneMediaTrack()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MediaCompositing.MovieSceneMediaTrack");
	}

	protected UMovieSceneMediaTrack(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
