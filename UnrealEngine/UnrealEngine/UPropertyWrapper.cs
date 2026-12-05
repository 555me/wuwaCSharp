using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.PropertyWrapper")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 56)]
public class UPropertyWrapper : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.PropertyWrapper";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UPropertyWrapper()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UPropertyWrapper(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UPropertyWrapper()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.PropertyWrapper");
	}

	protected UPropertyWrapper(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
