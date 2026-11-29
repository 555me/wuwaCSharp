using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Inventory;

public class NormalInventoryDataProxy : InventoryDataProxy
{
	private readonly InventoryModel Model;

	public NormalInventoryDataProxy(InventoryModel model)
	{
		Model = model;
	}

	public override List<ItemMainType> GetOpenIdMainTypeConfig()
	{
		return Model.GetOpenIdMainTypeConfigBase();
	}

	public override HashSet<ItemDataBase> GetItemDataBaseByMainType(InventoryDefine.EItemMainTypeId mainType)
	{
		return Model.GetItemDataBaseByMainTypeBase(mainType);
	}

	public override int GetInventoryItemGridCountByMainType(InventoryDefine.EItemMainTypeId mainType)
	{
		return Model.GetInventoryItemGridCountByMainTypeBase(mainType);
	}

	public override bool SupportShowCurrency()
	{
		return true;
	}

	public override int GetItemCountByConfigId(int itemConfigId, int uniqueId)
	{
		return Model.GetItemCountByConfigIdBase(itemConfigId, uniqueId);
	}

	public override int GetCommonItemCount(int configId, int uniqueId)
	{
		return Model.GetCommonItemCountBase(configId, uniqueId);
	}
}
