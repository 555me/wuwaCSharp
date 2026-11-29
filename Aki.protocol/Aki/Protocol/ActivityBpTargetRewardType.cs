using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ActivityBpTargetRewardType
{
	[OriginalName("ActivityBpPaid")]
	ActivityBpPaid,
	[OriginalName("ActivityBpLimit")]
	ActivityBpLimit
}
