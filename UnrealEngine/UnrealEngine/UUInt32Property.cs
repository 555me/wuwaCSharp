using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.UInt32Property")]
[UnrealStructLayout(136, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 136)]
public class UUInt32Property : UNumericProperty, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.UInt32Property";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUInt32Property()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUInt32Property(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UUInt32Property()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.UInt32Property");
	}

	protected UUInt32Property(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
