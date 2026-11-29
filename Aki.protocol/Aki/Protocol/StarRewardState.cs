using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum StarRewardState
{
	[OriginalName("RiskHarvestCanNoReward")]
	RiskHarvestCanNoReward,
	[OriginalName("RiskHarvestCanReward")]
	RiskHarvestCanReward,
	[OriginalName("RiskHarvestRewarded")]
	RiskHarvestRewarded
}
