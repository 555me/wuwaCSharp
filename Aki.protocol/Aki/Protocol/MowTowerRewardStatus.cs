using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum MowTowerRewardStatus
{
	[OriginalName("CanNoReward")]
	CanNoReward,
	[OriginalName("CanReward")]
	CanReward,
	[OriginalName("Rewarded")]
	Rewarded
}
