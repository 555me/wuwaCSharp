#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/UMG.Widget")]
[UnrealStructLayout(656, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 656)]
public abstract class UWidget : UVisual, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/UMG.Widget";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __OnReply__DelegateSignature_NativeFunctionPtr;

	public static nint __OnPointerEvent__DelegateSignature_NativeFunctionPtr;

	public static nint __GetWidget__DelegateSignature_NativeFunctionPtr;

	public static nint __GetText__DelegateSignature_NativeFunctionPtr;

	public static nint __GetSlateVisibility__DelegateSignature_NativeFunctionPtr;

	public static nint __GetSlateColor__DelegateSignature_NativeFunctionPtr;

	public static nint __GetSlateBrush__DelegateSignature_NativeFunctionPtr;

	public static nint __GetMouseCursor__DelegateSignature_NativeFunctionPtr;

	public static nint __GetLinearColor__DelegateSignature_NativeFunctionPtr;

	public static nint __GetInt32__DelegateSignature_NativeFunctionPtr;

	public static nint __GetFloat__DelegateSignature_NativeFunctionPtr;

	public static nint __GetCheckBoxState__DelegateSignature_NativeFunctionPtr;

	public static nint __GetBool__DelegateSignature_NativeFunctionPtr;

	public static nint __GenerateWidgetForString__DelegateSignature_NativeFunctionPtr;

	public static nint __GenerateWidgetForObject__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_Slot;

	internal static int __PropertyOffset_bIsEnabledDelegate;

	private FGetBool? _bIsEnabledDelegate;

	internal static int __PropertyOffset_ToolTipText;

	private FText? _ToolTipText;

	internal static int __PropertyOffset_ToolTipTextDelegate;

	private FGetText? _ToolTipTextDelegate;

	internal static int __PropertyOffset_ToolTipWidget;

	internal static int __PropertyOffset_ToolTipWidgetDelegate;

	private FGetWidget? _ToolTipWidgetDelegate;

	internal static int __PropertyOffset_VisibilityDelegate;

	private FGetSlateVisibility? _VisibilityDelegate;

	internal static int __PropertyOffset_RenderTransformPivot;

	internal static int __PropertyOffset_bIsVariable;

	internal static byte __PropertyMask_bIsVariable;

	internal static int __PropertyOffset_bCreatedByConstructionScript;

	internal static byte __PropertyMask_bCreatedByConstructionScript;

	internal static int __PropertyOffset_bIsEnabled;

	internal static byte __PropertyMask_bIsEnabled;

	internal static int __PropertyOffset_bOverride_Cursor;

	internal static byte __PropertyMask_bOverride_Cursor;

	internal static int __PropertyOffset_bIsVolatile;

	internal static byte __PropertyMask_bIsVolatile;

	internal static int __PropertyOffset_Cursor;

	internal static int __PropertyOffset_Visibility;

	internal static int __PropertyOffset_RenderOpacity;

	public unsafe UPanelSlot? Slot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPanelSlot>((void**)(NativePtr + __PropertyOffset_Slot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Slot), value);
		}
	}

	public FGetBool bIsEnabledDelegate
	{
		get
		{
			FastCheckIsValid();
			return _bIsEnabledDelegate ?? (_bIsEnabledDelegate = new FGetBool(NativePtr + __PropertyOffset_bIsEnabledDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_bIsEnabledDelegate, value?.NativePtr ?? 0);
		}
	}

	public unsafe FText ToolTipText
	{
		get
		{
			FastCheckIsValid();
			return _ToolTipText ?? (_ToolTipText = new FText(NativePtr + __PropertyOffset_ToolTipText, this));
		}
		set
		{
			FText.NativeCopy((void*)(NativePtr + __PropertyOffset_ToolTipText), (void*)value.NativePtr);
		}
	}

	public FGetText ToolTipTextDelegate
	{
		get
		{
			FastCheckIsValid();
			return _ToolTipTextDelegate ?? (_ToolTipTextDelegate = new FGetText(NativePtr + __PropertyOffset_ToolTipTextDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_ToolTipTextDelegate, value?.NativePtr ?? 0);
		}
	}

	public unsafe UWidget? ToolTipWidget
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UWidget>((void**)(NativePtr + __PropertyOffset_ToolTipWidget));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ToolTipWidget), value);
		}
	}

	public FGetWidget ToolTipWidgetDelegate
	{
		get
		{
			FastCheckIsValid();
			return _ToolTipWidgetDelegate ?? (_ToolTipWidgetDelegate = new FGetWidget(NativePtr + __PropertyOffset_ToolTipWidgetDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_ToolTipWidgetDelegate, value?.NativePtr ?? 0);
		}
	}

	public FGetSlateVisibility VisibilityDelegate
	{
		get
		{
			FastCheckIsValid();
			return _VisibilityDelegate ?? (_VisibilityDelegate = new FGetSlateVisibility(NativePtr + __PropertyOffset_VisibilityDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_VisibilityDelegate, value?.NativePtr ?? 0);
		}
	}

	public unsafe FVector2D RenderTransformPivot
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_RenderTransformPivot);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_RenderTransformPivot) = value;
		}
	}

	public unsafe bool bIsVariable
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsVariable) & __PropertyMask_bIsVariable) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsVariable) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsVariable) & ~__PropertyMask_bIsVariable) | (value ? __PropertyMask_bIsVariable : 0));
		}
	}

	public unsafe bool bCreatedByConstructionScript
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCreatedByConstructionScript) & __PropertyMask_bCreatedByConstructionScript) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCreatedByConstructionScript) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCreatedByConstructionScript) & ~__PropertyMask_bCreatedByConstructionScript) | (value ? __PropertyMask_bCreatedByConstructionScript : 0));
		}
	}

	public unsafe bool bIsEnabled
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsEnabled) & __PropertyMask_bIsEnabled) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsEnabled) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsEnabled) & ~__PropertyMask_bIsEnabled) | (value ? __PropertyMask_bIsEnabled : 0));
		}
	}

	public unsafe bool bOverride_Cursor
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOverride_Cursor) & __PropertyMask_bOverride_Cursor) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOverride_Cursor) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOverride_Cursor) & ~__PropertyMask_bOverride_Cursor) | (value ? __PropertyMask_bOverride_Cursor : 0));
		}
	}

	public unsafe bool bIsVolatile
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsVolatile) & __PropertyMask_bIsVolatile) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsVolatile) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsVolatile) & ~__PropertyMask_bIsVolatile) | (value ? __PropertyMask_bIsVolatile : 0));
		}
	}

	public unsafe TEnumAsByte<EMouseCursor> Cursor
	{
		get
		{
			return *(TEnumAsByte<EMouseCursor>*)(NativePtr + __PropertyOffset_Cursor);
		}
		set
		{
			*(TEnumAsByte<EMouseCursor>*)(NativePtr + __PropertyOffset_Cursor) = value;
		}
	}

	public unsafe ESlateVisibility Visibility
	{
		get
		{
			return *(ESlateVisibility*)(NativePtr + __PropertyOffset_Visibility);
		}
		set
		{
			*(ESlateVisibility*)(NativePtr + __PropertyOffset_Visibility) = value;
		}
	}

	public unsafe float RenderOpacity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RenderOpacity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RenderOpacity) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void SetVisibility(ESlateVisibility InVisibility)
	{
		__SetVisibility_Internal(NativePtr, InVisibility);
	}

	public void SetUserFocus(APlayerController? PlayerController)
	{
		__SetUserFocus_Internal(NativePtr, PlayerController?.NativePtr ?? IntPtr.Zero);
	}

	public void SetToolTipText(in FText InToolTipText)
	{
		__SetToolTipText_Internal(NativePtr, InToolTipText?.NativePtr ?? IntPtr.Zero);
	}

	public void SetToolTip(UWidget? Widget)
	{
		__SetToolTip_Internal(NativePtr, Widget?.NativePtr ?? IntPtr.Zero);
	}

	public void SetRenderTranslation(FVector2D Translation)
	{
		__SetRenderTranslation_Internal(NativePtr, Translation);
	}

	public void SetRenderTransformPivot(FVector2D Pivot)
	{
		__SetRenderTransformPivot_Internal(NativePtr, Pivot);
	}

	public void SetRenderTransformAngle(float Angle)
	{
		__SetRenderTransformAngle_Internal(NativePtr, Angle);
	}

	public void SetRenderShear(FVector2D Shear)
	{
		__SetRenderShear_Internal(NativePtr, Shear);
	}

	public void SetRenderScale(FVector2D Scale)
	{
		__SetRenderScale_Internal(NativePtr, Scale);
	}

	public void SetRenderOpacity(float InOpacity)
	{
		__SetRenderOpacity_Internal(NativePtr, InOpacity);
	}

	public void SetNavigationRuleExplicit(EUINavigation Direction, UWidget? InWidget)
	{
		__SetNavigationRuleExplicit_Internal(NativePtr, Direction, InWidget?.NativePtr ?? IntPtr.Zero);
	}

	public void SetNavigationRuleCustomBoundary(EUINavigation Direction, FCustomWidgetNavigationDelegate? InCustomDelegate)
	{
		__SetNavigationRuleCustomBoundary_Internal(NativePtr, Direction, InCustomDelegate?.NativePtr ?? 0);
	}

	public void SetNavigationRuleCustom(EUINavigation Direction, FCustomWidgetNavigationDelegate? InCustomDelegate)
	{
		__SetNavigationRuleCustom_Internal(NativePtr, Direction, InCustomDelegate?.NativePtr ?? 0);
	}

	public void SetKeyboardFocus()
	{
		__SetKeyboardFocus_Internal(NativePtr);
	}

	public void SetIsEnabled(bool bInIsEnabled)
	{
		__SetIsEnabled_Internal(NativePtr, bInIsEnabled);
	}

	public void SetFocus()
	{
		__SetFocus_Internal(NativePtr);
	}

	public void SetCursor(EMouseCursor InCursor)
	{
		__SetCursor_Internal(NativePtr, InCursor);
	}

	public void ResetCursor()
	{
		__ResetCursor_Internal(NativePtr);
	}

	public void RemoveFromParent()
	{
		__RemoveFromParent_Internal(NativePtr);
	}

	public bool IsVisible()
	{
		return __IsVisible_Internal(NativePtr);
	}

	public bool IsHovered()
	{
		return __IsHovered_Internal(NativePtr);
	}

	public void InvalidateLayoutAndVolatility()
	{
		__InvalidateLayoutAndVolatility_Internal(NativePtr);
	}

	public bool HasUserFocusedDescendants(APlayerController? PlayerController)
	{
		return __HasUserFocusedDescendants_Internal(NativePtr, PlayerController?.NativePtr ?? IntPtr.Zero);
	}

	public bool HasUserFocus(APlayerController? PlayerController)
	{
		return __HasUserFocus_Internal(NativePtr, PlayerController?.NativePtr ?? IntPtr.Zero);
	}

	public bool HasMouseCaptureByUser(int UserIndex, int PointerIndex = -1)
	{
		return __HasMouseCaptureByUser_Internal(NativePtr, UserIndex, PointerIndex);
	}

	public bool HasMouseCapture()
	{
		return __HasMouseCapture_Internal(NativePtr);
	}

	public bool HasKeyboardFocus()
	{
		return __HasKeyboardFocus_Internal(NativePtr);
	}

	public bool HasFocusedDescendants()
	{
		return __HasFocusedDescendants_Internal(NativePtr);
	}

	public bool HasAnyUserFocus()
	{
		return __HasAnyUserFocus_Internal(NativePtr);
	}

	public ESlateVisibility GetVisibility()
	{
		return __GetVisibility_Internal(NativePtr);
	}

	public float GetRenderTransformAngle()
	{
		return __GetRenderTransformAngle_Internal(NativePtr);
	}

	public float GetRenderOpacity()
	{
		return __GetRenderOpacity_Internal(NativePtr);
	}

	public UPanelWidget? GetParent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UPanelWidget>(__GetParent_Internal(NativePtr));
	}

	public APlayerController? GetOwningPlayer()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<APlayerController>(__GetOwningPlayer_Internal(NativePtr));
	}

	public bool GetIsEnabled()
	{
		return __GetIsEnabled_Internal(NativePtr);
	}

	public UGameInstance? GetGameInstance()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UGameInstance>(__GetGameInstance_Internal(NativePtr));
	}

	public FVector2D GetDesiredSize()
	{
		return __GetDesiredSize_Internal(NativePtr);
	}

	public FText GetAccessibleText()
	{
		return new FText(__GetAccessibleText_Internal(NativePtr), null);
	}

	public FText GetAccessibleSummaryText()
	{
		return new FText(__GetAccessibleSummaryText_Internal(NativePtr), null);
	}

	public void ForceVolatile(bool bForce)
	{
		__ForceVolatile_Internal(NativePtr, bForce);
	}

	public void ForceLayoutPrepass()
	{
		__ForceLayoutPrepass_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVisibility_Internal(nint @this, ESlateVisibility InVisibility);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUserFocus_Internal(nint @this, nint PlayerController);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetToolTipText_Internal(nint @this, nint InToolTipText);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetToolTip_Internal(nint @this, nint Widget);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRenderTranslation_Internal(nint @this, FVector2D Translation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRenderTransformPivot_Internal(nint @this, FVector2D Pivot);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRenderTransformAngle_Internal(nint @this, float Angle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRenderShear_Internal(nint @this, FVector2D Shear);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRenderScale_Internal(nint @this, FVector2D Scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRenderOpacity_Internal(nint @this, float InOpacity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNavigationRuleExplicit_Internal(nint @this, EUINavigation Direction, nint InWidget);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNavigationRuleCustomBoundary_Internal(nint @this, EUINavigation Direction, nint InCustomDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNavigationRuleCustom_Internal(nint @this, EUINavigation Direction, nint InCustomDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKeyboardFocus_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsEnabled_Internal(nint @this, bool bInIsEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFocus_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCursor_Internal(nint @this, TEnumAsByte<EMouseCursor> InCursor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetCursor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveFromParent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsVisible_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsHovered_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InvalidateLayoutAndVolatility_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasUserFocusedDescendants_Internal(nint @this, nint PlayerController);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasUserFocus_Internal(nint @this, nint PlayerController);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasMouseCaptureByUser_Internal(nint @this, int UserIndex, int PointerIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasMouseCapture_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasKeyboardFocus_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasFocusedDescendants_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasAnyUserFocus_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern ESlateVisibility __GetVisibility_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetRenderTransformAngle_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetRenderOpacity_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetParent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetOwningPlayer_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetIsEnabled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetGameInstance_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetDesiredSize_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAccessibleText_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAccessibleSummaryText_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ForceVolatile_Internal(nint @this, bool bForce);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ForceLayoutPrepass_Internal(nint @this);

	static UWidget()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/UMG.Widget");
	}

	protected UWidget()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UWidget(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
