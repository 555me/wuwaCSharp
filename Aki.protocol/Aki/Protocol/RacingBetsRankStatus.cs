using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RacingBetsRankStatus
{
	[OriginalName("Rank")]
	Rank,
	[OriginalName("Top1")]
	Top1,
	[OriginalName("Top50")]
	Top50,
	[OriginalName("UnRank")]
	UnRank
}
