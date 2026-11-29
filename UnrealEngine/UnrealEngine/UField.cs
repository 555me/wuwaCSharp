using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.Field")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 56)]
public abstract class UField : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.Field";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UField()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.Field");
	}

	protected UField()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UField(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
