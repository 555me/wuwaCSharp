public interface IMaterialItemData : IUniversalSmallItemData<ERoleDevItemType>
{
	int ItemId { get; set; }

	int RequiredCount { get; set; }
}
