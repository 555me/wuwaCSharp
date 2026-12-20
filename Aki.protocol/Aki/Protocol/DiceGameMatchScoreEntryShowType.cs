using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum DiceGameMatchScoreEntryShowType
{
	[OriginalName("ScoreEntryShowTypeReal")]
	ScoreEntryShowTypeReal,
	[OriginalName("ScoreEntryShowTypePerView")]
	ScoreEntryShowTypePerView
}
