using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum NodeStatus
{
	[OriginalName("NotActive")]
	NotActive,
	[OriginalName("BeforeActivate")]
	BeforeActivate,
	[OriginalName("Activated")]
	Activated,
	[OriginalName("Completing")]
	Completing,
	[OriginalName("CompletedSuccess")]
	CompletedSuccess,
	[OriginalName("CompletedFailed")]
	CompletedFailed,
	[OriginalName("Suspend")]
	Suspend,
	[OriginalName("Destroy")]
	Destroy
}
