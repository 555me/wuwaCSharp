using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.MulticastSparseDelegateProperty")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 144)]
public class UMulticastSparseDelegateProperty : UMulticastDelegateProperty, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.MulticastSparseDelegateProperty";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMulticastSparseDelegateProperty()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMulticastSparseDelegateProperty(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMulticastSparseDelegateProperty()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.MulticastSparseDelegateProperty");
	}

	protected UMulticastSparseDelegateProperty(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
