using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AkAudio.AkDurationCallbackInfo")]
[UnrealStructLayout(88, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 88)]
public class UAkDurationCallbackInfo : UAkEventCallbackInfo, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AkAudio.AkDurationCallbackInfo";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Duration;

	internal static int __PropertyOffset_EstimatedDuration;

	internal static int __PropertyOffset_AudioNodeID;

	internal static int __PropertyOffset_MediaID;

	internal static int __PropertyOffset_bStreaming;

	public unsafe float Duration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Duration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Duration) = value;
		}
	}

	public unsafe float EstimatedDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_EstimatedDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_EstimatedDuration) = value;
		}
	}

	public unsafe int AudioNodeID
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_AudioNodeID);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_AudioNodeID) = value;
		}
	}

	public unsafe int MediaID
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MediaID);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MediaID) = value;
		}
	}

	public unsafe bool bStreaming
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStreaming);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStreaming) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAkDurationCallbackInfo()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAkDurationCallbackInfo(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UAkDurationCallbackInfo()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AkAudio.AkDurationCallbackInfo");
	}

	protected UAkDurationCallbackInfo(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
