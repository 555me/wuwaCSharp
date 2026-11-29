using CSharpScript.Game.Module.Inventory;

public struct TCommonMultipleConsumeData
{
	public InventoryDefine.IGetItemData ItemData { get; set; }

	public int Count { get; set; }

	public TCommonMultipleConsumeData(InventoryDefine.IGetItemData itemData, int count)
	{
		ItemData = itemData;
		Count = count;
	}
}
