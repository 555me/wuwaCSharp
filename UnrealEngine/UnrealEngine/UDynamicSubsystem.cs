using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.DynamicSubsystem")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 56)]
public abstract class UDynamicSubsystem : USubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.DynamicSubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UDynamicSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.DynamicSubsystem");
	}

	protected UDynamicSubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UDynamicSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
