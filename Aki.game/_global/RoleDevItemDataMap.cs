public class RoleDevItemDataMap : IRoleDevItemDataMap
{
	public IMaterialItemData Material { get; set; }

	public IDropRewardItemData Reward { get; set; }

	public IPhantomMonsterItemData Monster { get; set; }
}
