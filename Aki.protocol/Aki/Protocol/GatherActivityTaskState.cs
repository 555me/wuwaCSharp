using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum GatherActivityTaskState
{
	[OriginalName("GatherLock")]
	GatherLock,
	[OriginalName("GatherRunning")]
	GatherRunning,
	[OriginalName("GatherInComplete")]
	GatherInComplete,
	[OriginalName("GatherDone")]
	GatherDone,
	[OriginalName("GatherTakeReward")]
	GatherTakeReward
}
