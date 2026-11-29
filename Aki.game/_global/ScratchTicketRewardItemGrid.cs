using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;

public class ScratchTicketRewardItemGrid : LoopScrollSmallItemGrid<TItem>
{
	private int ConfigId;

	protected override void OnRefresh(TItem data, bool isSelected, int gridIndex)
	{
		_Refresh(data);
	}

	private void _Refresh(TItem data)
	{
		InventoryDefine.IGetItemData itemData = data.ItemData;
		int count = data.Count;
		ConfigId = itemData.ItemId;
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = data,
			ItemConfigId = ConfigId,
			BottomText = count.ToString(),
			IsReceivedVisible = (count == 0)
		};
		Apply(parameters);
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	protected override void OnExtendToggleClicked()
	{
		ItemController.Instance.OpenItemTipsByItemId(ConfigId);
	}
}
