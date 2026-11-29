using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum DiceGameMatchActionOwnerType
{
	[OriginalName("DiceGamePlayer")]
	DiceGamePlayer,
	[OriginalName("DiceGameNPC")]
	DiceGameNpc,
	[OriginalName("DiceGameWeather")]
	DiceGameWeather
}
