using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FailedNodeStatus
{
	[OriginalName("FNS_NotActive")]
	FnsNotActive,
	[OriginalName("FNS_Enter")]
	FnsEnter,
	[OriginalName("FNS_Action")]
	FnsAction
}
