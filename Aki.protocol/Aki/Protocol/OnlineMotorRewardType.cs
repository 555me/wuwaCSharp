using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum OnlineMotorRewardType
{
	[OriginalName("LevelReward")]
	LevelReward,
	[OriginalName("GlobalReward")]
	GlobalReward
}
