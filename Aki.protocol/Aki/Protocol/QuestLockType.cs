using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum QuestLockType
{
	[OriginalName("QuestResource")]
	QuestResource,
	[OriginalName("QuestResourceShow")]
	QuestResourceShow,
	[OriginalName("QuestFocus")]
	QuestFocus
}
