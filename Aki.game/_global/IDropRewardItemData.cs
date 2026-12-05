public interface IDropRewardItemData : IUniversalSmallItemData<ERoleDevItemType>
{
	int ItemId { get; set; }

	int Count { get; set; }

	bool HaveFinish { get; set; }
}
