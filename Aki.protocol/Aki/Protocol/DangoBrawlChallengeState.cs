using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum DangoBrawlChallengeState
{
	[OriginalName("Locked")]
	Locked,
	[OriginalName("Unlocked")]
	Unlocked,
	[OriginalName("Passed")]
	Passed
}
