using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ConditionTaskState
{
	[OriginalName("ConditionTaskRunning")]
	ConditionTaskRunning,
	[OriginalName("ConditionTaskFinish")]
	ConditionTaskFinish,
	[OriginalName("ConditionTaskTaken")]
	ConditionTaskTaken
}
