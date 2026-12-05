using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class RedDotMoonChasingShop : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.MoonChasingRewardAndShop;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.MoonChasingRefreshRewardRedDot, (Action)EventCheck);
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.RefreshGoodsList, OnRefreshGoodsList);
		EventSystem.Instance.Add<IReadOnlyDictionary<int, HashSet<int>>>(EEventName.UnLockGoods, OnUnLockGoods);
		EventSystem.Instance.Add<int>(EEventName.GoodsSoldOut, OnGoodsSoldOut);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.MoonChasingRefreshRewardRedDot, (Action)EventCheck);
		EventSystem.Instance.Remove<IReadOnlySet<int>>(EEventName.RefreshGoodsList, OnRefreshGoodsList);
		EventSystem.Instance.Remove<IReadOnlyDictionary<int, HashSet<int>>>(EEventName.UnLockGoods, OnUnLockGoods);
		EventSystem.Instance.Remove<int>(EEventName.GoodsSoldOut, OnGoodsSoldOut);
	}

	protected override bool IsAllEventParamAsUId()
	{
		return false;
	}

	protected override bool OnCheck(int uId = 0)
	{
		ActivityMoonChasingController.Instance.RefreshActivityRedDot();
		return MoonChasingRewardModel.Instance.GetShopRedDotState();
	}

	private void OnGoodsSoldOut(int _)
	{
		EventCheck();
	}

	private void OnUnLockGoods(IReadOnlyDictionary<int, HashSet<int>> payShopMap)
	{
		EventCheck();
	}

	private void OnRefreshGoodsList(IReadOnlySet<int> tabSet)
	{
		EventCheck();
	}
}
