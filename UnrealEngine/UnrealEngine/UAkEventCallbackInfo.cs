using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AkAudio.AkEventCallbackInfo")]
[UnrealStructLayout(64, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 64)]
public class UAkEventCallbackInfo : UAkCallbackInfo, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AkAudio.AkEventCallbackInfo";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PlayingID;

	internal static int __PropertyOffset_EventID;

	public unsafe int PlayingID
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PlayingID);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PlayingID) = value;
		}
	}

	public unsafe int EventID
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_EventID);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_EventID) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAkEventCallbackInfo()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAkEventCallbackInfo(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UAkEventCallbackInfo()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AkAudio.AkEventCallbackInfo");
	}

	protected UAkEventCallbackInfo(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
