using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.MulticastDelegateProperty")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 144)]
public abstract class UMulticastDelegateProperty : UProperty, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.MulticastDelegateProperty";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UMulticastDelegateProperty()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.MulticastDelegateProperty");
	}

	protected UMulticastDelegateProperty()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UMulticastDelegateProperty(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
