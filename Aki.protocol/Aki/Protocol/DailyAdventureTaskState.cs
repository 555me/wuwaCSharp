using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum DailyAdventureTaskState
{
	[OriginalName("DailyAdventureTaskRunning")]
	DailyAdventureTaskRunning,
	[OriginalName("DailyAdventureTaskFinish")]
	DailyAdventureTaskFinish,
	[OriginalName("DailyAdventureTaskTaken")]
	DailyAdventureTaskTaken
}
