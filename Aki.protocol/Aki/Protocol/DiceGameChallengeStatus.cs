using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum DiceGameChallengeStatus
{
	[OriginalName("DiceGameNoFight")]
	DiceGameNoFight,
	[OriginalName("DiceGameWin")]
	DiceGameWin,
	[OriginalName("DiceGameUnlock")]
	DiceGameUnlock
}
