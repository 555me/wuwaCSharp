using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SubInsSettleRewardType
{
	[OriginalName("FloroRanchSkill")]
	FloroRanchSkill,
	[OriginalName("FloroRanchCard")]
	FloroRanchCard,
	[OriginalName("FloroRanchToy")]
	FloroRanchToy
}
