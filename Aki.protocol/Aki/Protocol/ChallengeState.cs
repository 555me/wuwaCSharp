using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ChallengeState
{
	[OriginalName("Running")]
	Running,
	[OriginalName("WaitTakeReward")]
	WaitTakeReward,
	[OriginalName("Finish")]
	Finish
}
