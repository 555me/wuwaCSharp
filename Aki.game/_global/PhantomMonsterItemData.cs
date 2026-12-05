public class PhantomMonsterItemData : IPhantomMonsterItemData, IUniversalSmallItemData<ERoleDevItemType>
{
	public ERoleDevItemType Type { get; set; }

	public int MonsterId { get; set; }

	public int QualityId { get; set; }

	public int RoleId { get; set; }
}
