namespace CSharpScript.Game.Module.ItemReward;

public class ExploreLevelRewardInfo : RewardInfo, IExploreLevelRewardInfo, IRewardInfo
{
	public int CurrentExploreLevel { get; set; }

	public int TargetExploreLevel { get; set; }
}
