using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RegressBonusRewardType
{
	[OriginalName("Free")]
	Free,
	[OriginalName("Pay")]
	Pay,
	[OriginalName("Both")]
	Both
}
