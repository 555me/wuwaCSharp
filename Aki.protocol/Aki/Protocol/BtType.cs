using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum BtType
{
	[OriginalName("BtTypeInvalid")]
	Invalid,
	[OriginalName("BtTypeQuest")]
	Quest,
	[OriginalName("BtTypeLevelPlay")]
	LevelPlay,
	[OriginalName("BtTypeInst")]
	Inst,
	[OriginalName("BtTypeInstDecision")]
	InstDecision,
	[OriginalName("BtTypeRecall")]
	Recall
}
