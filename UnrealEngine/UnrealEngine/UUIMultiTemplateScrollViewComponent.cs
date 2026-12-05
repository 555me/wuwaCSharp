#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIMultiTemplateScrollViewComponent")]
[UnrealStructLayout(1200, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1200)]
public class UUIMultiTemplateScrollViewComponent : UUIScrollViewWithScrollbarComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIMultiTemplateScrollViewComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ViewportSizeTolerance;

	internal static int __PropertyOffset_AreaSpacing;

	internal static int __PropertyOffset_ContentPadding;

	internal static int __PropertyOffset_OnItemCreate;

	private FLGUIMultiTemplateScrollViewItemCreateDelegate? _OnItemCreate;

	internal static int __PropertyOffset_OnItemRefresh;

	private FLGUIMultiTemplateScrollViewItemRefreshDelegate? _OnItemRefresh;

	internal static int __PropertyOffset_OnItemClear;

	private FLGUIMultiTemplateScrollViewItemClearDelegate? _OnItemClear;

	internal static int __PropertyOffset_OnCheckItemNavigable;

	private FLGUIMultiTemplateScrollViewItemNavigableDelegate? _OnCheckItemNavigable;

	public unsafe float ViewportSizeTolerance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ViewportSizeTolerance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ViewportSizeTolerance) = value;
		}
	}

	public unsafe float AreaSpacing
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AreaSpacing);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AreaSpacing) = value;
		}
	}

	public unsafe FMargin ContentPadding
	{
		get
		{
			return *(FMargin*)(NativePtr + __PropertyOffset_ContentPadding);
		}
		set
		{
			*(FMargin*)(NativePtr + __PropertyOffset_ContentPadding) = value;
		}
	}

	public FLGUIMultiTemplateScrollViewItemCreateDelegate OnItemCreate
	{
		get
		{
			FastCheckIsValid();
			return _OnItemCreate ?? (_OnItemCreate = new FLGUIMultiTemplateScrollViewItemCreateDelegate(NativePtr + __PropertyOffset_OnItemCreate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnItemCreate, value?.NativePtr ?? 0);
		}
	}

	public FLGUIMultiTemplateScrollViewItemRefreshDelegate OnItemRefresh
	{
		get
		{
			FastCheckIsValid();
			return _OnItemRefresh ?? (_OnItemRefresh = new FLGUIMultiTemplateScrollViewItemRefreshDelegate(NativePtr + __PropertyOffset_OnItemRefresh, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnItemRefresh, value?.NativePtr ?? 0);
		}
	}

	public FLGUIMultiTemplateScrollViewItemClearDelegate OnItemClear
	{
		get
		{
			FastCheckIsValid();
			return _OnItemClear ?? (_OnItemClear = new FLGUIMultiTemplateScrollViewItemClearDelegate(NativePtr + __PropertyOffset_OnItemClear, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnItemClear, value?.NativePtr ?? 0);
		}
	}

	public FLGUIMultiTemplateScrollViewItemNavigableDelegate OnCheckItemNavigable
	{
		get
		{
			FastCheckIsValid();
			return _OnCheckItemNavigable ?? (_OnCheckItemNavigable = new FLGUIMultiTemplateScrollViewItemNavigableDelegate(NativePtr + __PropertyOffset_OnCheckItemNavigable, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnCheckItemNavigable, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIMultiTemplateScrollViewComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIMultiTemplateScrollViewComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void TryScrollToGridIndex(int GridIndex, bool bScrollToTop)
	{
		__TryScrollToGridIndex_Internal(NativePtr, GridIndex, bScrollToTop);
	}

	public void SetContentPadding(FMargin InContentPadding)
	{
		__SetContentPadding_Internal(NativePtr, InContentPadding);
	}

	public void SetContentOffsetYWhenVertical(float NewOffset, bool bClamp = true)
	{
		__SetContentOffsetYWhenVertical_Internal(NativePtr, NewOffset, bClamp);
	}

	public void SetContentOffsetXWhenHorizontal(float NewOffset, bool bClamp = true)
	{
		__SetContentOffsetXWhenHorizontal_Internal(NativePtr, NewOffset, bClamp);
	}

	public void SetContentOffsetAlignGrid(int GridIndex, bool bClamp = true, bool bScrollToTop = true)
	{
		__SetContentOffsetAlignGrid_Internal(NativePtr, GridIndex, bClamp, bScrollToTop);
	}

	public void ScrollToGridIndexLater(int GridIndex, bool bScrollToTop = true)
	{
		__ScrollToGridIndexLater_Internal(NativePtr, GridIndex, bScrollToTop);
	}

	public void ScrollToGridIndex(int GridIndex, bool bScrollToTop = true)
	{
		__ScrollToGridIndex_Internal(NativePtr, GridIndex, bScrollToTop);
	}

	public void RefreshByData(TArray<int>? InTemplateIndexArray, bool KeepContentPosition, int ScrollToItemIndex)
	{
		__RefreshByData_Internal(NativePtr, (InTemplateIndexArray ?? new TArray<int>()).NativePtr, KeepContentPosition, ScrollToItemIndex);
	}

	public void Refresh()
	{
		__Refresh_Internal(NativePtr);
	}

	public bool IsInDisplayRange(int GridIndex, bool OnlyCheckData = true)
	{
		return __IsInDisplayRange_Internal(NativePtr, GridIndex, OnlyCheckData);
	}

	public bool IsAllItemDisplayed()
	{
		return __IsAllItemDisplayed_Internal(NativePtr);
	}

	public int GetStartDisplayGridIndex()
	{
		return __GetStartDisplayGridIndex_Internal(NativePtr);
	}

	public UUISelectableComponent? GetNavigationComponentByGridIndex(int GridIndex)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUISelectableComponent>(__GetNavigationComponentByGridIndex_Internal(NativePtr, GridIndex));
	}

	public float GetLineWidthWhenHorizontal(int InLineIndex)
	{
		return __GetLineWidthWhenHorizontal_Internal(NativePtr, InLineIndex);
	}

	public float GetLineHeightWhenVertical(int InLineIndex)
	{
		return __GetLineHeightWhenVertical_Internal(NativePtr, InLineIndex);
	}

	public int GetGridTemplateIndexInArea(int InAreaIndex)
	{
		return __GetGridTemplateIndexInArea_Internal(NativePtr, InAreaIndex);
	}

	public FVector2D GetGridSpacingInArea(int InAreaIndex)
	{
		return __GetGridSpacingInArea_Internal(NativePtr, InAreaIndex);
	}

	public UUIItem? GetGridItemByChildComponent(UUISelectableComponent? Component)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUIItem>(__GetGridItemByChildComponent_Internal(NativePtr, Component?.NativePtr ?? IntPtr.Zero));
	}

	public UUIItem? GetGridItem(int GridIndex)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUIItem>(__GetGridItem_Internal(NativePtr, GridIndex));
	}

	public int GetGridIndexByChildComponent(UUISelectableComponent? Component)
	{
		return __GetGridIndexByChildComponent_Internal(NativePtr, Component?.NativePtr ?? IntPtr.Zero);
	}

	public int GetEndDisplayGridIndex()
	{
		return __GetEndDisplayGridIndex_Internal(NativePtr);
	}

	public FMargin GetContentPadding()
	{
		return __GetContentPadding_Internal(NativePtr);
	}

	public unsafe void GetAreaSize(int InAreaIndex, ref float OutWidth, ref float OutHeight)
	{
		fixed (float* ptr = &OutWidth)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &OutHeight)
			{
				void* ptr4 = ptr3;
				__GetAreaSize_Internal(NativePtr, InAreaIndex, ref OutWidth, ref OutHeight);
			}
		}
	}

	public FMargin GetAreaPadding(int InAreaIndex)
	{
		return __GetAreaPadding_Internal(NativePtr, InAreaIndex);
	}

	public unsafe void GetAreaGridIndexRange(int InAreaIndex, ref int OutStartGridIndex, ref int OutEndGridIndex)
	{
		fixed (int* ptr = &OutStartGridIndex)
		{
			void* ptr2 = ptr;
			fixed (int* ptr3 = &OutEndGridIndex)
			{
				void* ptr4 = ptr3;
				__GetAreaGridIndexRange_Internal(NativePtr, InAreaIndex, ref OutStartGridIndex, ref OutEndGridIndex);
			}
		}
	}

	public int FindNavigationIndex(UUISelectableComponent? Component, FVector Direction, UINavigationWrapMode WrapMode, UINavigationPriorityMode PriorityMode, float NavigateTolerance, float NavigateToleranceReverse)
	{
		return __FindNavigationIndex_Internal(NativePtr, Component?.NativePtr ?? IntPtr.Zero, Direction, WrapMode, PriorityMode, NavigateTolerance, NavigateToleranceReverse);
	}

	public bool CheckScrollViewValid()
	{
		return __CheckScrollViewValid_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TryScrollToGridIndex_Internal(nint @this, int GridIndex, bool bScrollToTop);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetContentPadding_Internal(nint @this, FMargin InContentPadding);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetContentOffsetYWhenVertical_Internal(nint @this, float NewOffset, bool bClamp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetContentOffsetXWhenHorizontal_Internal(nint @this, float NewOffset, bool bClamp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetContentOffsetAlignGrid_Internal(nint @this, int GridIndex, bool bClamp, bool bScrollToTop);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToGridIndexLater_Internal(nint @this, int GridIndex, bool bScrollToTop);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToGridIndex_Internal(nint @this, int GridIndex, bool bScrollToTop);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RefreshByData_Internal(nint @this, nint InTemplateIndexArray, bool KeepContentPosition, int ScrollToItemIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Refresh_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsInDisplayRange_Internal(nint @this, int GridIndex, bool OnlyCheckData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsAllItemDisplayed_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetStartDisplayGridIndex_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNavigationComponentByGridIndex_Internal(nint @this, int GridIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetLineWidthWhenHorizontal_Internal(nint @this, int InLineIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetLineHeightWhenVertical_Internal(nint @this, int InLineIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetGridTemplateIndexInArea_Internal(nint @this, int InAreaIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetGridSpacingInArea_Internal(nint @this, int InAreaIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetGridItemByChildComponent_Internal(nint @this, nint Component);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetGridItem_Internal(nint @this, int GridIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetGridIndexByChildComponent_Internal(nint @this, nint Component);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetEndDisplayGridIndex_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMargin __GetContentPadding_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAreaSize_Internal(nint @this, int InAreaIndex, ref float OutWidth, ref float OutHeight);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMargin __GetAreaPadding_Internal(nint @this, int InAreaIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAreaGridIndexRange_Internal(nint @this, int InAreaIndex, ref int OutStartGridIndex, ref int OutEndGridIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __FindNavigationIndex_Internal(nint @this, nint Component, FVector Direction, UINavigationWrapMode WrapMode, UINavigationPriorityMode PriorityMode, float NavigateTolerance, float NavigateToleranceReverse);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CheckScrollViewValid_Internal(nint @this);

	static UUIMultiTemplateScrollViewComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIMultiTemplateScrollViewComponent");
	}

	protected UUIMultiTemplateScrollViewComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
