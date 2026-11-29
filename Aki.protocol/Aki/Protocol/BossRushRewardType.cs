using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum BossRushRewardType
{
	[OriginalName("Level")]
	Level,
	[OriginalName("Score")]
	Score
}
