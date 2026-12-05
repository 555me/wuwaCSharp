using CSharpScript.Game.Module.Inventory;

public class SelectablePropData : ISelectedData
{
	public int IncId { get; set; }

	public int ItemId { get; set; }

	public int Count { get; set; } = 1;

	public int SelectedCount { get; set; }

	public InventoryDefine.EItemDataType ItemDataType { get; set; }

	public int RoleId { get; set; }

	public int ResonanceLevel { get; set; }

	public string LevelText { get; set; } = "";

	public string ChipPath { get; set; } = "";

	public bool OnlyGold { get; set; }

	public bool IsSelectFrameFollowClick { get; set; }

	public bool? OnlyTextFlag { get; set; }

	public bool GetIsLock()
	{
		if (IncId < 0)
		{
			return false;
		}
		return InventoryModel.Instance.GetAttributeItemData(IncId)?.GetIsLock() ?? false;
	}
}
