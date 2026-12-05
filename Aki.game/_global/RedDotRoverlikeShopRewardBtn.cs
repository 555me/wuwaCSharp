using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RedDotRoverlikeShopRewardBtn : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.PayShopGoodsBuy, (Action)EventCheck);
		EventSystem.Instance.Add<int, bool>(EEventName.RefreshPayShop, OnRefreshPayShop);
		EventSystem.Instance.Add<IEnumerable<PayShopDefine.EPayShopTabType>>(EEventName.RefreshAllPayShop, OnRefreshAllPayShop);
		EventSystem.Instance.Add<int>(EEventName.OnPlayerCurrencyChange, OnPlayerCurrencyChange);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.PayShopGoodsBuy, (Action)EventCheck);
		EventSystem.Instance.Remove<int, bool>(EEventName.RefreshPayShop, OnRefreshPayShop);
		EventSystem.Instance.Remove<IEnumerable<PayShopDefine.EPayShopTabType>>(EEventName.RefreshAllPayShop, OnRefreshAllPayShop);
		EventSystem.Instance.Remove<int>(EEventName.OnPlayerCurrencyChange, OnPlayerCurrencyChange);
	}

	protected override bool IsAllEventParamAsUId()
	{
		return false;
	}

	private void OnRefreshPayShop(int payShopId, bool ifItemRefresh)
	{
		EventCheck();
	}

	private void OnRefreshAllPayShop(IEnumerable<PayShopDefine.EPayShopTabType> idList)
	{
		EventCheck();
	}

	private void OnPlayerCurrencyChange(int itemId)
	{
		EventCheck();
	}

	protected override bool OnCheck(int uId = 0)
	{
		return (RoverlikeActivityController.Instance?.GetCurrentActivityData())?.HasShopRedDot() ?? false;
	}
}
