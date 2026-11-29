using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.EngineSubsystem")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 56)]
public abstract class UEngineSubsystem : UDynamicSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.EngineSubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UEngineSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.EngineSubsystem");
	}

	protected UEngineSubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UEngineSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
