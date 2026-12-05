using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.Property")]
[UnrealStructLayout(136, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 136)]
public abstract class UProperty : UField, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.Property";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UProperty()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.Property");
	}

	protected UProperty()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UProperty(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
