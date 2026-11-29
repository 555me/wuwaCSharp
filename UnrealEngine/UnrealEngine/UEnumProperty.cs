using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.EnumProperty")]
[UnrealStructLayout(152, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 152)]
public class UEnumProperty : UProperty, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.EnumProperty";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UEnumProperty()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UEnumProperty(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UEnumProperty()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.EnumProperty");
	}

	protected UEnumProperty(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
