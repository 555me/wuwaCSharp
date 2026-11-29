using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum BossRushRewardClaimStatus
{
	[OriginalName("Incomplete")]
	Incomplete,
	[OriginalName("Claimable")]
	Claimable,
	[OriginalName("Claimed")]
	Claimed
}
