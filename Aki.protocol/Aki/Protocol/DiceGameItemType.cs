using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum DiceGameItemType
{
	[OriginalName("DiceGameItemDice")]
	DiceGameItemDice,
	[OriginalName("DiceGameItemCoreBadge")]
	DiceGameItemCoreBadge,
	[OriginalName("DiceGameItemBadge")]
	DiceGameItemBadge,
	[OriginalName("DiceGameItemWeather")]
	DiceGameItemWeather
}
