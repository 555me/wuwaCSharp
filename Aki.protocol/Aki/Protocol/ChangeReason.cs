using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ChangeReason
{
	[OriginalName("None")]
	None,
	[OriginalName("QuestFix")]
	QuestFix,
	[OriginalName("QuestFinish")]
	QuestFinish,
	[OriginalName("ActionFinish")]
	ActionFinish,
	[OriginalName("ActionRevert")]
	ActionRevert,
	[OriginalName("ConditionFinish")]
	ConditionFinish,
	[OriginalName("Gm")]
	Gm,
	[OriginalName("SpeakerChange")]
	SpeakerChange
}
