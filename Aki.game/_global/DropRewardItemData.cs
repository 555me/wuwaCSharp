public class DropRewardItemData : IDropRewardItemData, IUniversalSmallItemData<ERoleDevItemType>
{
	public ERoleDevItemType Type { get; set; }

	public int ItemId { get; set; }

	public int Count { get; set; }

	public bool HaveFinish { get; set; }
}
