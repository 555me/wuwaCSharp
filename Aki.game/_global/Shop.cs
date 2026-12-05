using System.Collections.Generic;
using Aki.Protocol;

public class Shop
{
	private uint InnerUpdateTime;

	private readonly Dictionary<int, ShopItemInfoNew> ItemList;

	public uint UpdateTime => InnerUpdateTime;

	public Shop(ShopInfo shopInfo)
	{
		InnerUpdateTime = shopInfo.UpdateTime;
		ItemList = new Dictionary<int, ShopItemInfoNew>();
		UpdateShopItemList((IEnumerable<ShopItemInfoNew>)shopInfo.ItemInfoList);
	}

	public void UpdateRefreshTime(uint refreshTime)
	{
		InnerUpdateTime = refreshTime;
	}

	public void UpdateShopItemList(IEnumerable<ShopItemInfoNew> itemInfoList)
	{
		ItemList.Clear();
		foreach (ShopItemInfoNew itemInfo in itemInfoList)
		{
			ItemList[itemInfo.Id] = itemInfo;
		}
	}

	public ShopItemInfoNew? GetItemInfo(int id)
	{
		if (ItemList.TryGetValue(id, out ShopItemInfoNew value))
		{
			return value;
		}
		return null;
	}

	public Dictionary<int, ShopItemInfoNew> GetItemList()
	{
		return ItemList;
	}
}
