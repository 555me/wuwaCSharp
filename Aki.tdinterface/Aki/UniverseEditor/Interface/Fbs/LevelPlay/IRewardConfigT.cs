using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRewardConfigT
{
	public List<int> RewardNodeIds { get; set; }

	public List<int> TreasureBoxIds { get; set; }

	public List<int> CompleteRewardIds { get; set; }

	public byte NullMask { get; set; }

	public IRewardConfigT()
	{
		RewardNodeIds = null;
		TreasureBoxIds = null;
		CompleteRewardIds = null;
		NullMask = 0;
	}
}
