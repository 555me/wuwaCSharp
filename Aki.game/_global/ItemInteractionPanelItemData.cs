public class ItemInteractionPanelItemData
{
	public readonly int ItemConfigId;

	private int CurrentCount;

	private readonly int ItemCount;

	private readonly int QualityId;

	public int NeedCount;

	public bool IsSelected;

	public ItemInteractionPanelItemData(IItemInteractionPanelItemInfo itemInfo, int quality)
	{
		ItemConfigId = itemInfo.ItemConfigId;
		CurrentCount = itemInfo.CurrentCount;
		int? needCount = itemInfo.NeedCount;
		if (needCount.HasValue)
		{
			NeedCount = needCount.Value;
		}
		QualityId = quality;
		ItemCount = InventoryModel.Instance.GetItemCountByConfigId(ItemConfigId);
	}

	public void SetCurrentCount(int count)
	{
		CurrentCount = count;
	}

	public int GetCurrentCount()
	{
		return CurrentCount;
	}

	public int GetItemCount()
	{
		return ItemCount;
	}

	public bool IsEnable()
	{
		return ItemCount >= NeedCount;
	}

	public int GetQualityId()
	{
		return QualityId;
	}
}
