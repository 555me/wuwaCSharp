using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemReward;

public interface IRewardExploreTargetReached
{
	List<string> Target { get; set; }

	string DescriptionTextId { get; set; }

	bool IsReached { get; set; }
}
