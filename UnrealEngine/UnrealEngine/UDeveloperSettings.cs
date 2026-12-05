using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/DeveloperSettings.DeveloperSettings")]
[UnrealStructLayout(96, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 96)]
public abstract class UDeveloperSettings : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/DeveloperSettings.DeveloperSettings";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UDeveloperSettings()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/DeveloperSettings.DeveloperSettings");
	}

	protected UDeveloperSettings()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UDeveloperSettings(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
