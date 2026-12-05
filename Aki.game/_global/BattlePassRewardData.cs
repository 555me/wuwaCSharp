using System.Collections.Generic;
using Aki.Protocol;

public class BattlePassRewardData
{
	public List<BattlePassRewardItem> FreeRewardItem = new List<BattlePassRewardItem>();

	public List<BattlePassRewardItem> PayRewardItem = new List<BattlePassRewardItem>();

	public int? Level = 0;

	public BattlePassRewardData(int? level)
	{
		Level = level;
	}

	public bool IsThisType(EBattlePassItemType type)
	{
		foreach (BattlePassRewardItem item in FreeRewardItem)
		{
			if (item.ItemType == type)
			{
				return true;
			}
		}
		foreach (BattlePassRewardItem item2 in PayRewardItem)
		{
			if (item2.ItemType == type)
			{
				return true;
			}
		}
		return false;
	}

	public int GetItemCount(BattlePassType type, int itemId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)type == 0)
		{
			return GetFreeRewardItem(itemId).Item.Value.Count;
		}
		return GetPayRewardItem(itemId).Item.Value.Count;
	}

	public BattlePassRewardItem? GetFreeRewardItem(int itemId)
	{
		foreach (BattlePassRewardItem item in FreeRewardItem)
		{
			if (item.Item.Value.ItemData.ItemId == itemId)
			{
				return item;
			}
		}
		return null;
	}

	public BattlePassRewardItem? GetPayRewardItem(int itemId)
	{
		foreach (BattlePassRewardItem item in PayRewardItem)
		{
			if (item.Item.Value.ItemData.ItemId == itemId)
			{
				return item;
			}
		}
		return null;
	}
}
