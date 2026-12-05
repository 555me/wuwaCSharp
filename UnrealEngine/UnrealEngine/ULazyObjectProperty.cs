using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.LazyObjectProperty")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 144)]
public class ULazyObjectProperty : UObjectPropertyBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.LazyObjectProperty";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULazyObjectProperty()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULazyObjectProperty(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static ULazyObjectProperty()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.LazyObjectProperty");
	}

	protected ULazyObjectProperty(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
