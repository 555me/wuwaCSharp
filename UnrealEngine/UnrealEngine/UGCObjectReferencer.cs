using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.GCObjectReferencer")]
[UnrealStructLayout(120, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 120)]
public class UGCObjectReferencer : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.GCObjectReferencer";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UGCObjectReferencer()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UGCObjectReferencer(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UGCObjectReferencer()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.GCObjectReferencer");
	}

	protected UGCObjectReferencer(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
