using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PayShopExchangeEntryView : UiTabViewBase, IUiTabViewRefresh
{
	private enum EPayShopExchangeEntryViewDefine
	{
		TabRootLayout,
		ScrollView,
		ScrollItem
	}

	protected LoopScrollView<PayShopGiftItem, PayShopGoods>? LoopScrollView;

	protected GenericScrollView<PayShopSecondTabItem>? TabLayout;

	protected int CurrentTabId;

	protected List<PayShopGoods> PayShopGoodsList = new List<PayShopGoods>();

	protected Dictionary<int, int> PayShopGoodsMap = new Dictionary<int, int>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIScrollViewWithScrollbarComponent)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		TabLayout = new GenericScrollView<PayShopSecondTabItem>(GetScrollViewWithScrollbar(0), InitTabItem);
		UUIItem item = GetItem(2);
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		AActor owner = ((UActorComponent)item).GetOwner();
		LoopScrollView = new LoopScrollView<PayShopGiftItem, PayShopGoods>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), InitItem);
	}

	protected void RefreshTabItem()
	{
		List<int> payShopTabIdList = PayShopModel.Instance.GetPayShopTabIdList((PayShopDefine.EPayShopTabType)Params);
		CurrentTabId = payShopTabIdList[0];
		TabLayout.RefreshByData(payShopTabIdList);
		SelectTabItem();
	}

	protected void SelectTabItem()
	{
		if (CurrentTabId != 0)
		{
			TabLayout.GetScrollItemByKey(CurrentTabId)?.SetToggleState(bSelected: true);
		}
	}

	protected void RefreshLoopScroll()
	{
		PayShopGoodsList = PayShopModel.Instance.GetPayShopTabData(PayShopDefine.EPayShopTabType.ExchangeEntry, CurrentTabId);
		LoopScrollView.ReloadProxyData(GetProxyData, PayShopGoodsList.Count, cacheData: false);
	}

	protected override void OnBeforeShow()
	{
		RefreshTabItem();
		LoopScrollView.ClearGridProxies();
		RefreshLoopScroll();
	}

	protected override void OnBeforeHide()
	{
		LoopScrollView.ClearGridProxies();
	}

	protected override void OnBeforeDestroy()
	{
		if (TabLayout != null)
		{
			TabLayout.ClearChildren();
			TabLayout = null;
		}
	}

	private ILayoutItem<PayShopSecondTabItem> InitTabItem(object tabId, UUIItem uiItem, int index)
	{
		PayShopSecondTabItem payShopSecondTabItem = new PayShopSecondTabItem(uiItem);
		payShopSecondTabItem.SetName(PayShopDefine.EPayShopTabType.ExchangeEntry, (int)tabId);
		payShopSecondTabItem.SetToggleFunction(TabToggleFunction);
		return new LayoutItem<PayShopSecondTabItem>
		{
			Key = (int)tabId,
			Value = payShopSecondTabItem
		};
	}

	private void TabToggleFunction(int tabId)
	{
		if (CurrentTabId != 0)
		{
			TabLayout.GetScrollItemByKey(CurrentTabId)?.SetToggleState(bSelected: false);
		}
		CurrentTabId = tabId;
		LoopScrollView.ClearGridProxies();
		RefreshLoopScroll();
	}

	private PayShopGiftItem InitItem()
	{
		PayShopGiftItem payShopGiftItem = new PayShopGiftItem(EQualityPathType.PathType1);
		payShopGiftItem.SetToggleFunction(OpenExchangeView);
		return payShopGiftItem;
	}

	private void OpenExchangeView(int goodsId)
	{
		PayShopController.Instance.OpenExchangePopView(goodsId);
	}

	private PayShopGoods GetProxyData(int gridIndex)
	{
		return PayShopGoodsList[gridIndex];
	}

	public void RefreshView(object? @params)
	{
		if (@params is int num)
		{
			if (CurrentTabId != num)
			{
				CurrentTabId = num;
				SelectTabItem();
			}
			LoopScrollView.ClearGridProxies();
			RefreshLoopScroll();
		}
		else if (@params is HashSet<int> hashSet && hashSet.Contains(CurrentTabId))
		{
			LoopScrollView.ClearGridProxies();
			RefreshLoopScroll();
		}
	}
}
