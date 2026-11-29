using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum DiceGameBadgeMarkType
{
	[OriginalName("DiceGameBadgeMarkAnger")]
	DiceGameBadgeMarkAnger,
	[OriginalName("DiceGameBadgeMarkTrial")]
	DiceGameBadgeMarkTrial,
	[OriginalName("DiceGameBadgeMarkDirectDamage")]
	DiceGameBadgeMarkDirectDamage
}
