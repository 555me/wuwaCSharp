using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AkAudio.AkReverbVolume")]
[UnrealStructLayout(1160, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1160)]
public class AAkReverbVolume : AVolume, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AkAudio.AkReverbVolume";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bEnabled_DEPRECATED;

	internal static int __PropertyOffset_AuxBusName_DEPRECATED;

	internal static int __PropertyOffset_SendLevel_DEPRECATED;

	internal static int __PropertyOffset_FadeRate_DEPRECATED;

	internal static int __PropertyOffset_Priority_DEPRECATED;

	public unsafe bool bEnabled_DEPRECATED
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnabled_DEPRECATED);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnabled_DEPRECATED) = value;
		}
	}

	public unsafe string AuxBusName_DEPRECATED
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_AuxBusName_DEPRECATED));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_AuxBusName_DEPRECATED), value);
		}
	}

	public unsafe float SendLevel_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SendLevel_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SendLevel_DEPRECATED) = value;
		}
	}

	public unsafe float FadeRate_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FadeRate_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FadeRate_DEPRECATED) = value;
		}
	}

	public unsafe float Priority_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Priority_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Priority_DEPRECATED) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AAkReverbVolume()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AAkReverbVolume(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static AAkReverbVolume()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AkAudio.AkReverbVolume");
	}

	protected AAkReverbVolume(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
