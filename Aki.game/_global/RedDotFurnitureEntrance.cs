using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class RedDotFurnitureEntrance : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.UpdateFurnitureEntranceRedDot, (Action)EventCheck);
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.RefreshGoodsList, OnRefreshGoodsList);
		EventSystem.Instance.Add<IEnumerable<PayShopDefine.EPayShopTabType>>(EEventName.RefreshAllPayShop, OnRefreshAllPayShop);
		EventSystem.Instance.Add<List<PayShopItem>>(EEventName.OnPayShopConditionFinish, OnPayShopConditionFinish);
		EventSystem.Instance.Add<IReadOnlyDictionary<int, HashSet<int>>>(EEventName.UnLockGoods, OnUnLockGoods);
		EventSystem.Instance.Add<int>(EEventName.FurnitureFunctionOpenNotify, EventCheckWithUid);
		EventSystem.Instance.Add<int, IReadOnlyList<AreaInfo>>(EEventName.OnFurnitureAreaUnlockNotify, OnFurnitureAreaUnlockNotify);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.UpdateFurnitureEntranceRedDot, (Action)EventCheck);
		EventSystem.Instance.Remove<IReadOnlySet<int>>(EEventName.RefreshGoodsList, OnRefreshGoodsList);
		EventSystem.Instance.Remove<IEnumerable<PayShopDefine.EPayShopTabType>>(EEventName.RefreshAllPayShop, OnRefreshAllPayShop);
		EventSystem.Instance.Remove<List<PayShopItem>>(EEventName.OnPayShopConditionFinish, OnPayShopConditionFinish);
		EventSystem.Instance.Remove<IReadOnlyDictionary<int, HashSet<int>>>(EEventName.UnLockGoods, OnUnLockGoods);
		EventSystem.Instance.Remove<int>(EEventName.FurnitureFunctionOpenNotify, EventCheckWithUid);
		EventSystem.Instance.Remove<int, IReadOnlyList<AreaInfo>>(EEventName.OnFurnitureAreaUnlockNotify, OnFurnitureAreaUnlockNotify);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return FurnitureModel.Instance.CheckFurnitureEntranceRedDot();
	}

	private void OnUnLockGoods(IReadOnlyDictionary<int, HashSet<int>> payShopMap)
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

	private void OnPayShopConditionFinish(List<PayShopItem> shopItemList)
	{
		EventCheck();
	}

	private void OnFurnitureAreaUnlockNotify(int handleId, IReadOnlyList<AreaInfo> areaIds)
	{
		EventCheck();
	}
}
