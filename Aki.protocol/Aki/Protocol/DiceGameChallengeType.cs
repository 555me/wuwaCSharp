using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum DiceGameChallengeType
{
	[OriginalName("DiceGameEasy")]
	DiceGameEasy,
	[OriginalName("DiceGameHard")]
	DiceGameHard,
	[OriginalName("DiceGameFree")]
	DiceGameFree
}
