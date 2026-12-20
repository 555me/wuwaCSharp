using System;
using System.Collections;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public class GenericScrollView<TItem> : GenericScrollViewBase where TItem : UiPanelBase
{
	private readonly GenericLayoutNew<TItem>? GenericLayout;

	public UUIItem? TempOriginalItem => GenericLayout?.TempOriginalItem;

	public GenericScrollView(UUIScrollViewWithScrollbarComponent scrollView, CSharpScript.Game.Module.Util.Layout.TLayoutRefresh<TItem> refreshFunction, UUIItem? originalItem = null)
		: base(scrollView)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)TargetScroll).GetContent()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILayoutBase.StaticClass()));
		GenericLayout = new GenericLayoutNew<TItem>((UUILayoutBase)(object)((componentByClass is UUILayoutBase) ? componentByClass : null), refreshFunction, originalItem);
		GenericLayout.SetScrollView(scrollView);
	}

	public void RefreshByData(IList? data, int? length = null)
	{
		GenericLayout.RebuildLayoutByDataNew(data, length);
	}

	public void ClearChildren()
	{
		GenericLayout.ClearChildren();
		((FScriptDelegate)((UUIScrollViewComponent)TargetScroll).OnScrollValueChange).Unbind();
	}

	public UUIItem? GetItemByIndex(int index)
	{
		return GenericLayout.GetItemByIndex(index);
	}

	public TItem? GetScrollItemByKey(object key)
	{
		return GenericLayout.GetLayoutItemByKey(key);
	}

	public Dictionary<object, TItem> GetScrollItemMap()
	{
		return GenericLayout.GetLayoutItemMap();
	}

	public List<TItem> GetScrollItemList()
	{
		return GenericLayout.GetLayoutItemList();
	}

	public void ScrollToLeft(object key)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		TItem layoutItemByKey = GenericLayout.GetLayoutItemByKey(key);
		FVector relativeLocation = ((USceneComponent)((UUIScrollViewComponent)TargetScroll).ContentUIItem.Get()).RelativeLocation;
		FVector2D val = new FVector2D(relativeLocation.X, relativeLocation.Y);
		TargetScroll.ScrollToLeft(ref val, layoutItemByKey.GetRootItem(), false);
	}

	public void ScrollToRight(object key)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		TItem layoutItemByKey = GenericLayout.GetLayoutItemByKey(key);
		FVector relativeLocation = ((USceneComponent)((UUIScrollViewComponent)TargetScroll).ContentUIItem.Get()).RelativeLocation;
		FVector2D val = new FVector2D(relativeLocation.X, relativeLocation.Y);
		TargetScroll.ScrollToRight(ref val, layoutItemByKey.GetRootItem(), false);
	}

	public void ScrollToTop(object key)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		TItem layoutItemByKey = GenericLayout.GetLayoutItemByKey(key);
		FVector relativeLocation = ((USceneComponent)((UUIScrollViewComponent)TargetScroll).ContentUIItem.Get()).RelativeLocation;
		FVector2D val = new FVector2D(relativeLocation.X, relativeLocation.Y);
		TargetScroll.ScrollToTop(ref val, layoutItemByKey.GetRootItem(), false);
	}

	public void ScrollToBottom(object key)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		TItem layoutItemByKey = GenericLayout.GetLayoutItemByKey(key);
		FVector relativeLocation = ((USceneComponent)((UUIScrollViewComponent)TargetScroll).ContentUIItem.Get()).RelativeLocation;
		FVector2D val = new FVector2D(relativeLocation.X, relativeLocation.Y);
		TargetScroll.ScrollToBottom(ref val, layoutItemByKey.GetRootItem(), false);
	}

	public void BindLateUpdate(Action<float> callBack)
	{
		GenericLayout.BindLateUpdate(callBack);
	}

	public void UnBindLateUpdate()
	{
		GenericLayout.UnBindLateUpdate();
	}

	public GenericLayoutNew<TItem>? GetGenericLayout()
	{
		return GenericLayout;
	}
}
