public class RewardGridItem : SmallItemGrid
{
	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	public void RefreshByData(IItemData data)
	{
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = data,
			ItemConfigId = data.ItemId,
			BottomText = data.Count.ToString(),
			IsReceivedVisible = false
		};
		Apply(parameters);
	}
}
