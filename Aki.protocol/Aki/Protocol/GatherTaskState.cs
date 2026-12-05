using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum GatherTaskState
{
	[OriginalName("Lock")]
	Lock,
	[OriginalName("Running")]
	Running,
	[OriginalName("InComplete")]
	InComplete,
	[OriginalName("Done")]
	Done,
	[OriginalName("TakeReward")]
	TakeReward
}
