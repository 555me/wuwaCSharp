using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum DiceGameMatchUnitType
{
	[OriginalName("UnitPlayer")]
	UnitPlayer,
	[OriginalName("UnitDice")]
	UnitDice,
	[OriginalName("UnitBadge")]
	UnitBadge,
	[OriginalName("UnitWeather")]
	UnitWeather
}
