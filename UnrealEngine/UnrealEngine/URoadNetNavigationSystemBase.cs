using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.RoadNetNavigationSystemBase")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public abstract class URoadNetNavigationSystemBase : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.RoadNetNavigationSystemBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static URoadNetNavigationSystemBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.RoadNetNavigationSystemBase");
	}

	protected URoadNetNavigationSystemBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected URoadNetNavigationSystemBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
