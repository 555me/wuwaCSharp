using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum CircumFluenceRewardType
{
	[OriginalName("TaskReward")]
	TaskReward = 0,
	[OriginalName("SignReward")]
	SignReward = 2,
	[OriginalName("ScoreReward")]
	ScoreReward = 3
}
