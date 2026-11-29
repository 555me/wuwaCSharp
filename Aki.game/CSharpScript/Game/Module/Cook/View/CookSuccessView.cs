using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.ItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Cook.View;

public class CookSuccessView : UiViewBase
{
	public enum ECookPopDefine
	{
		Title,
		Desc,
		BtnItem,
		ItemScroller,
		ExpItem,
		CancelBtn,
		ConfirmBtn
	}

	private GenericScrollView<CommonItemSimpleGrid>? CookPopScroll;

	private ECookPopType Type;

	private ExpSliderItem? ExpSliderItem;

	public CookSuccessView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, (Action)(() =>
		{
			OnClose();
		}));
		num++;
		span2[num] = (6, (Action)(() =>
		{
			OnConfirm();
		}));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		CookRewardPopData cookRewardPopData = OpenParam as CookRewardPopData;
		Type = cookRewardPopData.CookRewardPopType;
		CookPopScroll = new GenericScrollView<CommonItemSimpleGrid>(GetScrollViewWithScrollbar(3), CreatePropItem);
		((ULGUIBehaviour)GetButton(5)).GetRootComponent().SetUIActive(false);
		ExpSliderItem = new ExpSliderItem(GetItem(4));
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.FixSuccess, (Action)OnClose);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.FixSuccess, (Action)OnClose);
	}

	private void OnConfirm()
	{
		OnClose();
	}

	private void OnClose()
	{
		CloseMe();
	}

	private ILayoutItem<CommonItemSimpleGrid>? CreatePropItem(object? data, UUIItem uiItem, int index)
	{
		if (!(data is TItem tItem))
		{
			return null;
		}
		CommonItemSimpleGrid commonItemSimpleGrid = new CommonItemSimpleGrid(((UActorComponent)uiItem).GetOwner());
		commonItemSimpleGrid.RefreshItem(tItem.ItemData.ItemId, tItem.Count);
		return new LayoutItem<CommonItemSimpleGrid>
		{
			Key = index,
			Value = commonItemSimpleGrid
		};
	}

	protected override void OnAfterShow()
	{
		RefreshTitle();
		RefreshScroller();
		RefreshSlider();
	}

	private void RefreshTitle()
	{
		switch (Type)
		{
		case ECookPopType.Cook:
			LguiUtil.Instance.SetLocalText(GetText(0), "GetItem");
			break;
		case ECookPopType.Machining:
			LguiUtil.Instance.SetLocalText(GetText(0), "GetItem");
			break;
		}
	}

	private void RefreshScroller()
	{
		List<TItem> list = new List<TItem>();
		foreach (ICookPopItem cookItem in CookModel.Instance.GetCookItemList())
		{
			TItem item = new TItem(new InventoryDefine.GetItemData(cookItem.ItemId, 0), cookItem.ItemNum);
			list.Add(item);
		}
		CookPopScroll.RefreshByData(list);
	}

	private void RefreshSlider()
	{
		switch (Type)
		{
		case ECookPopType.Cook:
			ExpSliderItem.SetActive(visibility: true);
			ExpSliderItem.Update();
			break;
		case ECookPopType.Machining:
			ExpSliderItem.SetActive(visibility: false);
			break;
		}
	}

	protected override void OnBeforeDestroy()
	{
		CookPopScroll.ClearChildren();
	}
}
