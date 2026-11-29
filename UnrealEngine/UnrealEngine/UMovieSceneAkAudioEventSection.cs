#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AkAudio.MovieSceneAkAudioEventSection")]
[UnrealStructLayout(560, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 560)]
public class UMovieSceneAkAudioEventSection : UMovieSceneSection, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AkAudio.MovieSceneAkAudioEventSection";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Event;

	internal static int __PropertyOffset_RetriggerEvent;

	internal static int __PropertyOffset_ScrubTailLengthMs;

	internal static int __PropertyOffset_StopAtSectionEnd;

	internal static int __PropertyOffset_EventName;

	internal static int __PropertyOffset_MaxSourceDuration;

	internal static int __PropertyOffset_MaxDurationSourceID;

	internal static int __PropertyOffset_FadeOutMs;

	internal static int __PropertyOffset_StartFrameOffset;

	private FFrameNumber? _StartFrameOffset;

	internal static int __PropertyOffset_StartOffsetSecondsDisplay;

	public unsafe UAkAudioEvent? Event
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(NativePtr + __PropertyOffset_Event));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Event), value);
		}
	}

	public unsafe bool RetriggerEvent
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_RetriggerEvent);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_RetriggerEvent) = value;
		}
	}

	public unsafe int ScrubTailLengthMs
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ScrubTailLengthMs);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ScrubTailLengthMs) = value;
		}
	}

	public unsafe bool StopAtSectionEnd
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_StopAtSectionEnd);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_StopAtSectionEnd) = value;
		}
	}

	public unsafe string EventName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_EventName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_EventName), value);
		}
	}

	public unsafe float MaxSourceDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxSourceDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxSourceDuration) = value;
		}
	}

	public unsafe string MaxDurationSourceID
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_MaxDurationSourceID));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_MaxDurationSourceID), value);
		}
	}

	public unsafe int FadeOutMs
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_FadeOutMs);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_FadeOutMs) = value;
		}
	}

	public FFrameNumber StartFrameOffset
	{
		get
		{
			FastCheckIsValid();
			return _StartFrameOffset ?? (_StartFrameOffset = new FFrameNumber(NativePtr + __PropertyOffset_StartFrameOffset, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FFrameNumber.StaticStruct(), NativePtr + __PropertyOffset_StartFrameOffset, value.NativePtr);
		}
	}

	public unsafe float StartOffsetSecondsDisplay
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StartOffsetSecondsDisplay);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StartOffsetSecondsDisplay) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneAkAudioEventSection()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneAkAudioEventSection(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMovieSceneAkAudioEventSection()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AkAudio.MovieSceneAkAudioEventSection");
	}

	protected UMovieSceneAkAudioEventSection(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
