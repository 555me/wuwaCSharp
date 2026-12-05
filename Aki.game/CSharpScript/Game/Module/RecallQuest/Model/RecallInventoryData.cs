using System.Collections.Generic;
using CSharpScript.Game.Module.Inventory;

namespace CSharpScript.Game.Module.RecallQuest.Model;

public class RecallInventoryData
{
	private readonly Dictionary<int, CommonItemData> VirtualItemMap = new Dictionary<int, CommonItemData>();

	private readonly Dictionary<int, int> CountMap = new Dictionary<int, int>();

	private readonly HashSet<InventoryDefine.EItemMainTypeId> OpenIdMainTypeConfigCache = new HashSet<InventoryDefine.EItemMainTypeId>();

	public void InitFromFullSnapshot(IReadOnlyList<(int ItemId, int Count)> items)
	{
		VirtualItemMap.Clear();
		CountMap.Clear();
		foreach (var item in items)
		{
			SetItem(item.ItemId, item.Count);
		}
	}

	public void SetItem(int itemId, int count)
	{
		CommonItemData value = new CommonItemData(itemId, 0, count, InventoryDefine.EItemDataType.CommonItem);
		VirtualItemMap[itemId] = value;
		CountMap[itemId] = count;
	}

	public void RemoveItem(int itemId)
	{
		VirtualItemMap.Remove(itemId);
		CountMap.Remove(itemId);
	}

	public void Clear()
	{
		VirtualItemMap.Clear();
		CountMap.Clear();
	}

	public int GetCount(int configId)
	{
		if (!CountMap.TryGetValue(configId, out var value))
		{
			return 0;
		}
		return value;
	}

	public bool IsEmpty()
	{
		return VirtualItemMap.Count == 0;
	}

	public HashSet<ItemDataBase> GetItemDataBaseSetByMainType(InventoryDefine.EItemMainTypeId mainType)
	{
		HashSet<ItemDataBase> hashSet = new HashSet<ItemDataBase>();
		foreach (CommonItemData value in VirtualItemMap.Values)
		{
			if (value.GetMainType() == mainType)
			{
				hashSet.Add(value);
			}
		}
		return hashSet;
	}

	public HashSet<InventoryDefine.EItemMainTypeId> GetAvailableMainTypes()
	{
		if (OpenIdMainTypeConfigCache.Count > 0)
		{
			return OpenIdMainTypeConfigCache;
		}
		OpenIdMainTypeConfigCache.Add(InventoryDefine.EItemMainTypeId.Common);
		OpenIdMainTypeConfigCache.Add(InventoryDefine.EItemMainTypeId.Material);
		OpenIdMainTypeConfigCache.Add(InventoryDefine.EItemMainTypeId.Mission);
		OpenIdMainTypeConfigCache.Add(InventoryDefine.EItemMainTypeId.Special);
		return OpenIdMainTypeConfigCache;
	}
}
