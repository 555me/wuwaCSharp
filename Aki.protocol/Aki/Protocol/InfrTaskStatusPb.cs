using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum InfrTaskStatusPb
{
	[OriginalName("InfrTaskRunning")]
	InfrTaskRunning,
	[OriginalName("InfrTaskFinish")]
	InfrTaskFinish,
	[OriginalName("InfrTaskTaken")]
	InfrTaskTaken
}
