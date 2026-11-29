using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Infrastructure;

public class RedDotInfrShop : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.Infrastructure;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnRefreshGoods);
		EventSystem.Instance.Add(EEventName.InfrastructureShopRedDotUpdate, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.InfrastructureFireDataUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnRefreshGoods);
		EventSystem.Instance.Remove(EEventName.InfrastructureShopRedDotUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.InfrastructureFireDataUpdate, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return InfrastructureModel.Instance.GetShopHasNewRedDot();
	}

	private void OnRefreshGoods(int goodsId, PayShopDefine.EPayShopTabType payShopId, int tabId)
	{
		EventCheck();
	}
}
