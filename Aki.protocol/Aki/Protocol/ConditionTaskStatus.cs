using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ConditionTaskStatus
{
	[OriginalName("Undone")]
	Undone,
	[OriginalName("TaskFinish")]
	TaskFinish,
	[OriginalName("Received")]
	Received
}
