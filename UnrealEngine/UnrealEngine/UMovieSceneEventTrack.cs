#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieSceneTracks.MovieSceneEventTrack")]
[UnrealStructLayout(264, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 264)]
public class UMovieSceneEventTrack : UMovieSceneNameableTrack, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieSceneTracks.MovieSceneEventTrack";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bFireEventsWhenForwards;

	internal static byte __PropertyMask_bFireEventsWhenForwards;

	internal static int __PropertyOffset_bFireEventsWhenBackwards;

	internal static byte __PropertyMask_bFireEventsWhenBackwards;

	internal static int __PropertyOffset_Sections;

	private TArray<UMovieSceneSection>? _Sections;

	public unsafe bool bFireEventsWhenForwards
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bFireEventsWhenForwards) & __PropertyMask_bFireEventsWhenForwards) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bFireEventsWhenForwards) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bFireEventsWhenForwards) & ~__PropertyMask_bFireEventsWhenForwards) | (value ? __PropertyMask_bFireEventsWhenForwards : 0));
		}
	}

	public unsafe bool bFireEventsWhenBackwards
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bFireEventsWhenBackwards) & __PropertyMask_bFireEventsWhenBackwards) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bFireEventsWhenBackwards) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bFireEventsWhenBackwards) & ~__PropertyMask_bFireEventsWhenBackwards) | (value ? __PropertyMask_bFireEventsWhenBackwards : 0));
		}
	}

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

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneEventTrack()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneEventTrack(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMovieSceneEventTrack()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MovieSceneTracks.MovieSceneEventTrack");
	}

	protected UMovieSceneEventTrack(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
