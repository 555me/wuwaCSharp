using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class PayShopInstanceRedDot : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.FunctionPayShop;
	}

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
		EventSystem.Instance.Add<IEnumerable<PayShopDefine.EPayShopTabType>>(EEventName.RefreshAllPayShop, OnRefreshAllPayShop);
		EventSystem.Instance.Add<int, bool>(EEventName.RefreshPayShop, OnRefreshPayShop);
		EventSystem.Instance.Add<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnRefreshGoods);
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.RefreshGoodsList, OnRefreshGoodsList);
		EventSystem.Instance.Add<IReadOnlyDictionary<int, HashSet<int>>>(EEventName.UnLockGoods, OnUnLockGoods);
		EventSystem.Instance.Add<PayShopDefine.EPayShopTabType>(EEventName.RefreshPayShopInstanceRedDot, OnRefreshPayShopInstanceRedDot);
		EventSystem.Instance.Add(EEventName.ReceiveWeekCardDataEvent, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.PayShopGoodsBuy, (Action)EventCheck);
		EventSystem.Instance.Remove<int>(EEventName.GoodsRefreshDiscountTime, EventCheckWithUid);
		EventSystem.Instance.Remove<IEnumerable<PayShopDefine.EPayShopTabType>>(EEventName.RefreshAllPayShop, OnRefreshAllPayShop);
		EventSystem.Instance.Remove<int, bool>(EEventName.RefreshPayShop, OnRefreshPayShop);
		EventSystem.Instance.Remove<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnRefreshGoods);
		EventSystem.Instance.Remove<IReadOnlySet<int>>(EEventName.RefreshGoodsList, OnRefreshGoodsList);
		EventSystem.Instance.Remove<IReadOnlyDictionary<int, HashSet<int>>>(EEventName.UnLockGoods, OnUnLockGoods);
		EventSystem.Instance.Remove<PayShopDefine.EPayShopTabType>(EEventName.RefreshPayShopInstanceRedDot, OnRefreshPayShopInstanceRedDot);
		EventSystem.Instance.Remove(EEventName.ReceiveWeekCardDataEvent, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return PayShopModel.Instance.CheckPayShopHasRedDot((PayShopDefine.EPayShopTabType)uId);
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

	private void OnRefreshAllPayShop(IEnumerable<PayShopDefine.EPayShopTabType> idList)
	{
		EventCheck();
	}

	private void OnRefreshGoodsList(IReadOnlySet<int> tabSet)
	{
		EventCheck();
	}

	private void OnRefreshPayShopInstanceRedDot(PayShopDefine.EPayShopTabType payShopId)
	{
		EventCheck();
	}
}
