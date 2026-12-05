using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemReward;

public class ReachTargetData
{
	public List<IRewardExploreTargetReached>? TargetReached;

	public int FullScore;

	public bool IfNewRecord;

	public string RecordTextId = "";
}
