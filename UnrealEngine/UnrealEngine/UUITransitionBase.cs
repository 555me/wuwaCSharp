using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UITransitionBase")]
[UnrealStructLayout(744, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 744)]
public abstract class UUITransitionBase : UUISelectableTransitionComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UITransitionBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UUITransitionBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UITransitionBase");
	}

	protected UUITransitionBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UUITransitionBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
