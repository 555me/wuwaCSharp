using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Inventory;

public abstract class InventoryDataProxy
{
	protected int SelectedTypeIndex;

	public abstract List<ItemMainType> GetOpenIdMainTypeConfig();

	public abstract HashSet<ItemDataBase> GetItemDataBaseByMainType(InventoryDefine.EItemMainTypeId mainType);

	public abstract int GetInventoryItemGridCountByMainType(InventoryDefine.EItemMainTypeId mainType);

	public abstract bool SupportShowCurrency();

	public abstract int GetItemCountByConfigId(int itemConfigId, int uniqueId);

	public abstract int GetCommonItemCount(int configId, int uniqueId);

	public int GetSelectedTypeIndex()
	{
		return SelectedTypeIndex;
	}

	public void SetSelectedTypeIndex(int index)
	{
		SelectedTypeIndex = index;
	}
}
