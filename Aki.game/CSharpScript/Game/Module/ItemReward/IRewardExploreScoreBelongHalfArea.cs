using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemReward;

public interface IRewardExploreScoreBelongHalfArea
{
	List<IRewardExploreScoreBelongHalfAreaItem> ItemList { get; set; }

	int FullScore { get; set; }

	bool IfNewRecord { get; set; }
}
