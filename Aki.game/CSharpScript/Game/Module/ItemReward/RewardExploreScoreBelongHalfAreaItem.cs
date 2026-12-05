namespace CSharpScript.Game.Module.ItemReward;

public class RewardExploreScoreBelongHalfAreaItem : IRewardExploreScoreBelongHalfAreaItem
{
	public string Target { get; set; }

	public string DescriptionTextId { get; set; }

	public ETeamBelong Belong { get; set; }
}
