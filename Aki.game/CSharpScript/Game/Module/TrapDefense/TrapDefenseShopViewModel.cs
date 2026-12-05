using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseShopViewModel
{
	public ITrapDefenseShopGoods? SelectedGoods;

	private readonly List<Action<ITrapDefenseShopGoods>> DelegatesOnSelectGoods = new List<Action<ITrapDefenseShopGoods>>();

	public static TrapDefenseShopViewModel Create()
	{
		return new TrapDefenseShopViewModel();
	}

	public void AddOnSelectGoodsDelegate(Action<ITrapDefenseShopGoods> @delegate)
	{
		DelegatesOnSelectGoods.Add(@delegate);
	}

	public void RemoveOnSelectGoodsDelegate(Action<ITrapDefenseShopGoods> @delegate)
	{
		int num = DelegatesOnSelectGoods.IndexOf(@delegate);
		if (num >= 0)
		{
			DelegatesOnSelectGoods.RemoveAt(num);
		}
	}

	public void SelectGoods(ITrapDefenseShopGoods goods)
	{
		SelectedGoods = goods;
		foreach (Action<ITrapDefenseShopGoods> delegatesOnSelectGood in DelegatesOnSelectGoods)
		{
			delegatesOnSelectGood(goods);
		}
	}

	public void OnViewClose()
	{
		SelectedGoods = null;
		DelegatesOnSelectGoods.Clear();
	}
}
