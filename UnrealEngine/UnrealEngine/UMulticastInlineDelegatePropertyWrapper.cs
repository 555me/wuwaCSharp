using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.MulticastInlineDelegatePropertyWrapper")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 56)]
public class UMulticastInlineDelegatePropertyWrapper : UMulticastDelegatePropertyWrapper, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.MulticastInlineDelegatePropertyWrapper";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMulticastInlineDelegatePropertyWrapper()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMulticastInlineDelegatePropertyWrapper(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMulticastInlineDelegatePropertyWrapper()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.MulticastInlineDelegatePropertyWrapper");
	}

	protected UMulticastInlineDelegatePropertyWrapper(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
