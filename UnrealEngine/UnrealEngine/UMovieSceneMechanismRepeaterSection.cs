#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMechanismSequenceRuntime.MovieSceneMechanismRepeaterSection")]
[UnrealStructLayout(376, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 376)]
public class UMovieSceneMechanismRepeaterSection : UMovieSceneSection, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroMechanismSequenceRuntime.MovieSceneMechanismRepeaterSection";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Event;

	private FMovieSceneMechanismEvent? _Event;

	internal static int __PropertyOffset_NeedTick;

	public FMovieSceneMechanismEvent Event
	{
		get
		{
			FastCheckIsValid();
			return _Event ?? (_Event = new FMovieSceneMechanismEvent(NativePtr + __PropertyOffset_Event, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMovieSceneMechanismEvent.StaticStruct(), NativePtr + __PropertyOffset_Event, value.NativePtr);
		}
	}

	public unsafe bool NeedTick
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_NeedTick);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_NeedTick) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneMechanismRepeaterSection()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneMechanismRepeaterSection(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMovieSceneMechanismRepeaterSection()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroMechanismSequenceRuntime.MovieSceneMechanismRepeaterSection");
	}

	protected UMovieSceneMechanismRepeaterSection(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
