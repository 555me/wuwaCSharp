using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AkAudio.AkSwitchValue")]
[UnrealStructLayout(184, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 184)]
public class UAkSwitchValue : UAkGroupValue, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AkAudio.AkSwitchValue";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAkSwitchValue()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAkSwitchValue(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UAkSwitchValue()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AkAudio.AkSwitchValue");
	}

	protected UAkSwitchValue(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
