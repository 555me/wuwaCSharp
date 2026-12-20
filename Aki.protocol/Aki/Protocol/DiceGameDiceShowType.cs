using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum DiceGameDiceShowType
{
	[OriginalName("DiceShowTypeDirectDamage")]
	DiceShowTypeDirectDamage,
	[OriginalName("DiceShowTypeAnger")]
	DiceShowTypeAnger,
	[OriginalName("DiceShowTypeCopy")]
	DiceShowTypeCopy,
	[OriginalName("DiceShowTypeSuit")]
	DiceShowTypeSuit,
	[OriginalName("DiceShowTypeUniversal")]
	DiceShowTypeUniversal,
	[OriginalName("DiceShowTypeCanSingle")]
	DiceShowTypeCanSingle,
	[OriginalName("DiceShowTypeTrial")]
	DiceShowTypeTrial,
	[OriginalName("DiceShowTypeDebuff")]
	DiceShowTypeDebuff,
	[OriginalName("DiceTargetPointDirectDamage")]
	DiceTargetPointDirectDamage,
	[OriginalName("DiceShowTypebuff")]
	DiceShowTypebuff
}
