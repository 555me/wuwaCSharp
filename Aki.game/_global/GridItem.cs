using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;

public class GridItem : LoopScrollSmallItemGrid<GridItemData>
{
	private int ConfigId;

	protected override void OnRefresh(GridItemData data, bool isSelected, int gridIndex)
	{
		Refresh(data);
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	protected override void OnExtendToggleClicked()
	{
		ItemController.Instance.OpenItemTipsByItemId(ConfigId);
	}

	public void Refresh(GridItemData data)
	{
		if (data != null && data.Data.HasValue)
		{
			InventoryDefine.IGetItemData itemData = data.Data.Value.ItemData;
			int count = data.Data.Value.Count;
			ConfigId = itemData.ItemId;
			bool getRewardState = data.GetRewardState;
			PropSmallItemGrid parameters = new PropSmallItemGrid
			{
				Data = data,
				ItemConfigId = ConfigId,
				BottomText = ((count > 0) ? count.ToString() : ""),
				IsReceivedVisible = getRewardState
			};
			Apply(parameters);
		}
	}
}
