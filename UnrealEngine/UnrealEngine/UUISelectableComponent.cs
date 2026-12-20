#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UISelectableComponent")]
[UnrealStructLayout(1040, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1040)]
public class UUISelectableComponent : ULGUIBehaviour, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UISelectableComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TransitionActor;

	internal static int __PropertyOffset_AllowEventBubbleUp;

	internal static int __PropertyOffset_TransitionTweener;

	internal static int __PropertyOffset_NormalColor;

	internal static int __PropertyOffset_HighlightedColor;

	internal static int __PropertyOffset_PressedColor;

	internal static int __PropertyOffset_DisabledColor;

	internal static int __PropertyOffset_SelectedColor;

	internal static int __PropertyOffset_FadeDuration;

	internal static int __PropertyOffset_NormalSprite;

	internal static int __PropertyOffset_HighlightedSprite;

	internal static int __PropertyOffset_PressedSprite;

	internal static int __PropertyOffset_DisabledSprite;

	internal static int __PropertyOffset_SelectedSprite;

	internal static int __PropertyOffset_NormalItem;

	internal static int __PropertyOffset_HighlightedItem;

	internal static int __PropertyOffset_PressedItem;

	internal static int __PropertyOffset_DisabledItem;

	internal static int __PropertyOffset_SelectedItem;

	internal static int __PropertyOffset_CurrentSelectionState;

	internal static int __PropertyOffset_bApplyColorToChildren;

	internal static int __PropertyOffset_bAutoScrollOnSelected;

	internal static int __PropertyOffset_NavigationGroupParentComponentActor;

	internal static int __PropertyOffset_NavigationGroupParentComponent;

	internal static int __PropertyOffset_NavigationGroupComponentActor;

	internal static int __PropertyOffset_ScrollViewActor;

	internal static int __PropertyOffset_ScrollViewComponent;

	internal static int __PropertyOffset_TransitionComp;

	internal static int __PropertyOffset_NavigationLeft;

	internal static int __PropertyOffset_NavigationRight;

	internal static int __PropertyOffset_NavigationUp;

	internal static int __PropertyOffset_NavigationDown;

	internal static int __PropertyOffset_NavigationNext;

	internal static int __PropertyOffset_NavigationPrev;

	internal static int __PropertyOffset_AllAnims;

	private TArray<ULevelSequence>? _AllAnims;

	internal static int __PropertyOffset_OnSelfInteractiveChanged;

	private FLGUISelfInteractiveDelegate? _OnSelfInteractiveChanged;

	internal static int __PropertyOffset_IsSelfInteractive;

	internal static int __PropertyOffset_bCanClickWhenDisable;

	internal static int __PropertyOffset_FocusListenerDelegate;

	private FLGUIFocusListenerDelegate? _FocusListenerDelegate;

	internal static int __PropertyOffset_UnFocusListenerDelegate;

	private FLGUIUnFocusListenerDelegate? _UnFocusListenerDelegate;

	internal static int __PropertyOffset_bEnterExitIndependentOfChildren;

	internal static int __PropertyOffset_bSheildStateChangeExpression;

	public unsafe TWeakObjectPtr<AUIBaseActor> TransitionActor
	{
		get
		{
			return *(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_TransitionActor);
		}
		set
		{
			*(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_TransitionActor) = value;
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

	public unsafe ULTweener? TransitionTweener
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULTweener>((void**)(NativePtr + __PropertyOffset_TransitionTweener));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_TransitionTweener), value);
		}
	}

	public unsafe FColor NormalColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_NormalColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_NormalColor) = value;
		}
	}

	public unsafe FColor HighlightedColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_HighlightedColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_HighlightedColor) = value;
		}
	}

	public unsafe FColor PressedColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_PressedColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_PressedColor) = value;
		}
	}

	public unsafe FColor DisabledColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_DisabledColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_DisabledColor) = value;
		}
	}

	public unsafe FColor SelectedColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_SelectedColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_SelectedColor) = value;
		}
	}

	public unsafe float FadeDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FadeDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FadeDuration) = value;
		}
	}

	public unsafe ULGUISpriteData_BaseObject? NormalSprite
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUISpriteData_BaseObject>((void**)(NativePtr + __PropertyOffset_NormalSprite));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NormalSprite), value);
		}
	}

	public unsafe ULGUISpriteData_BaseObject? HighlightedSprite
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUISpriteData_BaseObject>((void**)(NativePtr + __PropertyOffset_HighlightedSprite));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_HighlightedSprite), value);
		}
	}

	public unsafe ULGUISpriteData_BaseObject? PressedSprite
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUISpriteData_BaseObject>((void**)(NativePtr + __PropertyOffset_PressedSprite));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PressedSprite), value);
		}
	}

	public unsafe ULGUISpriteData_BaseObject? DisabledSprite
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUISpriteData_BaseObject>((void**)(NativePtr + __PropertyOffset_DisabledSprite));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DisabledSprite), value);
		}
	}

	public unsafe ULGUISpriteData_BaseObject? SelectedSprite
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUISpriteData_BaseObject>((void**)(NativePtr + __PropertyOffset_SelectedSprite));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SelectedSprite), value);
		}
	}

	public unsafe TWeakObjectPtr<AUIBaseActor> NormalItem
	{
		get
		{
			return *(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_NormalItem);
		}
		set
		{
			*(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_NormalItem) = value;
		}
	}

	public unsafe TWeakObjectPtr<AUIBaseActor> HighlightedItem
	{
		get
		{
			return *(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_HighlightedItem);
		}
		set
		{
			*(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_HighlightedItem) = value;
		}
	}

	public unsafe TWeakObjectPtr<AUIBaseActor> PressedItem
	{
		get
		{
			return *(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_PressedItem);
		}
		set
		{
			*(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_PressedItem) = value;
		}
	}

	public unsafe TWeakObjectPtr<AUIBaseActor> DisabledItem
	{
		get
		{
			return *(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_DisabledItem);
		}
		set
		{
			*(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_DisabledItem) = value;
		}
	}

	public unsafe TWeakObjectPtr<AUIBaseActor> SelectedItem
	{
		get
		{
			return *(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_SelectedItem);
		}
		set
		{
			*(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_SelectedItem) = value;
		}
	}

	public unsafe EUISelectableSelectionState CurrentSelectionState
	{
		get
		{
			return *(EUISelectableSelectionState*)(NativePtr + __PropertyOffset_CurrentSelectionState);
		}
		set
		{
			*(EUISelectableSelectionState*)(NativePtr + __PropertyOffset_CurrentSelectionState) = value;
		}
	}

	public unsafe bool bApplyColorToChildren
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bApplyColorToChildren);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bApplyColorToChildren) = value;
		}
	}

	public unsafe bool bAutoScrollOnSelected
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAutoScrollOnSelected);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAutoScrollOnSelected) = value;
		}
	}

	public unsafe TWeakObjectPtr<AActor> NavigationGroupParentComponentActor
	{
		get
		{
			return *(TWeakObjectPtr<AActor>*)(NativePtr + __PropertyOffset_NavigationGroupParentComponentActor);
		}
		set
		{
			*(TWeakObjectPtr<AActor>*)(NativePtr + __PropertyOffset_NavigationGroupParentComponentActor) = value;
		}
	}

	public unsafe TWeakObjectPtr<UUISelectableComponent> NavigationGroupParentComponent
	{
		get
		{
			return *(TWeakObjectPtr<UUISelectableComponent>*)(NativePtr + __PropertyOffset_NavigationGroupParentComponent);
		}
		set
		{
			*(TWeakObjectPtr<UUISelectableComponent>*)(NativePtr + __PropertyOffset_NavigationGroupParentComponent) = value;
		}
	}

	public unsafe TWeakObjectPtr<AActor> NavigationGroupComponentActor
	{
		get
		{
			return *(TWeakObjectPtr<AActor>*)(NativePtr + __PropertyOffset_NavigationGroupComponentActor);
		}
		set
		{
			*(TWeakObjectPtr<AActor>*)(NativePtr + __PropertyOffset_NavigationGroupComponentActor) = value;
		}
	}

	public unsafe TWeakObjectPtr<AActor> ScrollViewActor
	{
		get
		{
			return *(TWeakObjectPtr<AActor>*)(NativePtr + __PropertyOffset_ScrollViewActor);
		}
		set
		{
			*(TWeakObjectPtr<AActor>*)(NativePtr + __PropertyOffset_ScrollViewActor) = value;
		}
	}

	public unsafe TWeakObjectPtr<UUIScrollViewWithScrollbarComponent> ScrollViewComponent
	{
		get
		{
			return *(TWeakObjectPtr<UUIScrollViewWithScrollbarComponent>*)(NativePtr + __PropertyOffset_ScrollViewComponent);
		}
		set
		{
			*(TWeakObjectPtr<UUIScrollViewWithScrollbarComponent>*)(NativePtr + __PropertyOffset_ScrollViewComponent) = value;
		}
	}

	public unsafe TWeakObjectPtr<UUISelectableTransitionComponent> TransitionComp
	{
		get
		{
			return *(TWeakObjectPtr<UUISelectableTransitionComponent>*)(NativePtr + __PropertyOffset_TransitionComp);
		}
		set
		{
			*(TWeakObjectPtr<UUISelectableTransitionComponent>*)(NativePtr + __PropertyOffset_TransitionComp) = value;
		}
	}

	public unsafe EUISelectableNavigationMode NavigationLeft
	{
		get
		{
			return *(EUISelectableNavigationMode*)(NativePtr + __PropertyOffset_NavigationLeft);
		}
		set
		{
			*(EUISelectableNavigationMode*)(NativePtr + __PropertyOffset_NavigationLeft) = value;
		}
	}

	public unsafe EUISelectableNavigationMode NavigationRight
	{
		get
		{
			return *(EUISelectableNavigationMode*)(NativePtr + __PropertyOffset_NavigationRight);
		}
		set
		{
			*(EUISelectableNavigationMode*)(NativePtr + __PropertyOffset_NavigationRight) = value;
		}
	}

	public unsafe EUISelectableNavigationMode NavigationUp
	{
		get
		{
			return *(EUISelectableNavigationMode*)(NativePtr + __PropertyOffset_NavigationUp);
		}
		set
		{
			*(EUISelectableNavigationMode*)(NativePtr + __PropertyOffset_NavigationUp) = value;
		}
	}

	public unsafe EUISelectableNavigationMode NavigationDown
	{
		get
		{
			return *(EUISelectableNavigationMode*)(NativePtr + __PropertyOffset_NavigationDown);
		}
		set
		{
			*(EUISelectableNavigationMode*)(NativePtr + __PropertyOffset_NavigationDown) = value;
		}
	}

	public unsafe EUISelectableNavigationMode NavigationNext
	{
		get
		{
			return *(EUISelectableNavigationMode*)(NativePtr + __PropertyOffset_NavigationNext);
		}
		set
		{
			*(EUISelectableNavigationMode*)(NativePtr + __PropertyOffset_NavigationNext) = value;
		}
	}

	public unsafe EUISelectableNavigationMode NavigationPrev
	{
		get
		{
			return *(EUISelectableNavigationMode*)(NativePtr + __PropertyOffset_NavigationPrev);
		}
		set
		{
			*(EUISelectableNavigationMode*)(NativePtr + __PropertyOffset_NavigationPrev) = value;
		}
	}

	public TArray<ULevelSequence> AllAnims
	{
		get
		{
			FastCheckIsValid();
			return _AllAnims ?? (_AllAnims = new TArray<ULevelSequence>(NativePtr + __PropertyOffset_AllAnims, this));
		}
		set
		{
			AllAnims.CopyAssign(value);
		}
	}

	public FLGUISelfInteractiveDelegate OnSelfInteractiveChanged
	{
		get
		{
			FastCheckIsValid();
			return _OnSelfInteractiveChanged ?? (_OnSelfInteractiveChanged = new FLGUISelfInteractiveDelegate(NativePtr + __PropertyOffset_OnSelfInteractiveChanged, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnSelfInteractiveChanged, value?.NativePtr ?? 0);
		}
	}

	public unsafe bool IsSelfInteractive
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsSelfInteractive);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsSelfInteractive) = value;
		}
	}

	public unsafe bool bCanClickWhenDisable
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCanClickWhenDisable);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCanClickWhenDisable) = value;
		}
	}

	public FLGUIFocusListenerDelegate FocusListenerDelegate
	{
		get
		{
			FastCheckIsValid();
			return _FocusListenerDelegate ?? (_FocusListenerDelegate = new FLGUIFocusListenerDelegate(NativePtr + __PropertyOffset_FocusListenerDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_FocusListenerDelegate, value?.NativePtr ?? 0);
		}
	}

	public FLGUIUnFocusListenerDelegate UnFocusListenerDelegate
	{
		get
		{
			FastCheckIsValid();
			return _UnFocusListenerDelegate ?? (_UnFocusListenerDelegate = new FLGUIUnFocusListenerDelegate(NativePtr + __PropertyOffset_UnFocusListenerDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_UnFocusListenerDelegate, value?.NativePtr ?? 0);
		}
	}

	public unsafe bool bEnterExitIndependentOfChildren
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnterExitIndependentOfChildren);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnterExitIndependentOfChildren) = value;
		}
	}

	public unsafe bool bSheildStateChangeExpression
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSheildStateChangeExpression);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSheildStateChangeExpression) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUISelectableComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUISelectableComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetTransitionTarget(AUIBaseActor? value)
	{
		__SetTransitionTarget_Internal(NativePtr, value?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetShieldPCPress(bool Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetShieldMobileHighlight(bool Value);

	public void SetSelfInteractive(bool InteractiveEnable)
	{
		__SetSelfInteractive_Internal(NativePtr, InteractiveEnable);
	}

	public void SetSelectionState(EUISelectableSelectionState NewState)
	{
		__SetSelectionState_Internal(NativePtr, NewState);
	}

	public static void SetSelectableDelegate(in FLGUISelectableDelegate? Delegate)
	{
		__SetSelectableDelegate_Internal(Delegate?.NativePtr ?? 0);
	}

	public void SetScrollView(UUIScrollViewWithScrollbarComponent? Component)
	{
		__SetScrollView_Internal(NativePtr, Component?.NativePtr ?? IntPtr.Zero);
	}

	public void SetPressedSprite(ULGUISpriteData_BaseObject? NewSprite)
	{
		__SetPressedSprite_Internal(NativePtr, NewSprite?.NativePtr ?? IntPtr.Zero);
	}

	public void SetPressedColor(FColor NewColor)
	{
		__SetPressedColor_Internal(NativePtr, NewColor);
	}

	public void SetNormalSprite(ULGUISpriteData_BaseObject? NewSprite)
	{
		__SetNormalSprite_Internal(NativePtr, NewSprite?.NativePtr ?? IntPtr.Zero);
	}

	public void SetNormalColor(FColor NewColor)
	{
		__SetNormalColor_Internal(NativePtr, NewColor);
	}

	public void SetNavigationUpExplicit(UUISelectableComponent? value)
	{
		__SetNavigationUpExplicit_Internal(NativePtr, value?.NativePtr ?? IntPtr.Zero);
	}

	public void SetNavigationUp(EUISelectableNavigationMode value)
	{
		__SetNavigationUp_Internal(NativePtr, value);
	}

	public void SetNavigationRightExplicit(UUISelectableComponent? value)
	{
		__SetNavigationRightExplicit_Internal(NativePtr, value?.NativePtr ?? IntPtr.Zero);
	}

	public void SetNavigationRight(EUISelectableNavigationMode value)
	{
		__SetNavigationRight_Internal(NativePtr, value);
	}

	public void SetNavigationPrevExplicit(UUISelectableComponent? value)
	{
		__SetNavigationPrevExplicit_Internal(NativePtr, value?.NativePtr ?? IntPtr.Zero);
	}

	public void SetNavigationPrev(EUISelectableNavigationMode value)
	{
		__SetNavigationPrev_Internal(NativePtr, value);
	}

	public void SetNavigationNextExplicit(UUISelectableComponent? value)
	{
		__SetNavigationNextExplicit_Internal(NativePtr, value?.NativePtr ?? IntPtr.Zero);
	}

	public void SetNavigationNext(EUISelectableNavigationMode value)
	{
		__SetNavigationNext_Internal(NativePtr, value);
	}

	public void SetNavigationLeftExplicit(UUISelectableComponent? value)
	{
		__SetNavigationLeftExplicit_Internal(NativePtr, value?.NativePtr ?? IntPtr.Zero);
	}

	public void SetNavigationLeft(EUISelectableNavigationMode value)
	{
		__SetNavigationLeft_Internal(NativePtr, value);
	}

	public void SetNavigationGroupParent(UUISelectableComponent? Component)
	{
		__SetNavigationGroupParent_Internal(NativePtr, Component?.NativePtr ?? IntPtr.Zero);
	}

	public void SetNavigationDownExplicit(UUISelectableComponent? value)
	{
		__SetNavigationDownExplicit_Internal(NativePtr, value?.NativePtr ?? IntPtr.Zero);
	}

	public void SetNavigationDown(EUISelectableNavigationMode value)
	{
		__SetNavigationDown_Internal(NativePtr, value);
	}

	public void SetIsCustomTransition(bool bIsCustomTransition)
	{
		__SetIsCustomTransition_Internal(NativePtr, bIsCustomTransition);
	}

	public void SetIsCustomAnim(bool bIsCustomAnim)
	{
		__SetIsCustomAnim_Internal(NativePtr, bIsCustomAnim);
	}

	public void SetHighlightedSprite(ULGUISpriteData_BaseObject? NewSprite)
	{
		__SetHighlightedSprite_Internal(NativePtr, NewSprite?.NativePtr ?? IntPtr.Zero);
	}

	public void SetHighlightedColor(FColor NewColor)
	{
		__SetHighlightedColor_Internal(NativePtr, NewColor);
	}

	public void SetCanClickWhenDisable(bool CanClickEnbale)
	{
		__SetCanClickWhenDisable_Internal(NativePtr, CanClickEnbale);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ResetSelectableDelegate();

	public void NotifyUnFocusListener()
	{
		__NotifyUnFocusListener_Internal(NativePtr);
	}

	public void NotifyFocusListener()
	{
		__NotifyFocusListener_Internal(NativePtr);
	}

	public bool IsInteractable()
	{
		return __IsInteractable_Internal(NativePtr);
	}

	public AUIBaseActor? GetTransitionTarget()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AUIBaseActor>(__GetTransitionTarget_Internal(NativePtr));
	}

	public bool GetSelfInteractive()
	{
		return __GetSelfInteractive_Internal(NativePtr);
	}

	public EUISelectableSelectionState GetSelectionState()
	{
		return __GetSelectionState_Internal(NativePtr);
	}

	public ULGUISpriteData_BaseObject? GetSelectedSprite()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUISpriteData_BaseObject>(__GetSelectedSprite_Internal(NativePtr));
	}

	public ULGUISpriteData_BaseObject? GetPressedSprite()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUISpriteData_BaseObject>(__GetPressedSprite_Internal(NativePtr));
	}

	public FColor GetPressedColor()
	{
		return __GetPressedColor_Internal(NativePtr);
	}

	public ULGUISpriteData_BaseObject? GetNormalSprite()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUISpriteData_BaseObject>(__GetNormalSprite_Internal(NativePtr));
	}

	public FColor GetNormalColor()
	{
		return __GetNormalColor_Internal(NativePtr);
	}

	public UUISelectableComponent? GetNavigationUpExplicit()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUISelectableComponent>(__GetNavigationUpExplicit_Internal(NativePtr));
	}

	public EUISelectableNavigationMode GetNavigationUp()
	{
		return __GetNavigationUp_Internal(NativePtr);
	}

	public UUISelectableComponent? GetNavigationRightExplicit()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUISelectableComponent>(__GetNavigationRightExplicit_Internal(NativePtr));
	}

	public EUISelectableNavigationMode GetNavigationRight()
	{
		return __GetNavigationRight_Internal(NativePtr);
	}

	public UUISelectableComponent? GetNavigationPrevExplicit()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUISelectableComponent>(__GetNavigationPrevExplicit_Internal(NativePtr));
	}

	public EUISelectableNavigationMode GetNavigationPrev()
	{
		return __GetNavigationPrev_Internal(NativePtr);
	}

	public UUISelectableComponent? GetNavigationNextExplicit()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUISelectableComponent>(__GetNavigationNextExplicit_Internal(NativePtr));
	}

	public EUISelectableNavigationMode GetNavigationNext()
	{
		return __GetNavigationNext_Internal(NativePtr);
	}

	public UUISelectableComponent? GetNavigationLeftExplicit()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUISelectableComponent>(__GetNavigationLeftExplicit_Internal(NativePtr));
	}

	public EUISelectableNavigationMode GetNavigationLeft()
	{
		return __GetNavigationLeft_Internal(NativePtr);
	}

	public UUISelectableComponent? GetNavigationDownExplicit()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUISelectableComponent>(__GetNavigationDownExplicit_Internal(NativePtr));
	}

	public EUISelectableNavigationMode GetNavigationDown()
	{
		return __GetNavigationDown_Internal(NativePtr);
	}

	public ULGUISpriteData_BaseObject? GetHighlightedSprite()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUISpriteData_BaseObject>(__GetHighlightedSprite_Internal(NativePtr));
	}

	public FColor GetHighlightedColor()
	{
		return __GetHighlightedColor_Internal(NativePtr);
	}

	public ULGUISpriteData_BaseObject? GetDisabledSprite()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUISpriteData_BaseObject>(__GetDisabledSprite_Internal(NativePtr));
	}

	public bool GetCanClickWhenDisable()
	{
		return __GetCanClickWhenDisable_Internal(NativePtr);
	}

	public void ApplySelectionState(bool bImmediateSet)
	{
		__ApplySelectionState_Internal(NativePtr, bImmediateSet);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTransitionTarget_Internal(nint @this, nint value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSelfInteractive_Internal(nint @this, bool InteractiveEnable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSelectionState_Internal(nint @this, EUISelectableSelectionState NewState);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSelectableDelegate_Internal(nint Delegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetScrollView_Internal(nint @this, nint Component);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPressedSprite_Internal(nint @this, nint NewSprite);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPressedColor_Internal(nint @this, FColor NewColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNormalSprite_Internal(nint @this, nint NewSprite);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNormalColor_Internal(nint @this, FColor NewColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNavigationUpExplicit_Internal(nint @this, nint value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNavigationUp_Internal(nint @this, EUISelectableNavigationMode value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNavigationRightExplicit_Internal(nint @this, nint value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNavigationRight_Internal(nint @this, EUISelectableNavigationMode value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNavigationPrevExplicit_Internal(nint @this, nint value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNavigationPrev_Internal(nint @this, EUISelectableNavigationMode value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNavigationNextExplicit_Internal(nint @this, nint value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNavigationNext_Internal(nint @this, EUISelectableNavigationMode value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNavigationLeftExplicit_Internal(nint @this, nint value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNavigationLeft_Internal(nint @this, EUISelectableNavigationMode value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNavigationGroupParent_Internal(nint @this, nint Component);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNavigationDownExplicit_Internal(nint @this, nint value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNavigationDown_Internal(nint @this, EUISelectableNavigationMode value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsCustomTransition_Internal(nint @this, bool bIsCustomTransition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsCustomAnim_Internal(nint @this, bool bIsCustomAnim);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetHighlightedSprite_Internal(nint @this, nint NewSprite);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetHighlightedColor_Internal(nint @this, FColor NewColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCanClickWhenDisable_Internal(nint @this, bool CanClickEnbale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __NotifyUnFocusListener_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __NotifyFocusListener_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsInteractable_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetTransitionTarget_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetSelfInteractive_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EUISelectableSelectionState __GetSelectionState_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSelectedSprite_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetPressedSprite_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FColor __GetPressedColor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNormalSprite_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FColor __GetNormalColor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNavigationUpExplicit_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EUISelectableNavigationMode __GetNavigationUp_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNavigationRightExplicit_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EUISelectableNavigationMode __GetNavigationRight_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNavigationPrevExplicit_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EUISelectableNavigationMode __GetNavigationPrev_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNavigationNextExplicit_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EUISelectableNavigationMode __GetNavigationNext_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNavigationLeftExplicit_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EUISelectableNavigationMode __GetNavigationLeft_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNavigationDownExplicit_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EUISelectableNavigationMode __GetNavigationDown_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetHighlightedSprite_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FColor __GetHighlightedColor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDisabledSprite_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetCanClickWhenDisable_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplySelectionState_Internal(nint @this, bool bImmediateSet);

	static UUISelectableComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UISelectableComponent");
	}

	protected UUISelectableComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
