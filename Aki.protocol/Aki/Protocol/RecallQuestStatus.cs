using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RecallQuestStatus
{
	[OriginalName("RecallQuestStatusInActive")]
	InActive,
	[OriginalName("RecallQuestStatusReady")]
	Ready,
	[OriginalName("RecallQuestStatusProgress")]
	Progress,
	[OriginalName("RecallQuestStatusFinish")]
	Finish,
	[OriginalName("RecallQuestStatusDelete")]
	Delete
}
