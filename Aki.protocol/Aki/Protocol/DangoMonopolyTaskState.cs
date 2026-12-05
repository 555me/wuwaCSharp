using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum DangoMonopolyTaskState
{
	[OriginalName("NotCompleted")]
	NotCompleted,
	[OriginalName("Completed")]
	Completed,
	[OriginalName("HasGet")]
	HasGet
}
