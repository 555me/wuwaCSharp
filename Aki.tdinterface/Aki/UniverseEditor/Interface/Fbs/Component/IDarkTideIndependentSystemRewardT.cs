using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDarkTideIndependentSystemRewardT
{
	public EIndependentSystemRewardType Type { get; set; }

	public int RewardId { get; set; }

	public List<int> RewardIdList { get; set; }

	public byte NullMask { get; set; }

	public IDarkTideIndependentSystemRewardT()
	{
		Type = EIndependentSystemRewardType.DarkTide;
		RewardId = 0;
		RewardIdList = null;
		NullMask = 0;
	}
}
