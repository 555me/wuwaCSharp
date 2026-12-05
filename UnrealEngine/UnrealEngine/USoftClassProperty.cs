using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.SoftClassProperty")]
[UnrealStructLayout(152, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 152)]
public class USoftClassProperty : USoftObjectProperty, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.SoftClassProperty";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USoftClassProperty()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USoftClassProperty(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static USoftClassProperty()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.SoftClassProperty");
	}

	protected USoftClassProperty(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
