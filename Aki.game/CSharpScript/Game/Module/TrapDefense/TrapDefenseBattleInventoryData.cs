using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBattleInventoryData
{
	public Dictionary<int, TrapDefenseBattleItemData> ItemMap = new Dictionary<int, TrapDefenseBattleItemData>();

	public static TrapDefenseBattleInventoryData Create()
	{
		TrapDefenseBattleInventoryData trapDefenseBattleInventoryData = new TrapDefenseBattleInventoryData();
		trapDefenseBattleInventoryData.Init();
		return trapDefenseBattleInventoryData;
	}

	public int GetOwnItemTypeCount()
	{
		int num = 0;
		foreach (TrapDefenseBattleItemData value in ItemMap.Values)
		{
			if (value.InventoryCount > 0)
			{
				num++;
			}
		}
		return num;
	}

	private void Init()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		foreach (TrapDefenseItem item in TrapDefenseConfig.Instance.GetAllTrapDefenseItem())
		{
			TrapDefenseBattleItemData trapDefenseBattleItemData = TrapDefenseBattleItemData.Create(item);
			ItemMap.Add(trapDefenseBattleItemData.Config.Id, trapDefenseBattleItemData);
		}
	}

	public TrapDefenseBattleItemData? GetItemData(int itemId)
	{
		ItemMap.TryGetValue(itemId, out TrapDefenseBattleItemData value);
		return value;
	}

	public void UpdateItemData(IReadOnlyList<TrapDefenseItemPbData> itemDataList)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		foreach (TrapDefenseItemPbData itemData in itemDataList)
		{
			if (!ItemMap.TryGetValue(itemData.ConfigId, out TrapDefenseBattleItemData value))
			{
				value = TrapDefenseBattleItemData.Create(TrapDefenseConfig.Instance.GetTrapDefenseItemConfigById(itemData.ConfigId).Value);
				ItemMap.Add(itemData.ConfigId, value);
			}
			value.UpdateByServerData(itemData.CarryCount, itemData.CarryLimit);
		}
	}
}
