namespace CSharpScript.Game.Module.ItemReward;

public interface IExploreLevelRewardInfo : IRewardInfo
{
	int CurrentExploreLevel { get; set; }

	int TargetExploreLevel { get; set; }
}
