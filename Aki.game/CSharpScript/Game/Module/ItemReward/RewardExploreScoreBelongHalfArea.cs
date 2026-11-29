using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardExploreScoreBelongHalfArea : IRewardExploreScoreBelongHalfArea
{
	public List<IRewardExploreScoreBelongHalfAreaItem> ItemList { get; set; }

	public int FullScore { get; set; }

	public bool IfNewRecord { get; set; }
}
