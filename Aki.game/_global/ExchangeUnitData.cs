using CSharpScript.Game.Module.Item;

public class ExchangeUnitData
{
	public int ItemId;

	public string Name = "";

	public int TotalCount = 999999999;

	public void SetDataByItemId(int itemId, int? totalCount = null)
	{
		if (ItemConfig.Instance.GetConfig(itemId).HasValue)
		{
			ItemId = itemId;
			Name = ItemConfig.Instance.GetItemName(itemId);
			TotalCount = ((totalCount > 0) ? totalCount.Value : InventoryModel.Instance.GetItemCountByConfigId(itemId));
		}
	}
}
