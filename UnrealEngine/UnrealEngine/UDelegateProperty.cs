using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.DelegateProperty")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 144)]
public class UDelegateProperty : UProperty, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.DelegateProperty";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UDelegateProperty()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UDelegateProperty(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UDelegateProperty()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.DelegateProperty");
	}

	protected UDelegateProperty(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
