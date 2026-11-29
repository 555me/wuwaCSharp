using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.MulticastDelegatePropertyWrapper")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 56)]
public class UMulticastDelegatePropertyWrapper : UPropertyWrapper, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.MulticastDelegatePropertyWrapper";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMulticastDelegatePropertyWrapper()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMulticastDelegatePropertyWrapper(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMulticastDelegatePropertyWrapper()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.MulticastDelegatePropertyWrapper");
	}

	protected UMulticastDelegatePropertyWrapper(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
