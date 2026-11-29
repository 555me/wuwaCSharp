#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/UMG.ListView")]
[UnrealStructLayout(1272, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1272)]
public class UListView : UListViewBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/UMG.ListView";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bClearSelectionOnClick;

	internal static int __PropertyOffset_bIsFocusable;

	internal static int __PropertyOffset_EntrySpacing;

	internal static int __PropertyOffset_bReturnFocusToSelection;

	internal static int __PropertyOffset_ListItems;

	private TArray<UObject>? _ListItems;

	internal static int __PropertyOffset_BP_OnEntryInitialized;

	private FOnListEntryInitializedDynamic? _BP_OnEntryInitialized;

	internal static int __PropertyOffset_BP_OnItemClicked;

	private FSimpleListItemEventDynamic? _BP_OnItemClicked;

	internal static int __PropertyOffset_BP_OnItemDoubleClicked;

	private FSimpleListItemEventDynamic? _BP_OnItemDoubleClicked;

	internal static int __PropertyOffset_BP_OnItemIsHoveredChanged;

	private FOnItemIsHoveredChangedDynamic? _BP_OnItemIsHoveredChanged;

	internal static int __PropertyOffset_BP_OnItemSelectionChanged;

	private FOnListItemSelectionChangedDynamic? _BP_OnItemSelectionChanged;

	internal static int __PropertyOffset_BP_OnItemScrolledIntoView;

	private FOnListItemScrolledIntoViewDynamic? _BP_OnItemScrolledIntoView;

	public unsafe bool bClearSelectionOnClick
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bClearSelectionOnClick);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bClearSelectionOnClick) = value;
		}
	}

	public unsafe bool bIsFocusable
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsFocusable);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsFocusable) = value;
		}
	}

	public unsafe float EntrySpacing
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_EntrySpacing);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_EntrySpacing) = value;
		}
	}

	public unsafe bool bReturnFocusToSelection
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bReturnFocusToSelection);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bReturnFocusToSelection) = value;
		}
	}

	public TArray<UObject> ListItems
	{
		get
		{
			FastCheckIsValid();
			return _ListItems ?? (_ListItems = new TArray<UObject>(NativePtr + __PropertyOffset_ListItems, this));
		}
		set
		{
			ListItems.CopyAssign(value);
		}
	}

	public FOnListEntryInitializedDynamic BP_OnEntryInitialized
	{
		get
		{
			FastCheckIsValid();
			return _BP_OnEntryInitialized ?? (_BP_OnEntryInitialized = new FOnListEntryInitializedDynamic(NativePtr + __PropertyOffset_BP_OnEntryInitialized, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_BP_OnEntryInitialized, value?.NativePtr ?? 0);
		}
	}

	public FSimpleListItemEventDynamic BP_OnItemClicked
	{
		get
		{
			FastCheckIsValid();
			return _BP_OnItemClicked ?? (_BP_OnItemClicked = new FSimpleListItemEventDynamic(NativePtr + __PropertyOffset_BP_OnItemClicked, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_BP_OnItemClicked, value?.NativePtr ?? 0);
		}
	}

	public FSimpleListItemEventDynamic BP_OnItemDoubleClicked
	{
		get
		{
			FastCheckIsValid();
			return _BP_OnItemDoubleClicked ?? (_BP_OnItemDoubleClicked = new FSimpleListItemEventDynamic(NativePtr + __PropertyOffset_BP_OnItemDoubleClicked, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_BP_OnItemDoubleClicked, value?.NativePtr ?? 0);
		}
	}

	public FOnItemIsHoveredChangedDynamic BP_OnItemIsHoveredChanged
	{
		get
		{
			FastCheckIsValid();
			return _BP_OnItemIsHoveredChanged ?? (_BP_OnItemIsHoveredChanged = new FOnItemIsHoveredChangedDynamic(NativePtr + __PropertyOffset_BP_OnItemIsHoveredChanged, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_BP_OnItemIsHoveredChanged, value?.NativePtr ?? 0);
		}
	}

	public FOnListItemSelectionChangedDynamic BP_OnItemSelectionChanged
	{
		get
		{
			FastCheckIsValid();
			return _BP_OnItemSelectionChanged ?? (_BP_OnItemSelectionChanged = new FOnListItemSelectionChangedDynamic(NativePtr + __PropertyOffset_BP_OnItemSelectionChanged, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_BP_OnItemSelectionChanged, value?.NativePtr ?? 0);
		}
	}

	public FOnListItemScrolledIntoViewDynamic BP_OnItemScrolledIntoView
	{
		get
		{
			FastCheckIsValid();
			return _BP_OnItemScrolledIntoView ?? (_BP_OnItemScrolledIntoView = new FOnListItemScrolledIntoViewDynamic(NativePtr + __PropertyOffset_BP_OnItemScrolledIntoView, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_BP_OnItemScrolledIntoView, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UListView()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UListView(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetSelectedIndex(int Index)
	{
		__SetSelectedIndex_Internal(NativePtr, Index);
	}

	public void ScrollIndexIntoView(int Index)
	{
		__ScrollIndexIntoView_Internal(NativePtr, Index);
	}

	public void RemoveItem(UObject? Item)
	{
		__RemoveItem_Internal(NativePtr, Item?.NativePtr ?? IntPtr.Zero);
	}

	public void NavigateToIndex(int Index)
	{
		__NavigateToIndex_Internal(NativePtr, Index);
	}

	public bool IsRefreshPending()
	{
		return __IsRefreshPending_Internal(NativePtr);
	}

	public int GetNumItems()
	{
		return __GetNumItems_Internal(NativePtr);
	}

	public TArray<UObject> GetListItems()
	{
		return new TArray<UObject>(__GetListItems_Internal(NativePtr), null);
	}

	public UObject? GetItemAt(int Index)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__GetItemAt_Internal(NativePtr, Index));
	}

	public int GetIndexForItem(UObject? Item)
	{
		return __GetIndexForItem_Internal(NativePtr, Item?.NativePtr ?? IntPtr.Zero);
	}

	public void ClearListItems()
	{
		__ClearListItems_Internal(NativePtr);
	}

	public void BP_SetSelectedItem(UObject? Item)
	{
		__BP_SetSelectedItem_Internal(NativePtr, Item?.NativePtr ?? IntPtr.Zero);
	}

	public void BP_SetListItems(in TArray<UObject>? InListItems)
	{
		__BP_SetListItems_Internal(NativePtr, (InListItems ?? new TArray<UObject>()).NativePtr);
	}

	public void BP_SetItemSelection(UObject? Item, bool bSelected)
	{
		__BP_SetItemSelection_Internal(NativePtr, Item?.NativePtr ?? IntPtr.Zero, bSelected);
	}

	public void BP_ScrollItemIntoView(UObject? Item)
	{
		__BP_ScrollItemIntoView_Internal(NativePtr, Item?.NativePtr ?? IntPtr.Zero);
	}

	public void BP_NavigateToItem(UObject? Item)
	{
		__BP_NavigateToItem_Internal(NativePtr, Item?.NativePtr ?? IntPtr.Zero);
	}

	public bool BP_IsItemVisible(UObject? Item)
	{
		return __BP_IsItemVisible_Internal(NativePtr, Item?.NativePtr ?? IntPtr.Zero);
	}

	public bool BP_GetSelectedItems(ref TArray<UObject>? Items)
	{
		return __BP_GetSelectedItems_Internal(NativePtr, (Items ?? new TArray<UObject>()).NativePtr);
	}

	public UObject? BP_GetSelectedItem()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__BP_GetSelectedItem_Internal(NativePtr));
	}

	public int BP_GetNumItemsSelected()
	{
		return __BP_GetNumItemsSelected_Internal(NativePtr);
	}

	public void BP_ClearSelection()
	{
		__BP_ClearSelection_Internal(NativePtr);
	}

	public void BP_CancelScrollIntoView()
	{
		__BP_CancelScrollIntoView_Internal(NativePtr);
	}

	public void AddItem(UObject? Item)
	{
		__AddItem_Internal(NativePtr, Item?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSelectedIndex_Internal(nint @this, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollIndexIntoView_Internal(nint @this, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveItem_Internal(nint @this, nint Item);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __NavigateToIndex_Internal(nint @this, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsRefreshPending_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetNumItems_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetListItems_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetItemAt_Internal(nint @this, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetIndexForItem_Internal(nint @this, nint Item);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearListItems_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BP_SetSelectedItem_Internal(nint @this, nint Item);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BP_SetListItems_Internal(nint @this, nint InListItems);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BP_SetItemSelection_Internal(nint @this, nint Item, bool bSelected);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BP_ScrollItemIntoView_Internal(nint @this, nint Item);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BP_NavigateToItem_Internal(nint @this, nint Item);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BP_IsItemVisible_Internal(nint @this, nint Item);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BP_GetSelectedItems_Internal(nint @this, nint Items);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __BP_GetSelectedItem_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __BP_GetNumItemsSelected_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BP_ClearSelection_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BP_CancelScrollIntoView_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddItem_Internal(nint @this, nint Item);

	static UListView()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/UMG.ListView");
	}

	protected UListView(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
