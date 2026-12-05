#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMechanismSequenceRuntime.MovieSceneMechanismTriggerSection")]
[UnrealStructLayout(464, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 464)]
public class UMovieSceneMechanismTriggerSection : UMovieSceneSection, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroMechanismSequenceRuntime.MovieSceneMechanismTriggerSection";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_EventChannel;

	private FMovieSceneMechanismEventChannel? _EventChannel;

	public FMovieSceneMechanismEventChannel EventChannel
	{
		get
		{
			FastCheckIsValid();
			return _EventChannel ?? (_EventChannel = new FMovieSceneMechanismEventChannel(NativePtr + __PropertyOffset_EventChannel, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMovieSceneMechanismEventChannel.StaticStruct(), NativePtr + __PropertyOffset_EventChannel, value.NativePtr);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneMechanismTriggerSection()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneMechanismTriggerSection(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMovieSceneMechanismTriggerSection()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroMechanismSequenceRuntime.MovieSceneMechanismTriggerSection");
	}

	protected UMovieSceneMechanismTriggerSection(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
