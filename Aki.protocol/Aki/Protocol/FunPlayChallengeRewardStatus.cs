using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FunPlayChallengeRewardStatus
{
	[OriginalName("FunPlayCanNoReward")]
	FunPlayCanNoReward,
	[OriginalName("FunPlayCanReward")]
	FunPlayCanReward,
	[OriginalName("FunPlayRewarded")]
	FunPlayRewarded
}
