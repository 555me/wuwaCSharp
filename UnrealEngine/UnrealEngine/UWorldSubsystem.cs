using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.WorldSubsystem")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 56)]
public abstract class UWorldSubsystem : USubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.WorldSubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UWorldSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.WorldSubsystem");
	}

	protected UWorldSubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UWorldSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
