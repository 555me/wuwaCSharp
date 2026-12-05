public class MaterialItemData : IMaterialItemData, IUniversalSmallItemData<ERoleDevItemType>
{
	public ERoleDevItemType Type { get; set; }

	public int ItemId { get; set; }

	public int RequiredCount { get; set; }
}
