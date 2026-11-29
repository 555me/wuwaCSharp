#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SequenceDialogue.MovieSceneQteTriggerSection")]
[UnrealStructLayout(456, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 456)]
public class UMovieSceneQteTriggerSection : UMovieSceneSection, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/SequenceDialogue.MovieSceneQteTriggerSection";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DataChannel;

	private FMovieSceneQteTriggerChannel? _DataChannel;

	public FMovieSceneQteTriggerChannel DataChannel
	{
		get
		{
			FastCheckIsValid();
			return _DataChannel ?? (_DataChannel = new FMovieSceneQteTriggerChannel(NativePtr + __PropertyOffset_DataChannel, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMovieSceneQteTriggerChannel.StaticStruct(), NativePtr + __PropertyOffset_DataChannel, value.NativePtr);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneQteTriggerSection()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneQteTriggerSection(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMovieSceneQteTriggerSection()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SequenceDialogue.MovieSceneQteTriggerSection");
	}

	protected UMovieSceneQteTriggerSection(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
