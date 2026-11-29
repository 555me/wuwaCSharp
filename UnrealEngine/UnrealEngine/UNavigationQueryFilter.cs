using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/NavigationSystem.NavigationQueryFilter")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public abstract class UNavigationQueryFilter : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/NavigationSystem.NavigationQueryFilter";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UNavigationQueryFilter()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/NavigationSystem.NavigationQueryFilter");
	}

	protected UNavigationQueryFilter()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UNavigationQueryFilter(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
