using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.DelegateFunction")]
[UnrealStructLayout(240, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 240)]
public class UDelegateFunction : UFunction, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.DelegateFunction";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UDelegateFunction()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UDelegateFunction(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UDelegateFunction()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.DelegateFunction");
	}

	protected UDelegateFunction(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
