using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;

public class MainInterfaceData
{
	public List<ItemRewardInfo> WaitList = new List<ItemRewardInfo>();

	public void InsertItemRewardInfo(AddCountItemInfo[] addCountItemInfo)
	{
		foreach (AddCountItemInfo val in addCountItemInfo)
		{
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(val.Id);
			if (itemConfigData != null && itemConfigData.ShowInBag)
			{
				ItemRewardInfo itemRewardInfo = new ItemRewardInfo();
				itemRewardInfo.ItemCount = val.Count;
				itemRewardInfo.ItemId = val.Id;
				itemRewardInfo.Quality = itemConfigData.QualityId;
				WaitList.Add(itemRewardInfo);
			}
		}
		WaitList.Sort((ItemRewardInfo aRewardInfo, ItemRewardInfo bRewardInfo) => bRewardInfo.Quality - aRewardInfo.Quality);
	}

	public void AddItemRewardInfo(ItemRewardInfo addItem)
	{
		if (addItem != null)
		{
			WaitList.Add(addItem);
		}
	}

	public void SortWaitList()
	{
		WaitList.RemoveAll((ItemRewardInfo x) => x == null);
		WaitList.Sort((ItemRewardInfo aRewardInfo, ItemRewardInfo bRewardInfo) => bRewardInfo.Quality - aRewardInfo.Quality);
	}

	public void Clear()
	{
	}
}
