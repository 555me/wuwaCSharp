using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.RougeActivity;

public class RedDotRoguelikeShop : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RoguelikeDataUpdate, (Action)EventCheck);
		EventSystem.Instance.Add<IEnumerable<PayShopDefine.EPayShopTabType>>(EEventName.RefreshAllPayShop, OnRefreshAllPayShop);
		EventSystem.Instance.Add<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnRefreshGoods);
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.RefreshGoodsList, OnRefreshGoodsList);
		EventSystem.Instance.Add<int, bool>(EEventName.RefreshPayShop, OnRefreshPayShop);
		EventSystem.Instance.Add(EEventName.CrossDay, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RoguelikeDataUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove<IEnumerable<PayShopDefine.EPayShopTabType>>(EEventName.RefreshAllPayShop, OnRefreshAllPayShop);
		EventSystem.Instance.Remove<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnRefreshGoods);
		EventSystem.Instance.Remove<IReadOnlySet<int>>(EEventName.RefreshGoodsList, OnRefreshGoodsList);
		EventSystem.Instance.Remove<int, bool>(EEventName.RefreshPayShop, OnRefreshPayShop);
		EventSystem.Instance.Remove(EEventName.CrossDay, (Action)EventCheck);
	}

	protected override bool IsAllEventParamAsUId()
	{
		return false;
	}

	protected override bool OnCheck(int uId = 0)
	{
		ActivityRogueController.Instance.RefreshActivityRedDot();
		return RoguelikeModel.Instance.CheckRoguelikeShopRedDot();
	}

	private void OnRefreshGoods(int goodsId, PayShopDefine.EPayShopTabType payShopId, int tabId)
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
}
