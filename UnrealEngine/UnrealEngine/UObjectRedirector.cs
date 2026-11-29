using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.ObjectRedirector")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 56)]
public class UObjectRedirector : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.ObjectRedirector";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UObjectRedirector()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UObjectRedirector(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UObjectRedirector()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.ObjectRedirector");
	}

	protected UObjectRedirector(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
