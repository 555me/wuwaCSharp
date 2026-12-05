using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.Subsystem")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 56)]
public abstract class USubsystem : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.Subsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static USubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.Subsystem");
	}

	protected USubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected USubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
