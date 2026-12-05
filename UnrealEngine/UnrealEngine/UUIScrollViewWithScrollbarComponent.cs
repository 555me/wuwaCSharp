using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIScrollViewWithScrollbarComponent")]
[UnrealStructLayout(728, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 728)]
public class UUIScrollViewWithScrollbarComponent : UUIScrollViewComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIScrollViewWithScrollbarComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Viewport;

	internal static int __PropertyOffset_HorizontalScrollbar;

	internal static int __PropertyOffset_VerticalScrollbar;

	internal static int __PropertyOffset_HorizontalScrollbarComp;

	internal static int __PropertyOffset_VerticalScrollbarComp;

	internal static int __PropertyOffset_IsChangeNavigation;

	internal static int __PropertyOffset_AllowScrollEventBubbleUp;

	public unsafe TWeakObjectPtr<AUIBaseActor> Viewport
	{
		get
		{
			return *(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_Viewport);
		}
		set
		{
			*(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_Viewport) = value;
		}
	}

	public unsafe TWeakObjectPtr<AUIBaseActor> HorizontalScrollbar
	{
		get
		{
			return *(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_HorizontalScrollbar);
		}
		set
		{
			*(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_HorizontalScrollbar) = value;
		}
	}

	public unsafe TWeakObjectPtr<AUIBaseActor> VerticalScrollbar
	{
		get
		{
			return *(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_VerticalScrollbar);
		}
		set
		{
			*(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_VerticalScrollbar) = value;
		}
	}

	public unsafe TWeakObjectPtr<UUIScrollbarComponent> HorizontalScrollbarComp
	{
		get
		{
			return *(TWeakObjectPtr<UUIScrollbarComponent>*)(NativePtr + __PropertyOffset_HorizontalScrollbarComp);
		}
		set
		{
			*(TWeakObjectPtr<UUIScrollbarComponent>*)(NativePtr + __PropertyOffset_HorizontalScrollbarComp) = value;
		}
	}

	public unsafe TWeakObjectPtr<UUIScrollbarComponent> VerticalScrollbarComp
	{
		get
		{
			return *(TWeakObjectPtr<UUIScrollbarComponent>*)(NativePtr + __PropertyOffset_VerticalScrollbarComp);
		}
		set
		{
			*(TWeakObjectPtr<UUIScrollbarComponent>*)(NativePtr + __PropertyOffset_VerticalScrollbarComp) = value;
		}
	}

	public unsafe bool IsChangeNavigation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsChangeNavigation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsChangeNavigation) = value;
		}
	}

	public unsafe bool AllowScrollEventBubbleUp
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_AllowScrollEventBubbleUp);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_AllowScrollEventBubbleUp) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIScrollViewWithScrollbarComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIScrollViewWithScrollbarComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UnBindParentUIItem(UUISelectableComponent? Component)
	{
		__UnBindParentUIItem_Internal(NativePtr, Component?.NativePtr ?? IntPtr.Zero);
	}

	public void ScrollToTopLater(UUIItem? UIItem, bool bTweenAnim = false)
	{
		__ScrollToTopLater_Internal(NativePtr, UIItem?.NativePtr ?? IntPtr.Zero, bTweenAnim);
	}

	public unsafe void ScrollToTop(ref FVector2D NewPosition, UUIItem? UIItem, bool bTweenAnim = false)
	{
		fixed (FVector2D* ptr = &NewPosition)
		{
			void* ptr2 = ptr;
			__ScrollToTop_Internal(NativePtr, ref NewPosition, UIItem?.NativePtr ?? IntPtr.Zero, bTweenAnim);
		}
	}

	public void ScrollToSelectableComponent(UUISelectableComponent? Component)
	{
		__ScrollToSelectableComponent_Internal(NativePtr, Component?.NativePtr ?? IntPtr.Zero);
	}

	public void ScrollToRightLater(UUIItem? UIItem, bool bTweenAnim = false)
	{
		__ScrollToRightLater_Internal(NativePtr, UIItem?.NativePtr ?? IntPtr.Zero, bTweenAnim);
	}

	public unsafe void ScrollToRight(ref FVector2D NewPosition, UUIItem? UIItem, bool bTweenAnim = false)
	{
		fixed (FVector2D* ptr = &NewPosition)
		{
			void* ptr2 = ptr;
			__ScrollToRight_Internal(NativePtr, ref NewPosition, UIItem?.NativePtr ?? IntPtr.Zero, bTweenAnim);
		}
	}

	public void ScrollToLeftLater(UUIItem? UIItem, bool bTweenAnim = false)
	{
		__ScrollToLeftLater_Internal(NativePtr, UIItem?.NativePtr ?? IntPtr.Zero, bTweenAnim);
	}

	public unsafe void ScrollToLeft(ref FVector2D NewPosition, UUIItem? UIItem, bool bTweenAnim = false)
	{
		fixed (FVector2D* ptr = &NewPosition)
		{
			void* ptr2 = ptr;
			__ScrollToLeft_Internal(NativePtr, ref NewPosition, UIItem?.NativePtr ?? IntPtr.Zero, bTweenAnim);
		}
	}

	public void ScrollToEnd()
	{
		__ScrollToEnd_Internal(NativePtr);
	}

	public void ScrollToBottomLater(UUIItem? UIItem, bool bTweenAnim = false)
	{
		__ScrollToBottomLater_Internal(NativePtr, UIItem?.NativePtr ?? IntPtr.Zero, bTweenAnim);
	}

	public unsafe void ScrollToBottom(ref FVector2D NewPosition, UUIItem? UIItem, bool bTweenAnim = false)
	{
		fixed (FVector2D* ptr = &NewPosition)
		{
			void* ptr2 = ptr;
			__ScrollToBottom_Internal(NativePtr, ref NewPosition, UIItem?.NativePtr ?? IntPtr.Zero, bTweenAnim);
		}
	}

	public void ScrollTo(UUIItem? UIItem, bool bTweenAnim = false)
	{
		__ScrollTo_Internal(NativePtr, UIItem?.NativePtr ?? IntPtr.Zero, bTweenAnim);
	}

	public void ResetIsChangeNavigation()
	{
		__ResetIsChangeNavigation_Internal(NativePtr);
	}

	public AUIBaseActor? GetViewport()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AUIBaseActor>(__GetViewport_Internal(NativePtr));
	}

	public AUIBaseActor? GetVerticalScrollbar()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AUIBaseActor>(__GetVerticalScrollbar_Internal(NativePtr));
	}

	public unsafe void GetOutOfBottomBoundsType(UUIItem? UIItem, ref EOutOfBoundsType OutOfTopOrBottomType, ref EOutOfBoundsType OutOfLeftOrRightType, float ErrorTolerance = 0f)
	{
		fixed (EOutOfBoundsType* ptr = &OutOfTopOrBottomType)
		{
			void* ptr2 = ptr;
			fixed (EOutOfBoundsType* ptr3 = &OutOfLeftOrRightType)
			{
				void* ptr4 = ptr3;
				__GetOutOfBottomBoundsType_Internal(NativePtr, UIItem?.NativePtr ?? IntPtr.Zero, ref OutOfTopOrBottomType, ref OutOfLeftOrRightType, ErrorTolerance);
			}
		}
	}

	public AUIBaseActor? GetHorizontalScrollbar()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AUIBaseActor>(__GetHorizontalScrollbar_Internal(NativePtr));
	}

	public UUISelectableComponent? FindNavigationComponent(UUISelectableComponent? Component, FVector Direction, UINavigationWrapMode Mode, bool bHasOtherNode = false)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUISelectableComponent>(__FindNavigationComponent_Internal(NativePtr, Component?.NativePtr ?? IntPtr.Zero, Direction, Mode, bHasOtherNode));
	}

	public void BindParentUIItem(UUISelectableComponent? Component)
	{
		__BindParentUIItem_Internal(NativePtr, Component?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnBindParentUIItem_Internal(nint @this, nint Component);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToTopLater_Internal(nint @this, nint UIItem, bool bTweenAnim);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToTop_Internal(nint @this, ref FVector2D NewPosition, nint UIItem, bool bTweenAnim);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToSelectableComponent_Internal(nint @this, nint Component);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToRightLater_Internal(nint @this, nint UIItem, bool bTweenAnim);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToRight_Internal(nint @this, ref FVector2D NewPosition, nint UIItem, bool bTweenAnim);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToLeftLater_Internal(nint @this, nint UIItem, bool bTweenAnim);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToLeft_Internal(nint @this, ref FVector2D NewPosition, nint UIItem, bool bTweenAnim);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToEnd_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToBottomLater_Internal(nint @this, nint UIItem, bool bTweenAnim);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToBottom_Internal(nint @this, ref FVector2D NewPosition, nint UIItem, bool bTweenAnim);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollTo_Internal(nint @this, nint UIItem, bool bTweenAnim);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetIsChangeNavigation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetViewport_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetVerticalScrollbar_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetOutOfBottomBoundsType_Internal(nint @this, nint UIItem, ref EOutOfBoundsType OutOfTopOrBottomType, ref EOutOfBoundsType OutOfLeftOrRightType, float ErrorTolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetHorizontalScrollbar_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FindNavigationComponent_Internal(nint @this, nint Component, FVector Direction, UINavigationWrapMode Mode, bool bHasOtherNode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BindParentUIItem_Internal(nint @this, nint Component);

	static UUIScrollViewWithScrollbarComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIScrollViewWithScrollbarComponent");
	}

	protected UUIScrollViewWithScrollbarComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
