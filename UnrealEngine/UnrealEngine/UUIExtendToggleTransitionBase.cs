#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIExtendToggleTransitionBase")]
[UnrealStructLayout(360, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 360)]
public abstract class UUIExtendToggleTransitionBase : ULGUIBehaviour, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIExtendToggleTransitionBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_UnCkeckUnHoverWidget;

	private FUIWidget? _UnCkeckUnHoverWidget;

	public FUIWidget UnCkeckUnHoverWidget
	{
		get
		{
			FastCheckIsValid();
			return _UnCkeckUnHoverWidget ?? (_UnCkeckUnHoverWidget = new FUIWidget(NativePtr + __PropertyOffset_UnCkeckUnHoverWidget, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FUIWidget.StaticStruct(), NativePtr + __PropertyOffset_UnCkeckUnHoverWidget, value.NativePtr);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UUIExtendToggleTransitionBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIExtendToggleTransitionBase");
	}

	protected UUIExtendToggleTransitionBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UUIExtendToggleTransitionBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
