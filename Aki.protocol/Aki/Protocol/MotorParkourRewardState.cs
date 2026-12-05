using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum MotorParkourRewardState
{
	[OriginalName("MotorParkourRewardLocked")]
	MotorParkourRewardLocked,
	[OriginalName("MotorParkourRewardAvailable")]
	MotorParkourRewardAvailable,
	[OriginalName("MotorParkourRewardRewarded")]
	MotorParkourRewardRewarded
}
