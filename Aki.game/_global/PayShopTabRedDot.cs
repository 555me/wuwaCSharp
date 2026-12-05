using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class PayShopTabRedDot : RedDotBase
{
	protected override bool IsMultiple()
	{
		return true;
	}

	protected override bool IsAllEventParamAsUId()
	{
		return false;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.PayShopGoodsBuy, (Action)EventCheck);
		EventSystem.Instance.Add<int>(EEventName.GoodsRefreshDiscountTime, EventCheckWithUid);
		EventSystem.Instance.Add<PayShopDefine.EPayShopTabType>(EEventName.SwitchPayShopView, OnSwitchPayShopView);
		EventSystem.Instance.Add<int, bool>(EEventName.RefreshPayShop, OnRefreshPayShop);
		EventSystem.Instance.Add<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnRefreshGoods);
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.RefreshGoodsList, OnRefreshGoodsList);
		EventSystem.Instance.Add<IReadOnlyDictionary<int, HashSet<int>>>(EEventName.UnLockGoods, OnUnLockGoods);
		EventSystem.Instance.Add<int>(EEventName.RefreshPayShopTabRedDot, EventCheckWithUid);
		EventSystem.Instance.Add(EEventName.ReceiveWeekCardDataEvent, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.PayShopGoodsBuy, (Action)EventCheck);
		EventSystem.Instance.Remove<int>(EEventName.GoodsRefreshDiscountTime, EventCheckWithUid);
		EventSystem.Instance.Remove<PayShopDefine.EPayShopTabType>(EEventName.SwitchPayShopView, OnSwitchPayShopView);
		EventSystem.Instance.Remove<int, bool>(EEventName.RefreshPayShop, OnRefreshPayShop);
		EventSystem.Instance.Remove<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnRefreshGoods);
		EventSystem.Instance.Remove<IReadOnlySet<int>>(EEventName.RefreshGoodsList, OnRefreshGoodsList);
		EventSystem.Instance.Remove<IReadOnlyDictionary<int, HashSet<int>>>(EEventName.UnLockGoods, OnUnLockGoods);
		EventSystem.Instance.Remove<int>(EEventName.RefreshPayShopTabRedDot, EventCheckWithUid);
		EventSystem.Instance.Remove(EEventName.ReceiveWeekCardDataEvent, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		int currentPayShopId = PayShopModel.Instance.GetCurrentPayShopId();
		return PayShopModel.Instance.CheckPayShopTabHasRedDot((PayShopDefine.EPayShopTabType)currentPayShopId, uId);
	}

	private void OnRefreshGoods(int goodsId, PayShopDefine.EPayShopTabType payShopId, int tabId)
	{
		EventCheck();
	}

	private void OnUnLockGoods(IReadOnlyDictionary<int, HashSet<int>> payShopMap)
	{
		EventCheck();
	}

	private void OnRefreshPayShop(int payShopId, bool ifItemRefresh)
	{
		EventCheck();
	}

	private void OnSwitchPayShopView(PayShopDefine.EPayShopTabType payShopId)
	{
		EventCheck();
	}

	private void OnRefreshGoodsList(IReadOnlySet<int> tabSet)
	{
		EventCheck();
	}
}
