using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseShopData
{
	public Dictionary<int, TrapDefenseShopItemData> ItemGoodsMap = new Dictionary<int, TrapDefenseShopItemData>();

	public Dictionary<int, TrapDefenseShopBuffData> BuffGoodsMap = new Dictionary<int, TrapDefenseShopBuffData>();

	public TrapDefenseShopPanelInfo? ServerDataCache;

	public int TotalRefreshCount;

	public int RemainingRefreshCount;

	public int RefreshCost;

	public List<TrapDefenseShopItemData> ItemGoodsList => new List<TrapDefenseShopItemData>(ItemGoodsMap.Values);

	public List<TrapDefenseShopBuffData> BuffGoodsList => new List<TrapDefenseShopBuffData>(BuffGoodsMap.Values);

	public static TrapDefenseShopData Create()
	{
		TrapDefenseShopData trapDefenseShopData = new TrapDefenseShopData();
		trapDefenseShopData.Init();
		return trapDefenseShopData;
	}

	public void UpdateByServerData(TrapDefenseShopPanelInfo serverData)
	{
		ServerDataCache = serverData;
		TryUpdateData();
	}

	public void TryUpdateData()
	{
		if (ServerDataCache == null)
		{
			return;
		}
		TrapDefenseShopPanelInfo serverDataCache = ServerDataCache;
		TotalRefreshCount = serverDataCache.TotalRefreshTimes;
		RemainingRefreshCount = serverDataCache.RemainRefreshTimes;
		RefreshCost = serverDataCache.RefreshCost;
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		Dictionary<int, bool> dictionary2 = new Dictionary<int, bool>();
		foreach (TrapDefenseShopProductPbInfo shopProductPbInfo in serverDataCache.ShopProductPbInfos)
		{
			if (shopProductPbInfo.ItemPbInfo != null)
			{
				if (ItemGoodsMap.ContainsKey(shopProductPbInfo.ItemPbInfo.ItemConfigId))
				{
					ItemGoodsMap[shopProductPbInfo.ItemPbInfo.ItemConfigId].Update(shopProductPbInfo);
				}
				else
				{
					TrapDefenseShopItemData trapDefenseShopItemData = TrapDefenseShopItemData.Create(shopProductPbInfo);
					ItemGoodsMap.Add(trapDefenseShopItemData.Id, trapDefenseShopItemData);
				}
				dictionary[shopProductPbInfo.ItemPbInfo.ItemConfigId] = true;
			}
			else if (shopProductPbInfo.BdGroupPbInfo != null)
			{
				if (BuffGoodsMap.ContainsKey(shopProductPbInfo.BdGroupPbInfo.BdGrougConfigId))
				{
					BuffGoodsMap[shopProductPbInfo.BdGroupPbInfo.BdGrougConfigId].Update(shopProductPbInfo);
				}
				else
				{
					TrapDefenseShopBuffData trapDefenseShopBuffData = TrapDefenseShopBuffData.Create(shopProductPbInfo);
					BuffGoodsMap.Add(trapDefenseShopBuffData.Id, trapDefenseShopBuffData);
				}
				dictionary2[shopProductPbInfo.BdGroupPbInfo.BdGrougConfigId] = true;
			}
		}
		foreach (int item in new List<int>(ItemGoodsMap.Keys))
		{
			if (!dictionary.ContainsKey(item))
			{
				ItemGoodsMap.Remove(item);
			}
		}
		foreach (int item2 in new List<int>(BuffGoodsMap.Keys))
		{
			if (!dictionary2.ContainsKey(item2))
			{
				BuffGoodsMap.Remove(item2);
			}
		}
		ServerDataCache = null;
	}

	public int SortGoods(ITrapDefenseShopGoods a, ITrapDefenseShopGoods b)
	{
		if (a.Disable != b.Disable)
		{
			if (!a.Disable)
			{
				return -1;
			}
			return 1;
		}
		float num = (float)((a.CurrentPrice == 0) ? 1 : a.CurrentPrice) / (float)((a.OriginalPrice.GetValueOrDefault() == 0) ? 1 : a.OriginalPrice.Value);
		float num2 = (float)((b.CurrentPrice == 0) ? 1 : b.CurrentPrice) / (float)((b.OriginalPrice.GetValueOrDefault() == 0) ? 1 : b.OriginalPrice.Value);
		if (num != num2)
		{
			if (!(num - num2 > 0f))
			{
				return -1;
			}
			return 1;
		}
		if (a.QualityId != b.QualityId)
		{
			return b.QualityId.CompareTo(a.QualityId);
		}
		return a.Id.CompareTo(b.Id);
	}

	private void Init()
	{
	}
}
