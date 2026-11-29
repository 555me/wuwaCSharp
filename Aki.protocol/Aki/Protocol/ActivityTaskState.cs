using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ActivityTaskState
{
	[OriginalName("ActivityTaskRunning")]
	ActivityTaskRunning,
	[OriginalName("ActivityTaskFinish")]
	ActivityTaskFinish,
	[OriginalName("ActivityTaskTaken")]
	ActivityTaskTaken
}
