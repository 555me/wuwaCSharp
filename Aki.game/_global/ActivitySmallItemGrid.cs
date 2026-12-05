using CSharpScript.Game.Module.Item;

public class ActivitySmallItemGrid : LoopScrollSmallItemGrid<IItemGridData>
{
	private int ConfigId;

	protected override void OnRefresh(IItemGridData data, bool isSelected, int gridIndex)
	{
		Refresh(data);
	}

	public void Refresh(IItemGridData data)
	{
		TItem item = data.Item;
		int count = item.Count;
		ConfigId = item.ItemData.ItemId;
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = data,
			ItemConfigId = ConfigId,
			BottomText = ((count > 0) ? $"{count}" : ""),
			IsReceivedVisible = data.HasClaimed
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
