using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.ObjectPropertyBase")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 144)]
public abstract class UObjectPropertyBase : UProperty, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.ObjectPropertyBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UObjectPropertyBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.ObjectPropertyBase");
	}

	protected UObjectPropertyBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UObjectPropertyBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
