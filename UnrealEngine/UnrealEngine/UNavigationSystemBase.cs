using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.NavigationSystemBase")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 56)]
public abstract class UNavigationSystemBase : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.NavigationSystemBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UNavigationSystemBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.NavigationSystemBase");
	}

	protected UNavigationSystemBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UNavigationSystemBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
