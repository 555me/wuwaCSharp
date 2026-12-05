public class MotorcycleDiyOutlookBoxItemData
{
	public EOutlookType OutlookType;

	public int ItemId;

	public int JumpIndex = -1;

	public MotorcycleDiyOutlookBoxItemData(EOutlookType outlookType, int itemId, int index)
	{
		OutlookType = outlookType;
		ItemId = itemId;
		JumpIndex = index;
	}
}
