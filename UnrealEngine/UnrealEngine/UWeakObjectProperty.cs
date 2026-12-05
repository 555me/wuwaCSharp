using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.WeakObjectProperty")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 144)]
public class UWeakObjectProperty : UObjectPropertyBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.WeakObjectProperty";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UWeakObjectProperty()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UWeakObjectProperty(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UWeakObjectProperty()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.WeakObjectProperty");
	}

	protected UWeakObjectProperty(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
