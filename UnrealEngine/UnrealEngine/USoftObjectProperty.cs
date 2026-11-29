using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.SoftObjectProperty")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 144)]
public class USoftObjectProperty : UObjectPropertyBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.SoftObjectProperty";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USoftObjectProperty()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USoftObjectProperty(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static USoftObjectProperty()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.SoftObjectProperty");
	}

	protected USoftObjectProperty(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
