public class WheelTowerBurnRoleTagDataItem
{
	public int[]? InitSelectedTagList;

	public ESkillBranchCacheType GamePlayType = ESkillBranchCacheType.BossPiling;

	public static WheelTowerBurnRoleTagDataItem Phrase(int[] initSelectedTagList, ESkillBranchCacheType gameplayType)
	{
		return new WheelTowerBurnRoleTagDataItem
		{
			InitSelectedTagList = initSelectedTagList,
			GamePlayType = gameplayType
		};
	}
}
