using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.GameInstanceSubsystem")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 56)]
public abstract class UGameInstanceSubsystem : USubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.GameInstanceSubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UGameInstanceSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.GameInstanceSubsystem");
	}

	protected UGameInstanceSubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UGameInstanceSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
