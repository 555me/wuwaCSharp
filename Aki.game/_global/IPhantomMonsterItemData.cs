public interface IPhantomMonsterItemData : IUniversalSmallItemData<ERoleDevItemType>
{
	int MonsterId { get; set; }

	int QualityId { get; set; }

	int RoleId { get; set; }
}
