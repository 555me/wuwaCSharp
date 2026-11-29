#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIScrollViewComponent")]
[UnrealStructLayout(656, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 656)]
public class UUIScrollViewComponent : ULGUIBehaviour, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIScrollViewComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Content;

	internal static int __PropertyOffset_Horizontal;

	internal static int __PropertyOffset_Vertical;

	internal static int __PropertyOffset_ScrollSensitivity;

	internal static int __PropertyOffset_AllowEventBubbleUp;

	internal static int __PropertyOffset_DecelerationRate;

	internal static int __PropertyOffset_ScrollToEaseType;

	internal static int __PropertyOffset_ScrollToDuration;

	internal static int __PropertyOffset_Elasticity;

	internal static int __PropertyOffset_ScrollOutOfRangeModulus;

	internal static int __PropertyOffset_bCallTweenerCompleteCallbackWhenKill;

	internal static int __PropertyOffset_bUnderSizeScrollEnabled;

	internal static int __PropertyOffset_CanScroll;

	internal static int __PropertyOffset_RayCastTargetForScrollView;

	internal static int __PropertyOffset_OnPointerBeginDragCallBack;

	private FLGUIDragDelegateOneParams? _OnPointerBeginDragCallBack;

	internal static int __PropertyOffset_OnPointerEndDragCallBack;

	private FLGUIDragDelegateOneParams? _OnPointerEndDragCallBack;

	internal static int __PropertyOffset_OnScrollViewDownUpCallback;

	private FLGUIScrollViewDownUp? _OnScrollViewDownUpCallback;

	internal static int __PropertyOffset_ContentUIItem;

	internal static int __PropertyOffset_ContentParentUIItem;

	internal static int __PropertyOffset_Progress;

	internal static int __PropertyOffset_Tweener;

	internal static int __PropertyOffset_OnScrollValueChange;

	private FLGUIScrollViewDynamicDelegate? _OnScrollValueChange;

	public unsafe TWeakObjectPtr<AUIBaseActor> Content
	{
		get
		{
			return *(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_Content);
		}
		set
		{
			*(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_Content) = value;
		}
	}

	public unsafe bool Horizontal
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_Horizontal);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_Horizontal) = value;
		}
	}

	public unsafe bool Vertical
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_Vertical);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_Vertical) = value;
		}
	}

	public unsafe float ScrollSensitivity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ScrollSensitivity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ScrollSensitivity) = value;
		}
	}

	public unsafe bool AllowEventBubbleUp
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_AllowEventBubbleUp);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_AllowEventBubbleUp) = value;
		}
	}

	public unsafe float DecelerationRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DecelerationRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DecelerationRate) = value;
		}
	}

	public unsafe LTweenEase ScrollToEaseType
	{
		get
		{
			return *(LTweenEase*)(NativePtr + __PropertyOffset_ScrollToEaseType);
		}
		set
		{
			*(LTweenEase*)(NativePtr + __PropertyOffset_ScrollToEaseType) = value;
		}
	}

	public unsafe float ScrollToDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ScrollToDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ScrollToDuration) = value;
		}
	}

	public unsafe float Elasticity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Elasticity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Elasticity) = value;
		}
	}

	public unsafe float ScrollOutOfRangeModulus
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ScrollOutOfRangeModulus);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ScrollOutOfRangeModulus) = value;
		}
	}

	public unsafe bool bCallTweenerCompleteCallbackWhenKill
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCallTweenerCompleteCallbackWhenKill);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCallTweenerCompleteCallbackWhenKill) = value;
		}
	}

	public unsafe bool bUnderSizeScrollEnabled
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUnderSizeScrollEnabled);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUnderSizeScrollEnabled) = value;
		}
	}

	public unsafe bool CanScroll
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_CanScroll);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_CanScroll) = value;
		}
	}

	public unsafe bool RayCastTargetForScrollView
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_RayCastTargetForScrollView);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_RayCastTargetForScrollView) = value;
		}
	}

	public FLGUIDragDelegateOneParams OnPointerBeginDragCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointerBeginDragCallBack ?? (_OnPointerBeginDragCallBack = new FLGUIDragDelegateOneParams(NativePtr + __PropertyOffset_OnPointerBeginDragCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointerBeginDragCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIDragDelegateOneParams OnPointerEndDragCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointerEndDragCallBack ?? (_OnPointerEndDragCallBack = new FLGUIDragDelegateOneParams(NativePtr + __PropertyOffset_OnPointerEndDragCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointerEndDragCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIScrollViewDownUp OnScrollViewDownUpCallback
	{
		get
		{
			FastCheckIsValid();
			return _OnScrollViewDownUpCallback ?? (_OnScrollViewDownUpCallback = new FLGUIScrollViewDownUp(NativePtr + __PropertyOffset_OnScrollViewDownUpCallback, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnScrollViewDownUpCallback, value?.NativePtr ?? 0);
		}
	}

	public unsafe TWeakObjectPtr<UUIItem> ContentUIItem
	{
		get
		{
			return *(TWeakObjectPtr<UUIItem>*)(NativePtr + __PropertyOffset_ContentUIItem);
		}
		set
		{
			*(TWeakObjectPtr<UUIItem>*)(NativePtr + __PropertyOffset_ContentUIItem) = value;
		}
	}

	public unsafe TWeakObjectPtr<UUIItem> ContentParentUIItem
	{
		get
		{
			return *(TWeakObjectPtr<UUIItem>*)(NativePtr + __PropertyOffset_ContentParentUIItem);
		}
		set
		{
			*(TWeakObjectPtr<UUIItem>*)(NativePtr + __PropertyOffset_ContentParentUIItem) = value;
		}
	}

	public unsafe FVector2D Progress
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_Progress);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_Progress) = value;
		}
	}

	public unsafe ULTweener? Tweener
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULTweener>((void**)(NativePtr + __PropertyOffset_Tweener));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Tweener), value);
		}
	}

	public FLGUIScrollViewDynamicDelegate OnScrollValueChange
	{
		get
		{
			FastCheckIsValid();
			return _OnScrollValueChange ?? (_OnScrollValueChange = new FLGUIScrollViewDynamicDelegate(NativePtr + __PropertyOffset_OnScrollValueChange, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnScrollValueChange, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIScrollViewComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIScrollViewComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void TriggerScrollEventManually(ULGUIPointerEventData? PointerEventData)
	{
		__TriggerScrollEventManually_Internal(NativePtr, PointerEventData?.NativePtr ?? IntPtr.Zero);
	}

	public void StopMovement()
	{
		__StopMovement_Internal(NativePtr);
	}

	public void SetVerticalVelocity(float Value)
	{
		__SetVerticalVelocity_Internal(NativePtr, Value);
	}

	public void SetVertical(bool Value)
	{
		__SetVertical_Internal(NativePtr, Value);
	}

	public void SetVelocity(float Value)
	{
		__SetVelocity_Internal(NativePtr, Value);
	}

	public void SetUnderSizeScrollEnabled(bool bEnabled)
	{
		__SetUnderSizeScrollEnabled_Internal(NativePtr, bEnabled);
	}

	public void SetScrollValue(FVector2D Value)
	{
		__SetScrollValue_Internal(NativePtr, Value);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetScrollUseDebug(bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetScrollSensitivityDebug(float value);

	public void SetScrollProgressIncrement(float Value)
	{
		__SetScrollProgressIncrement_Internal(NativePtr, Value);
	}

	public void SetScrollProgress(float Value)
	{
		__SetScrollProgress_Internal(NativePtr, Value);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetScrollOutOfRangeModulusDebug(float value);

	public void SetRayCastTargetForScrollView(bool newRayCastTarget)
	{
		__SetRayCastTargetForScrollView_Internal(NativePtr, newRayCastTarget);
	}

	public void SetHorizontalVelocity(float Value)
	{
		__SetHorizontalVelocity_Internal(NativePtr, Value);
	}

	public void SetHorizontal(bool Value)
	{
		__SetHorizontal_Internal(NativePtr, Value);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetElasticityDebug(float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetDecelerationRateDebug(float value);

	public void SetCanScroll(bool bCanScroll)
	{
		__SetCanScroll_Internal(NativePtr, bCanScroll);
	}

	public bool GetVertical()
	{
		return __GetVertical_Internal(NativePtr);
	}

	public FVector2D GetVelocity()
	{
		return __GetVelocity_Internal(NativePtr);
	}

	public bool GetUnderSizeScrollEnabled()
	{
		return __GetUnderSizeScrollEnabled_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetScrollUseDebug();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetScrollSensitivityDebug();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetScrollOutOfRangeModulusDebug();

	public bool GetRayCastTargetForScrollView()
	{
		return __GetRayCastTargetForScrollView_Internal(NativePtr);
	}

	public bool GetHorizontal()
	{
		return __GetHorizontal_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetElasticityDegbug();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetDecelerationRateDegbug();

	public AUIBaseActor? GetContent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AUIBaseActor>(__GetContent_Internal(NativePtr));
	}

	public bool GetCanScroll()
	{
		return __GetCanScroll_Internal(NativePtr);
	}

	public bool CheckContentUnderSize()
	{
		return __CheckContentUnderSize_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TriggerScrollEventManually_Internal(nint @this, nint PointerEventData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopMovement_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVerticalVelocity_Internal(nint @this, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVertical_Internal(nint @this, bool Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVelocity_Internal(nint @this, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUnderSizeScrollEnabled_Internal(nint @this, bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetScrollValue_Internal(nint @this, FVector2D Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetScrollProgressIncrement_Internal(nint @this, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetScrollProgress_Internal(nint @this, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRayCastTargetForScrollView_Internal(nint @this, bool newRayCastTarget);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetHorizontalVelocity_Internal(nint @this, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetHorizontal_Internal(nint @this, bool Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCanScroll_Internal(nint @this, bool bCanScroll);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetVertical_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetVelocity_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetUnderSizeScrollEnabled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetRayCastTargetForScrollView_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetHorizontal_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetContent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetCanScroll_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CheckContentUnderSize_Internal(nint @this);

	static UUIScrollViewComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIScrollViewComponent");
	}

	protected UUIScrollViewComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
