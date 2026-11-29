#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/UMG.UserWidget")]
[UnrealStructLayout(1160, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1160)]
public abstract class UUserWidget : UWidget, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __PreConstruct_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsDesignTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsInteractable_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	public new const string __ObjectPath = "/Script/UMG.UserWidget";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ColorAndOpacity;

	internal static int __PropertyOffset_ColorAndOpacityDelegate;

	private FGetLinearColor? _ColorAndOpacityDelegate;

	internal static int __PropertyOffset_ForegroundColor;

	private FSlateColor? _ForegroundColor;

	internal static int __PropertyOffset_ForegroundColorDelegate;

	private FGetSlateColor? _ForegroundColorDelegate;

	internal static int __PropertyOffset_OnVisibilityChanged;

	private FOnVisibilityChangedEvent? _OnVisibilityChanged;

	internal static int __PropertyOffset_Padding;

	internal static int __PropertyOffset_WidgetTree;

	internal static int __PropertyOffset_Priority;

	internal static int __PropertyOffset_bSupportsKeyboardFocus_DEPRECATED;

	internal static byte __PropertyMask_bSupportsKeyboardFocus_DEPRECATED;

	internal static int __PropertyOffset_bIsFocusable;

	internal static byte __PropertyMask_bIsFocusable;

	internal static int __PropertyOffset_bStopAction;

	internal static byte __PropertyMask_bStopAction;

	internal static int __PropertyOffset_bHasScriptImplementedTick;

	internal static byte __PropertyMask_bHasScriptImplementedTick;

	internal static int __PropertyOffset_bHasScriptImplementedPaint;

	internal static byte __PropertyMask_bHasScriptImplementedPaint;

	internal static int __PropertyOffset_bRemovedFromWorld;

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

	public FGetLinearColor ColorAndOpacityDelegate
	{
		get
		{
			FastCheckIsValid();
			return _ColorAndOpacityDelegate ?? (_ColorAndOpacityDelegate = new FGetLinearColor(NativePtr + __PropertyOffset_ColorAndOpacityDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_ColorAndOpacityDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSlateColor ForegroundColor
	{
		get
		{
			FastCheckIsValid();
			return _ForegroundColor ?? (_ForegroundColor = new FSlateColor(NativePtr + __PropertyOffset_ForegroundColor, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSlateColor.StaticStruct(), NativePtr + __PropertyOffset_ForegroundColor, value.NativePtr);
		}
	}

	public FGetSlateColor ForegroundColorDelegate
	{
		get
		{
			FastCheckIsValid();
			return _ForegroundColorDelegate ?? (_ForegroundColorDelegate = new FGetSlateColor(NativePtr + __PropertyOffset_ForegroundColorDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_ForegroundColorDelegate, value?.NativePtr ?? 0);
		}
	}

	public FOnVisibilityChangedEvent OnVisibilityChanged
	{
		get
		{
			FastCheckIsValid();
			return _OnVisibilityChanged ?? (_OnVisibilityChanged = new FOnVisibilityChangedEvent(NativePtr + __PropertyOffset_OnVisibilityChanged, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnVisibilityChanged, value?.NativePtr ?? 0);
		}
	}

	public unsafe FMargin Padding
	{
		get
		{
			return *(FMargin*)(NativePtr + __PropertyOffset_Padding);
		}
		set
		{
			*(FMargin*)(NativePtr + __PropertyOffset_Padding) = value;
		}
	}

	public unsafe UWidgetTree? WidgetTree
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UWidgetTree>((void**)(NativePtr + __PropertyOffset_WidgetTree));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_WidgetTree), value);
		}
	}

	public unsafe int Priority
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Priority);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Priority) = value;
		}
	}

	public unsafe bool bSupportsKeyboardFocus_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSupportsKeyboardFocus_DEPRECATED) & __PropertyMask_bSupportsKeyboardFocus_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSupportsKeyboardFocus_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSupportsKeyboardFocus_DEPRECATED) & ~__PropertyMask_bSupportsKeyboardFocus_DEPRECATED) | (value ? __PropertyMask_bSupportsKeyboardFocus_DEPRECATED : 0));
		}
	}

	public unsafe bool bIsFocusable
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsFocusable) & __PropertyMask_bIsFocusable) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsFocusable) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsFocusable) & ~__PropertyMask_bIsFocusable) | (value ? __PropertyMask_bIsFocusable : 0));
		}
	}

	public unsafe bool bStopAction
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bStopAction) & __PropertyMask_bStopAction) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bStopAction) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bStopAction) & ~__PropertyMask_bStopAction) | (value ? __PropertyMask_bStopAction : 0));
		}
	}

	public unsafe bool bHasScriptImplementedTick
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHasScriptImplementedTick) & __PropertyMask_bHasScriptImplementedTick) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHasScriptImplementedTick) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHasScriptImplementedTick) & ~__PropertyMask_bHasScriptImplementedTick) | (value ? __PropertyMask_bHasScriptImplementedTick : 0));
		}
	}

	public unsafe bool bHasScriptImplementedPaint
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHasScriptImplementedPaint) & __PropertyMask_bHasScriptImplementedPaint) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHasScriptImplementedPaint) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHasScriptImplementedPaint) & ~__PropertyMask_bHasScriptImplementedPaint) | (value ? __PropertyMask_bHasScriptImplementedPaint : 0));
		}
	}

	public unsafe bool bRemovedFromWorld
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRemovedFromWorld);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRemovedFromWorld) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void UnregisterInputComponent()
	{
		__UnregisterInputComponent_Internal(NativePtr);
	}

	public void StopListeningForInputAction(FName ActionName, EInputEvent EventType)
	{
		__StopListeningForInputAction_Internal(NativePtr, ActionName, EventType);
	}

	public void StopListeningForAllInputActions()
	{
		__StopListeningForAllInputActions_Internal(NativePtr);
	}

	public void StopAnimationsAndLatentActions()
	{
		__StopAnimationsAndLatentActions_Internal(NativePtr);
	}

	public void StopAllAnimations()
	{
		__StopAllAnimations_Internal(NativePtr);
	}

	public void SetPositionInViewport(FVector2D Position, bool bRemoveDPIScale = true)
	{
		__SetPositionInViewport_Internal(NativePtr, Position, bRemoveDPIScale);
	}

	public void SetPadding(FMargin InPadding)
	{
		__SetPadding_Internal(NativePtr, InPadding);
	}

	public void SetOwningPlayer(APlayerController? LocalPlayerController)
	{
		__SetOwningPlayer_Internal(NativePtr, LocalPlayerController?.NativePtr ?? IntPtr.Zero);
	}

	public void SetInputActionPriority(int NewPriority)
	{
		__SetInputActionPriority_Internal(NativePtr, NewPriority);
	}

	public void SetInputActionBlocking(bool bShouldBlock)
	{
		__SetInputActionBlocking_Internal(NativePtr, bShouldBlock);
	}

	public void SetForegroundColor(FSlateColor? InForegroundColor)
	{
		__SetForegroundColor_Internal(NativePtr, (InForegroundColor ?? new FSlateColor()).NativePtr);
	}

	public void SetDesiredSizeInViewport(FVector2D Size)
	{
		__SetDesiredSizeInViewport_Internal(NativePtr, Size);
	}

	public void SetColorAndOpacity(FLinearColor InColorAndOpacity)
	{
		__SetColorAndOpacity_Internal(NativePtr, InColorAndOpacity);
	}

	public void SetAnchorsInViewport(FAnchors? Anchors)
	{
		__SetAnchorsInViewport_Internal(NativePtr, (Anchors ?? new FAnchors()).NativePtr);
	}

	public void SetAlignmentInViewport(FVector2D Alignment)
	{
		__SetAlignmentInViewport_Internal(NativePtr, Alignment);
	}

	public void RemoveFromViewport()
	{
		__RemoveFromViewport_Internal(NativePtr);
	}

	public void RegisterInputComponent()
	{
		__RegisterInputComponent_Internal(NativePtr);
	}

	public virtual void PreConstruct(bool IsDesignTime)
	{
		__PreConstruct_Internal(NativePtr, IsDesignTime);
	}

	public virtual void OnMouseCaptureLost()
	{
		__OnMouseCaptureLost_Internal(NativePtr);
	}

	public virtual void OnInitialized()
	{
		__OnInitialized_Internal(NativePtr);
	}

	public void ListenForInputAction(FName ActionName, EInputEvent EventType, bool bConsume, FOnInputAction? Callback)
	{
		__ListenForInputAction_Internal(NativePtr, ActionName, EventType, bConsume, Callback?.NativePtr ?? 0);
	}

	public bool IsPlayingAnimation()
	{
		return __IsPlayingAnimation_Internal(NativePtr);
	}

	public bool IsListeningForInputAction(FName ActionName)
	{
		return __IsListeningForInputAction_Internal(NativePtr, ActionName);
	}

	public bool IsInViewport()
	{
		return __IsInViewport_Internal(NativePtr);
	}

	public virtual bool IsInteractable()
	{
		return __IsInteractable_Internal(NativePtr);
	}

	public bool IsAnyAnimationPlaying()
	{
		return __IsAnyAnimationPlaying_Internal(NativePtr);
	}

	public APawn? GetOwningPlayerPawn()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(__GetOwningPlayerPawn_Internal(NativePtr));
	}

	public APlayerCameraManager? GetOwningPlayerCameraManager()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<APlayerCameraManager>(__GetOwningPlayerCameraManager_Internal(NativePtr));
	}

	public bool GetIsVisible()
	{
		return __GetIsVisible_Internal(NativePtr);
	}

	public FAnchors GetAnchorsInViewport()
	{
		return new FAnchors(__GetAnchorsInViewport_Internal(NativePtr), null);
	}

	public FVector2D GetAlignmentInViewport()
	{
		return __GetAlignmentInViewport_Internal(NativePtr);
	}

	public void FlushAnimations()
	{
		__FlushAnimations_Internal(NativePtr);
	}

	public virtual void Destruct()
	{
		__Destruct_Internal(NativePtr);
	}

	public virtual void Construct()
	{
		__Construct_Internal(NativePtr);
	}

	public void CancelLatentActions()
	{
		__CancelLatentActions_Internal(NativePtr);
	}

	public void AddToViewport(int ZOrder = 0)
	{
		__AddToViewport_Internal(NativePtr, ZOrder);
	}

	public bool AddToPlayerScreen(int ZOrder = 0)
	{
		return __AddToPlayerScreen_Internal(NativePtr, ZOrder);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnregisterInputComponent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopListeningForInputAction_Internal(nint @this, FName ActionName, TEnumAsByte<EInputEvent> EventType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopListeningForAllInputActions_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopAnimationsAndLatentActions_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopAllAnimations_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPositionInViewport_Internal(nint @this, FVector2D Position, bool bRemoveDPIScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPadding_Internal(nint @this, FMargin InPadding);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOwningPlayer_Internal(nint @this, nint LocalPlayerController);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetInputActionPriority_Internal(nint @this, int NewPriority);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetInputActionBlocking_Internal(nint @this, bool bShouldBlock);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetForegroundColor_Internal(nint @this, nint InForegroundColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDesiredSizeInViewport_Internal(nint @this, FVector2D Size);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetColorAndOpacity_Internal(nint @this, FLinearColor InColorAndOpacity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAnchorsInViewport_Internal(nint @this, nint Anchors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAlignmentInViewport_Internal(nint @this, FVector2D Alignment);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveFromViewport_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterInputComponent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PreConstruct_Internal(nint @this, bool IsDesignTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnMouseCaptureLost_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnInitialized_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ListenForInputAction_Internal(nint @this, FName ActionName, TEnumAsByte<EInputEvent> EventType, bool bConsume, nint Callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPlayingAnimation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsListeningForInputAction_Internal(nint @this, FName ActionName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsInViewport_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsInteractable_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsAnyAnimationPlaying_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetOwningPlayerPawn_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetOwningPlayerCameraManager_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetIsVisible_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAnchorsInViewport_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetAlignmentInViewport_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __FlushAnimations_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Destruct_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Construct_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CancelLatentActions_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddToViewport_Internal(nint @this, int ZOrder);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __AddToPlayerScreen_Internal(nint @this, int ZOrder);

	static UUserWidget()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/UMG.UserWidget");
	}

	protected UUserWidget()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UUserWidget(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
