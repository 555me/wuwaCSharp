using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.Int8Property")]
[UnrealStructLayout(136, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 136)]
public class UInt8Property : UNumericProperty, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.Int8Property";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UInt8Property()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UInt8Property(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UInt8Property()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.Int8Property");
	}

	protected UInt8Property(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
