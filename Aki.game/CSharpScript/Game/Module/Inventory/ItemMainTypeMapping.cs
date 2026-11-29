using System.Collections.Generic;

namespace CSharpScript.Game.Module.Inventory;

public class ItemMainTypeMapping
{
	public readonly InventoryDefine.EItemMainTypeId MainType;

	private readonly HashSet<ItemDataBase> ItemDataSet = new HashSet<ItemDataBase>();

	public ItemMainTypeMapping(InventoryDefine.EItemMainTypeId itemMainType)
	{
		MainType = itemMainType;
	}

	public void Add(ItemDataBase itemData)
	{
		ItemDataSet.Add(itemData);
	}

	public void Remove(ItemDataBase itemData)
	{
		ItemDataSet.Remove(itemData);
	}

	public HashSet<ItemDataBase> GetSet()
	{
		return ItemDataSet;
	}

	public bool HasRedDot()
	{
		foreach (ItemDataBase item in ItemDataSet)
		{
			if (item.HasRedDot())
			{
				return true;
			}
		}
		return false;
	}
}
