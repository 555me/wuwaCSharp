using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum DiceGameDiceShowClearType
{
	[OriginalName("DiceGameOnce")]
	DiceGameOnce,
	[OriginalName("DiceGameOnSide")]
	DiceGameOnSide,
	[OriginalName("DiceGameTurnRound")]
	DiceGameTurnRound
}
