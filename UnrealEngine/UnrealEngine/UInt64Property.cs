using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.Int64Property")]
[UnrealStructLayout(136, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 136)]
public class UInt64Property : UNumericProperty, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.Int64Property";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UInt64Property()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UInt64Property(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UInt64Property()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.Int64Property");
	}

	protected UInt64Property(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
