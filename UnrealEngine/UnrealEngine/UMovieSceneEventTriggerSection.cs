#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieSceneTracks.MovieSceneEventTriggerSection")]
[UnrealStructLayout(472, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 472)]
public class UMovieSceneEventTriggerSection : UMovieSceneEventSectionBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieSceneTracks.MovieSceneEventTriggerSection";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_EventChannel;

	private FMovieSceneEventChannel? _EventChannel;

	public FMovieSceneEventChannel EventChannel
	{
		get
		{
			FastCheckIsValid();
			return _EventChannel ?? (_EventChannel = new FMovieSceneEventChannel(NativePtr + __PropertyOffset_EventChannel, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMovieSceneEventChannel.StaticStruct(), NativePtr + __PropertyOffset_EventChannel, value.NativePtr);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneEventTriggerSection()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneEventTriggerSection(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMovieSceneEventTriggerSection()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MovieSceneTracks.MovieSceneEventTriggerSection");
	}

	protected UMovieSceneEventTriggerSection(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
