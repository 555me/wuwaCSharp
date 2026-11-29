using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardExploreTargetReachedData : IRewardExploreTargetReached
{
	public List<string> Target { get; set; }

	public string DescriptionTextId { get; set; }

	public bool IsReached { get; set; }
}
