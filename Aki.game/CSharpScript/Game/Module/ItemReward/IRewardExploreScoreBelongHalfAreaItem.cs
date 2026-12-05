namespace CSharpScript.Game.Module.ItemReward;

public interface IRewardExploreScoreBelongHalfAreaItem
{
	string Target { get; set; }

	string DescriptionTextId { get; set; }

	ETeamBelong Belong { get; set; }
}
