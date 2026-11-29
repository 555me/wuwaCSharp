#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/UMG.Button")]
[UnrealStructLayout(1592, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1592)]
public class UButton : UContentWidget, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/UMG.Button";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ColorAndOpacity;

	internal static int __PropertyOffset_BackgroundColor;

	internal static int __PropertyOffset_IsFocusable;

	internal static int __PropertyOffset_OnClicked;

	private FOnButtonClickedEvent? _OnClicked;

	internal static int __PropertyOffset_OnPressed;

	private FOnButtonPressedEvent? _OnPressed;

	internal static int __PropertyOffset_OnReleased;

	private FOnButtonReleasedEvent? _OnReleased;

	internal static int __PropertyOffset_OnHovered;

	private FOnButtonHoverEvent? _OnHovered;

	internal static int __PropertyOffset_OnUnhovered;

	private FOnButtonHoverEvent? _OnUnhovered;

	public unsafe FLinearColor ColorAndOpacity
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_ColorAndOpacity);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_ColorAndOpacity) = value;
		}
	}

	public unsafe FLinearColor BackgroundColor
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_BackgroundColor);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_BackgroundColor) = value;
		}
	}

	public unsafe bool IsFocusable
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsFocusable);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsFocusable) = value;
		}
	}

	public FOnButtonClickedEvent OnClicked
	{
		get
		{
			FastCheckIsValid();
			return _OnClicked ?? (_OnClicked = new FOnButtonClickedEvent(NativePtr + __PropertyOffset_OnClicked, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnClicked, value?.NativePtr ?? 0);
		}
	}

	public FOnButtonPressedEvent OnPressed
	{
		get
		{
			FastCheckIsValid();
			return _OnPressed ?? (_OnPressed = new FOnButtonPressedEvent(NativePtr + __PropertyOffset_OnPressed, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPressed, value?.NativePtr ?? 0);
		}
	}

	public FOnButtonReleasedEvent OnReleased
	{
		get
		{
			FastCheckIsValid();
			return _OnReleased ?? (_OnReleased = new FOnButtonReleasedEvent(NativePtr + __PropertyOffset_OnReleased, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnReleased, value?.NativePtr ?? 0);
		}
	}

	public FOnButtonHoverEvent OnHovered
	{
		get
		{
			FastCheckIsValid();
			return _OnHovered ?? (_OnHovered = new FOnButtonHoverEvent(NativePtr + __PropertyOffset_OnHovered, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnHovered, value?.NativePtr ?? 0);
		}
	}

	public FOnButtonHoverEvent OnUnhovered
	{
		get
		{
			FastCheckIsValid();
			return _OnUnhovered ?? (_OnUnhovered = new FOnButtonHoverEvent(NativePtr + __PropertyOffset_OnUnhovered, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnUnhovered, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UButton()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UButton(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetColorAndOpacity(FLinearColor InColorAndOpacity)
	{
		__SetColorAndOpacity_Internal(NativePtr, InColorAndOpacity);
	}

	public void SetBackgroundColor(FLinearColor InBackgroundColor)
	{
		__SetBackgroundColor_Internal(NativePtr, InBackgroundColor);
	}

	public bool IsPressed()
	{
		return __IsPressed_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetColorAndOpacity_Internal(nint @this, FLinearColor InColorAndOpacity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBackgroundColor_Internal(nint @this, FLinearColor InBackgroundColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPressed_Internal(nint @this);

	static UButton()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/UMG.Button");
	}

	protected UButton(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
