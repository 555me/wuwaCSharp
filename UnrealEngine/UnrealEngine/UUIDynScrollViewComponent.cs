#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIDynScrollViewComponent")]
[UnrealStructLayout(1384, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1384)]
public class UUIDynScrollViewComponent : UUIScrollViewWithScrollbarComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIDynScrollViewComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TemplateItem;

	internal static int __PropertyOffset_TotalItemNum;

	internal static int __PropertyOffset_ItemDefaultUIActive;

	internal static int __PropertyOffset_SpacingHorizontal;

	internal static int __PropertyOffset_SpacingVertical;

	internal static int __PropertyOffset_PaddingHorizontal;

	internal static int __PropertyOffset_PaddingVertical;

	internal static int __PropertyOffset_GridAnimationStartTime;

	internal static int __PropertyOffset_GridAnimationInterval;

	internal static int __PropertyOffset_IsInAnimation;

	internal static int __PropertyOffset_SizeMatchContent;

	internal static int __PropertyOffset_OnItemCreate;

	private FLGUIDynScrollViewItemCreateDelegate? _OnItemCreate;

	internal static int __PropertyOffset_OnItemUpdate;

	private FLGUIDynScrollViewItemUpdateDelegate? _OnItemUpdate;

	internal static int __PropertyOffset_ItemSizeDelegate;

	private FLGUIDynScrollViewItemSizeDelegate? _ItemSizeDelegate;

	internal static int __PropertyOffset_OnItemClear;

	private FLGUIDynScrollViewItemClearDelegate? _OnItemClear;

	internal static int __PropertyOffset_OnDestroyCallBack;

	private FLGUILoopScrollViewDelegate? _OnDestroyCallBack;

	internal static int __PropertyOffset_StartItemIndex;

	internal static int __PropertyOffset_EndItemIndex;

	internal static int __PropertyOffset_DisplayItemArray;

	private TArray<TWeakObjectPtr<AUIBaseActor>>? _DisplayItemArray;

	internal static int __PropertyOffset_IdleItemArray;

	private TArray<TWeakObjectPtr<AUIBaseActor>>? _IdleItemArray;

	internal static int __PropertyOffset_ToUsingItemMap;

	private TMap<AUIBaseActor, AUIBaseActor>? _ToUsingItemMap;

	internal static int __PropertyOffset_ItemStateMap;

	private TMap<int, EScrollItemState>? _ItemStateMap;

	internal static int __PropertyOffset_IsNavigateScrollFixedValue;

	internal static int __PropertyOffset_IsNavigateByHierarchyOrder;

	public unsafe TWeakObjectPtr<AUIBaseActor> TemplateItem
	{
		get
		{
			return *(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_TemplateItem);
		}
		set
		{
			*(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_TemplateItem) = value;
		}
	}

	public unsafe int TotalItemNum
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_TotalItemNum);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_TotalItemNum) = value;
		}
	}

	public unsafe bool ItemDefaultUIActive
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ItemDefaultUIActive);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ItemDefaultUIActive) = value;
		}
	}

	public unsafe float SpacingHorizontal
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpacingHorizontal);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpacingHorizontal) = value;
		}
	}

	public unsafe float SpacingVertical
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpacingVertical);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpacingVertical) = value;
		}
	}

	public unsafe float PaddingHorizontal
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PaddingHorizontal);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PaddingHorizontal) = value;
		}
	}

	public unsafe float PaddingVertical
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PaddingVertical);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PaddingVertical) = value;
		}
	}

	public unsafe float GridAnimationStartTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GridAnimationStartTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GridAnimationStartTime) = value;
		}
	}

	public unsafe float GridAnimationInterval
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GridAnimationInterval);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GridAnimationInterval) = value;
		}
	}

	public unsafe bool IsInAnimation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsInAnimation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsInAnimation) = value;
		}
	}

	public unsafe bool SizeMatchContent
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_SizeMatchContent);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_SizeMatchContent) = value;
		}
	}

	public FLGUIDynScrollViewItemCreateDelegate OnItemCreate
	{
		get
		{
			FastCheckIsValid();
			return _OnItemCreate ?? (_OnItemCreate = new FLGUIDynScrollViewItemCreateDelegate(NativePtr + __PropertyOffset_OnItemCreate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnItemCreate, value?.NativePtr ?? 0);
		}
	}

	public FLGUIDynScrollViewItemUpdateDelegate OnItemUpdate
	{
		get
		{
			FastCheckIsValid();
			return _OnItemUpdate ?? (_OnItemUpdate = new FLGUIDynScrollViewItemUpdateDelegate(NativePtr + __PropertyOffset_OnItemUpdate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnItemUpdate, value?.NativePtr ?? 0);
		}
	}

	public FLGUIDynScrollViewItemSizeDelegate ItemSizeDelegate
	{
		get
		{
			FastCheckIsValid();
			return _ItemSizeDelegate ?? (_ItemSizeDelegate = new FLGUIDynScrollViewItemSizeDelegate(NativePtr + __PropertyOffset_ItemSizeDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_ItemSizeDelegate, value?.NativePtr ?? 0);
		}
	}

	public FLGUIDynScrollViewItemClearDelegate OnItemClear
	{
		get
		{
			FastCheckIsValid();
			return _OnItemClear ?? (_OnItemClear = new FLGUIDynScrollViewItemClearDelegate(NativePtr + __PropertyOffset_OnItemClear, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnItemClear, value?.NativePtr ?? 0);
		}
	}

	public FLGUILoopScrollViewDelegate OnDestroyCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnDestroyCallBack ?? (_OnDestroyCallBack = new FLGUILoopScrollViewDelegate(NativePtr + __PropertyOffset_OnDestroyCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnDestroyCallBack, value?.NativePtr ?? 0);
		}
	}

	public unsafe int StartItemIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StartItemIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StartItemIndex) = value;
		}
	}

	public unsafe int EndItemIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_EndItemIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_EndItemIndex) = value;
		}
	}

	public TArray<TWeakObjectPtr<AUIBaseActor>> DisplayItemArray
	{
		get
		{
			FastCheckIsValid();
			return _DisplayItemArray ?? (_DisplayItemArray = new TArray<TWeakObjectPtr<AUIBaseActor>>(NativePtr + __PropertyOffset_DisplayItemArray, this));
		}
		set
		{
			DisplayItemArray.CopyAssign(value);
		}
	}

	public TArray<TWeakObjectPtr<AUIBaseActor>> IdleItemArray
	{
		get
		{
			FastCheckIsValid();
			return _IdleItemArray ?? (_IdleItemArray = new TArray<TWeakObjectPtr<AUIBaseActor>>(NativePtr + __PropertyOffset_IdleItemArray, this));
		}
		set
		{
			IdleItemArray.CopyAssign(value);
		}
	}

	public TMap<AUIBaseActor, AUIBaseActor> ToUsingItemMap
	{
		get
		{
			FastCheckIsValid();
			return _ToUsingItemMap ?? (_ToUsingItemMap = new TMap<AUIBaseActor, AUIBaseActor>(NativePtr + __PropertyOffset_ToUsingItemMap, this));
		}
		set
		{
			ToUsingItemMap.CopyAssign(value);
		}
	}

	public TMap<int, EScrollItemState> ItemStateMap
	{
		get
		{
			FastCheckIsValid();
			return _ItemStateMap ?? (_ItemStateMap = new TMap<int, EScrollItemState>(NativePtr + __PropertyOffset_ItemStateMap, this));
		}
		set
		{
			ItemStateMap.CopyAssign(value);
		}
	}

	public unsafe bool IsNavigateScrollFixedValue
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsNavigateScrollFixedValue);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsNavigateScrollFixedValue) = value;
		}
	}

	public unsafe bool IsNavigateByHierarchyOrder
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsNavigateByHierarchyOrder);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsNavigateByHierarchyOrder) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIDynScrollViewComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIDynScrollViewComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetScrollItemState(int ItemIndex, EScrollItemState State)
	{
		__SetScrollItemState_Internal(NativePtr, ItemIndex, State);
	}

	public void SetInAnimation(bool state)
	{
		__SetInAnimation_Internal(NativePtr, state);
	}

	public void SetGridAnimationStartTime(float value)
	{
		__SetGridAnimationStartTime_Internal(NativePtr, value);
	}

	public void SetGridAnimationInterval(float value)
	{
		__SetGridAnimationInterval_Internal(NativePtr, value);
	}

	public void ScrollToUIItemLater(UUIItem? UIItem, bool bScrollToTop = true)
	{
		__ScrollToUIItemLater_Internal(NativePtr, UIItem?.NativePtr ?? IntPtr.Zero, bScrollToTop);
	}

	public void ScrollToUIItem(UUIItem? UIItem, bool bScrollToTop = true)
	{
		__ScrollToUIItem_Internal(NativePtr, UIItem?.NativePtr ?? IntPtr.Zero, bScrollToTop);
	}

	public void ScrollToStartItemIndexLater(bool bScrollToTop = true, float Offset = 0f)
	{
		__ScrollToStartItemIndexLater_Internal(NativePtr, bScrollToTop, Offset);
	}

	public void ScrollToStartItemIndex(bool bScrollToTop = true, float Offset = 0f)
	{
		__ScrollToStartItemIndex_Internal(NativePtr, bScrollToTop, Offset);
	}

	public void ScrollToOffsetLater(float Offset)
	{
		__ScrollToOffsetLater_Internal(NativePtr, Offset);
	}

	public void ScrollToOffset(float Offset)
	{
		__ScrollToOffset_Internal(NativePtr, Offset);
	}

	public void ScrollToNextLineLater(bool bReversed = false)
	{
		__ScrollToNextLineLater_Internal(NativePtr, bReversed);
	}

	public void ScrollToNextLine(bool bReversed = false)
	{
		__ScrollToNextLine_Internal(NativePtr, bReversed);
	}

	public void ScrollToLastItemLater()
	{
		__ScrollToLastItemLater_Internal(NativePtr);
	}

	public void ScrollToLastItem()
	{
		__ScrollToLastItem_Internal(NativePtr);
	}

	public void ScrollToItemIndexLater(int ItemIndex, bool bScrollToTop = true, float Offset = 0f, bool bTweenAnim = false)
	{
		__ScrollToItemIndexLater_Internal(NativePtr, ItemIndex, bScrollToTop, Offset, bTweenAnim);
	}

	public void ScrollToItemIndexForNavigation(int ItemIndex, bool bScrollToTop = true, float Offset = 0f)
	{
		__ScrollToItemIndexForNavigation_Internal(NativePtr, ItemIndex, bScrollToTop, Offset);
	}

	public void ScrollToItemIndex(int ItemIndex, bool bScrollToTop = true, float Offset = 0f, bool bTweenAnim = false)
	{
		__ScrollToItemIndex_Internal(NativePtr, ItemIndex, bScrollToTop, Offset, bTweenAnim);
	}

	public void ScrollToEndItemIndexLater(bool bScrollToTop = false, float Offset = 0f)
	{
		__ScrollToEndItemIndexLater_Internal(NativePtr, bScrollToTop, Offset);
	}

	public void ScrollToEndItemIndex(bool bScrollToTop = false, float Offset = 0f)
	{
		__ScrollToEndItemIndex_Internal(NativePtr, bScrollToTop, Offset);
	}

	public void ScrollItemIndexLater(bool bReversed)
	{
		__ScrollItemIndexLater_Internal(NativePtr, bReversed);
	}

	public void ScrollItemIndex(bool bReversed)
	{
		__ScrollItemIndex_Internal(NativePtr, bReversed);
	}

	public void RefreshByData(AUIBaseActor? Item, int ItemNum, bool KeepContentPosition = false)
	{
		__RefreshByData_Internal(NativePtr, Item?.NativePtr ?? IntPtr.Zero, ItemNum, KeepContentPosition);
	}

	public void Refresh()
	{
		__Refresh_Internal(NativePtr);
	}

	public void NavigateScrollToUIItem(UUIItem? UIItem, bool bReversed, UINavigationWrapMode Mode)
	{
		__NavigateScrollToUIItem_Internal(NativePtr, UIItem?.NativePtr ?? IntPtr.Zero, bReversed, Mode);
	}

	public bool IsItemInViewportEdgeByIndex(int ItemIndex)
	{
		return __IsItemInViewportEdgeByIndex_Internal(NativePtr, ItemIndex);
	}

	public bool IsItemInViewportByIndex(int ItemIndex)
	{
		return __IsItemInViewportByIndex_Internal(NativePtr, ItemIndex);
	}

	public bool IsAllItemDisplayed()
	{
		return __IsAllItemDisplayed_Internal(NativePtr);
	}

	public bool IsAllDisplayItemUpdateCompleted()
	{
		return __IsAllDisplayItemUpdateCompleted_Internal(NativePtr);
	}

	public int GetStartItemIndex()
	{
		return __GetStartItemIndex_Internal(NativePtr);
	}

	public EScrollItemState GetScrollItemState(int ItemIndex)
	{
		return __GetScrollItemState_Internal(NativePtr, ItemIndex);
	}

	public AUIBaseActor? GetRealUsingItem(int ItemIndex)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AUIBaseActor>(__GetRealUsingItem_Internal(NativePtr, ItemIndex));
	}

	public FVector GetItemPositionToViewport(UUIItem? TargetItem)
	{
		return __GetItemPositionToViewport_Internal(NativePtr, TargetItem?.NativePtr ?? IntPtr.Zero);
	}

	public FVector GetItemPositionToContent(UUIItem? TargetItem)
	{
		return __GetItemPositionToContent_Internal(NativePtr, TargetItem?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe bool GetItemIndex(int DisplayIndex, ref int ItemIndex)
	{
		fixed (int* ptr = &ItemIndex)
		{
			void* ptr2 = ptr;
			return __GetItemIndex_Internal(NativePtr, DisplayIndex, ref ItemIndex);
		}
	}

	public unsafe bool GetItemDisplayIndex(int ItemIndex, ref int DisplayIndex)
	{
		fixed (int* ptr = &DisplayIndex)
		{
			void* ptr2 = ptr;
			return __GetItemDisplayIndex_Internal(NativePtr, ItemIndex, ref DisplayIndex);
		}
	}

	public AUIBaseActor? GetItem(int ItemIndex)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AUIBaseActor>(__GetItem_Internal(NativePtr, ItemIndex));
	}

	public bool GetInAnimation()
	{
		return __GetInAnimation_Internal(NativePtr);
	}

	public float GetGridAnimationStartTime()
	{
		return __GetGridAnimationStartTime_Internal(NativePtr);
	}

	public float GetGridAnimationInterval()
	{
		return __GetGridAnimationInterval_Internal(NativePtr);
	}

	public int GetGridActorIndex(AUIBaseActor? InActor)
	{
		return __GetGridActorIndex_Internal(NativePtr, InActor?.NativePtr ?? IntPtr.Zero);
	}

	public int GetEndItemIndex()
	{
		return __GetEndItemIndex_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetScrollItemState_Internal(nint @this, int ItemIndex, EScrollItemState State);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetInAnimation_Internal(nint @this, bool state);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGridAnimationStartTime_Internal(nint @this, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGridAnimationInterval_Internal(nint @this, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToUIItemLater_Internal(nint @this, nint UIItem, bool bScrollToTop);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToUIItem_Internal(nint @this, nint UIItem, bool bScrollToTop);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToStartItemIndexLater_Internal(nint @this, bool bScrollToTop, float Offset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToStartItemIndex_Internal(nint @this, bool bScrollToTop, float Offset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToOffsetLater_Internal(nint @this, float Offset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToOffset_Internal(nint @this, float Offset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToNextLineLater_Internal(nint @this, bool bReversed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToNextLine_Internal(nint @this, bool bReversed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToLastItemLater_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToLastItem_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToItemIndexLater_Internal(nint @this, int ItemIndex, bool bScrollToTop, float Offset, bool bTweenAnim);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToItemIndexForNavigation_Internal(nint @this, int ItemIndex, bool bScrollToTop, float Offset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToItemIndex_Internal(nint @this, int ItemIndex, bool bScrollToTop, float Offset, bool bTweenAnim);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToEndItemIndexLater_Internal(nint @this, bool bScrollToTop, float Offset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToEndItemIndex_Internal(nint @this, bool bScrollToTop, float Offset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollItemIndexLater_Internal(nint @this, bool bReversed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollItemIndex_Internal(nint @this, bool bReversed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RefreshByData_Internal(nint @this, nint Item, int ItemNum, bool KeepContentPosition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Refresh_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __NavigateScrollToUIItem_Internal(nint @this, nint UIItem, bool bReversed, UINavigationWrapMode Mode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsItemInViewportEdgeByIndex_Internal(nint @this, int ItemIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsItemInViewportByIndex_Internal(nint @this, int ItemIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsAllItemDisplayed_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsAllDisplayItemUpdateCompleted_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetStartItemIndex_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EScrollItemState __GetScrollItemState_Internal(nint @this, int ItemIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetRealUsingItem_Internal(nint @this, int ItemIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetItemPositionToViewport_Internal(nint @this, nint TargetItem);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetItemPositionToContent_Internal(nint @this, nint TargetItem);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetItemIndex_Internal(nint @this, int DisplayIndex, ref int ItemIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetItemDisplayIndex_Internal(nint @this, int ItemIndex, ref int DisplayIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetItem_Internal(nint @this, int ItemIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetInAnimation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetGridAnimationStartTime_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetGridAnimationInterval_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetGridActorIndex_Internal(nint @this, nint InActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetEndItemIndex_Internal(nint @this);

	static UUIDynScrollViewComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIDynScrollViewComponent");
	}

	protected UUIDynScrollViewComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
