public class DailyAdventureSmallGridItem : SmallItemGrid
{
	private int ConfigId;

	public void Refresh(IItemGridData data, bool isReceivableVisible, bool isLock)
	{
		TItem item = data.Item;
		int count = item.Count;
		ConfigId = item.ItemData.ItemId;
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = data,
			ItemConfigId = ConfigId,
			BottomText = ((count > 0) ? $"{count}" : ""),
			IsReceivedVisible = data.HasClaimed,
			IsReceivableVisible = isReceivableVisible,
			IsLockVisible = isLock
		};
		Apply(parameters);
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	protected override void OnExtendToggleClicked()
	{
	}
}
