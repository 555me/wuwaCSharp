using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RogueShopTabView : UiTabViewBase, IUiTabViewRefresh
{
	private enum EDiscountShopComponent
	{
		ScrollerItem,
		Scroller,
		HoriGroupScroller,
		TabItem,
		TabPanel,
		TitleTips,
		ScrollerItemRecharge,
		PanelItem,
		EmptyItem,
		EmptyText
	}

	protected TabComponent<PayShopSwitchItem>? TabGroup;

	protected List<IPayShopUnionData> PayShopGoodsList = new List<IPayShopUnionData>();

	protected int CurrentSelectTabId;

	protected LoopScrollView<GridProxyAbstract<IPayShopUnionData>, IPayShopUnionData>? LoopScrollView;

	private int CurrentShopId;

	private TimerHandle? TimerHandle;

	private const int TIMEGAP = 1000;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUILoopScrollViewComponent)),
			(3, typeof(UUIItem)),
			(2, typeof(UUIHorizontalLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText))
		};
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.GoodsSoldOut, OnGoodsSoldOut);
		EventSystem.Instance.Add<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnRefreshGoods);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.GoodsSoldOut, (Delegate)new Action<int>(OnGoodsSoldOut));
		EventSystem.Instance.Remove(EEventName.RefreshGoods, (Delegate)new Action<int, PayShopDefine.EPayShopTabType, int>(OnRefreshGoods));
	}

	private void OnRefreshGoods(int goodsId, PayShopDefine.EPayShopTabType shopId, int tabId)
	{
		if (CurrentShopId == (int)shopId && CurrentSelectTabId == tabId)
		{
			LoopScrollView.RefreshAllGridProxies();
		}
	}

	private void OnGoodsSoldOut(int goodsId)
	{
		RefreshLoopScroll(CurrentSelectTabId);
	}

	protected override void OnStart()
	{
		TabGroup = new TabComponent<PayShopSwitchItem>(((ULGUIBehaviour)GetHorizontalLayout(2)).GetRootComponent(), TabItemProxyCreate, ToggleCallBack, GetItem(3));
		UUIItem scrollItem = GetScrollItem();
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		AActor owner = ((UActorComponent)scrollItem).GetOwner();
		LoopScrollView = new LoopScrollView<GridProxyAbstract<IPayShopUnionData>, IPayShopUnionData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), InitItem);
		GetItem(0).SetUIActive(false);
		GetItem(6).SetUIActive(false);
		GetItem(8).SetUIActive(false);
		LguiUtil.Instance.SetLocalTextNew(GetText(9), "Rogue_Shop_Sold_out");
	}

	protected UUIItem GetScrollItem()
	{
		return GetItem(0);
	}

	protected PayShopItem InitItem()
	{
		return new PayShopItem();
	}

	private PayShopSwitchItem TabItemProxyCreate(UUIItem? uiItem, int? index)
	{
		return new PayShopSwitchItem();
	}

	private void ToggleCallBack(int tabIndex)
	{
		List<int> payShopTabIdList = PayShopModel.Instance.GetPayShopTabIdList((PayShopDefine.EPayShopTabType)CurrentShopId);
		CurrentSelectTabId = payShopTabIdList[tabIndex];
		RefreshLoopScroll(CurrentSelectTabId);
	}

	protected void RefreshLoopScroll(int tabId)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		List<PayShopGoods> payShopTabData = PayShopModel.Instance.GetPayShopTabData((PayShopDefine.EPayShopTabType)CurrentShopId, tabId);
		PayShopGoodsList.Clear();
		foreach (PayShopGoods item in payShopTabData)
		{
			PayShopGoodsList.Add(item);
		}
		LoopScrollView.ReloadProxyData(GetProxyData, PayShopGoodsList.Count, cacheData: false);
		((ULGUIBehaviour)GetLoopScrollViewComponent(1)).RootUIComp.Get().SetUIActive(PayShopGoodsList.Count > 0);
		GetItem(8).SetUIActive(PayShopGoodsList.Count <= 0);
	}

	protected IPayShopUnionData GetProxyData(int gridIndex)
	{
		return PayShopGoodsList[gridIndex];
	}

	protected override void OnAfterShow()
	{
		CurrentShopId = (int)Params;
		int selectIndex = 0;
		if (ExtraParams != null)
		{
			int switchId = (int)ExtraParams;
			List<int> payShopTabIdList = PayShopModel.Instance.GetPayShopTabIdList((PayShopDefine.EPayShopTabType)CurrentShopId);
			selectIndex = payShopTabIdList.FindIndex((int tabId) => tabId == switchId);
			selectIndex = MathUtils.Instance.Clamp(selectIndex, 0, payShopTabIdList.Count - 1);
		}
		((UUIItem)GetText(5)).SetUIActive(false);
		UpdateTabs(selectIndex);
		AddTimer();
		OnDiscountShopAfterShow();
	}

	protected virtual void OnDiscountShopAfterShow()
	{
	}

	private void AddTimer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			OnRefreshTimer();
		}), 1000f, 1f, (Stat)null, (string)null, true);
	}

	private void RemoveTimer()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	private void OnRefreshTimer()
	{
		EventSystem.Instance.Emit(EEventName.DiscountShopTimerRefresh);
	}

	private void UpdateTabs(int selectIndex)
	{
		List<int> tabIdList = PayShopModel.Instance.GetPayShopTabIdList((PayShopDefine.EPayShopTabType)CurrentShopId);
		int count = tabIdList.Count;
		TabGroup.ResetLastSelectTab();
		TabGroup.RefreshTabItemByLength(count, CallBack);
		void CallBack()
		{
			foreach (KeyValuePair<int, PayShopSwitchItem> item in TabGroup.GetTabItemMap())
			{
				int key = item.Key;
				PayShopSwitchItem value = item.Value;
				value.UpdateView((PayShopDefine.EPayShopTabType)CurrentShopId, tabIdList[key]);
				value.BindRedDot(ERedDotName.PayShopTab, tabIdList[key]);
			}
			TabGroup.SelectToggleByIndex(selectIndex, bIgnored: true);
		}
	}

	public void RefreshView(object? @params)
	{
		if (!(@params is int))
		{
			RefreshLoopScroll(CurrentSelectTabId);
		}
	}

	protected override void OnBeforeHide()
	{
		RemoveTimer();
	}

	protected override void OnBeforeDestroy()
	{
		TabGroup.Destroy();
		LoopScrollView.ClearGridProxies();
	}
}
