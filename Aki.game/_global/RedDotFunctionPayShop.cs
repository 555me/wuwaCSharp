using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class RedDotFunctionPayShop : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.BattleViewMenu;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnFunctionViewShow, (Action)EventCheck);
		EventSystem.Instance.Add<IEnumerable<PayShopDefine.EPayShopTabType>>(EEventName.RefreshAllPayShop, OnRefreshAllPayShop);
		EventSystem.Instance.Add(EEventName.RefreshPayShopEntranceRedDot, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnFunctionViewShow, (Action)EventCheck);
		EventSystem.Instance.Remove<IEnumerable<PayShopDefine.EPayShopTabType>>(EEventName.RefreshAllPayShop, OnRefreshAllPayShop);
		EventSystem.Instance.Remove(EEventName.RefreshPayShopEntranceRedDot, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return PayShopModel.Instance.CheckPayShopEntranceHasRedDot();
	}

	private void OnRefreshAllPayShop(IEnumerable<PayShopDefine.EPayShopTabType> idList)
	{
		EventCheck();
	}
}
