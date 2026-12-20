using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum DiceGameMatchDirectDamageShowType
{
	[OriginalName("Common")]
	Common,
	[OriginalName("DiceDirectDamage")]
	DiceDirectDamage,
	[OriginalName("CoreBadgeDirectDamage")]
	CoreBadgeDirectDamage
}
