using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.Interface")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public abstract class UInterface : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.Interface";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UInterface()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.Interface");
	}

	protected UInterface()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UInterface(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
