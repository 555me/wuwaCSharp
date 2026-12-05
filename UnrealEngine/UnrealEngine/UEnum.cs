using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.Enum")]
[UnrealStructLayout(104, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 104)]
public class UEnum : UField, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.Enum";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UEnum()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UEnum(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UEnum()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.Enum");
	}

	protected UEnum(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
