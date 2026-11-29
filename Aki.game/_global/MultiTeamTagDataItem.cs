public class MultiTeamTagDataItem
{
	public int[] InitSelectedTagList;

	public ESkillBranchCacheType GamePlayType = ESkillBranchCacheType.BossPiling;

	public static MultiTeamTagDataItem Phrase(int[] initSelectedTagList, ESkillBranchCacheType gameplayType)
	{
		return new MultiTeamTagDataItem
		{
			InitSelectedTagList = initSelectedTagList,
			GamePlayType = gameplayType
		};
	}
}
