using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;

public class AchievementGridItem : LoopScrollSmallItemGrid<AchievementGridItemData>
{
	private int ConfigId;

	protected override void OnRefresh(AchievementGridItemData data, bool isSelected, int gridIndex)
	{
		Refresh(data, isSelected, gridIndex);
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	protected override void OnExtendToggleClicked()
	{
		ItemController.Instance.OpenItemTipsByItemId(ConfigId);
	}

	public override void Refresh(AchievementGridItemData data, bool isSelected, int gridIndex)
	{
		if (data != null && data.Data.HasValue)
		{
			InventoryDefine.IGetItemData itemData = data.Data.Value.ItemData;
			int count = data.Data.Value.Count;
			ConfigId = itemData.ItemId;
			bool getRewardState = data.GetRewardState;
			PropSmallItemGrid propSmallItemGrid = new PropSmallItemGrid();
			propSmallItemGrid.Data = data;
			propSmallItemGrid.ItemConfigId = ConfigId;
			propSmallItemGrid.BottomText = ((count > 0) ? $"{count}" : "");
			propSmallItemGrid.IsReceivedVisible = getRewardState;
			Apply(propSmallItemGrid);
		}
	}
}
