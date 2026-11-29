using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AkAudio.AkGroupValue")]
[UnrealStructLayout(184, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 184)]
public abstract class UAkGroupValue : UAkAudioType, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AkAudio.AkGroupValue";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_GroupShortID_DEPRECATED;

	public unsafe uint GroupShortID_DEPRECATED
	{
		get
		{
			return *(uint*)(NativePtr + __PropertyOffset_GroupShortID_DEPRECATED);
		}
		set
		{
			*(uint*)(NativePtr + __PropertyOffset_GroupShortID_DEPRECATED) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UAkGroupValue()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AkAudio.AkGroupValue");
	}

	protected UAkGroupValue()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UAkGroupValue(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
