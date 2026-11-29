using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;

namespace CSharpScript.Game.Module.RecallQuest.Model;

public class RecallInventoryDataProxy : InventoryDataProxy
{
	private readonly RecallInventoryData Data;

	public RecallInventoryDataProxy(RecallInventoryData data)
	{
		Data = data;
	}

	public override List<ItemMainType> GetOpenIdMainTypeConfig()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		HashSet<InventoryDefine.EItemMainTypeId> availableMainTypes = Data.GetAvailableMainTypes();
		IReadOnlyList<ItemMainType>? obj = InventoryConfig.Instance.GetAllMainTypeConfig() ?? Array.Empty<ItemMainType>();
		List<ItemMainType> list = new List<ItemMainType>();
		foreach (ItemMainType item in obj)
		{
			ItemMainType current = item;
			if (current.BShowInInventoryView && availableMainTypes.Contains((InventoryDefine.EItemMainTypeId)current.Id))
			{
				list.Add(current);
			}
		}
		list.Sort((ItemMainType a, ItemMainType b) => a.SequenceId - b.SequenceId);
		return list;
	}

	public override HashSet<ItemDataBase> GetItemDataBaseByMainType(InventoryDefine.EItemMainTypeId mainType)
	{
		return Data.GetItemDataBaseSetByMainType(mainType);
	}

	public override int GetInventoryItemGridCountByMainType(InventoryDefine.EItemMainTypeId mainType)
	{
		return 0;
	}

	public override bool SupportShowCurrency()
	{
		return false;
	}

	public override int GetItemCountByConfigId(int itemConfigId, int uniqueId)
	{
		return Data.GetCount(itemConfigId);
	}

	public override int GetCommonItemCount(int configId, int uniqueId)
	{
		return Data.GetCount(configId);
	}
}
