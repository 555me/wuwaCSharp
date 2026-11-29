using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SuccessNodeStatus
{
	[OriginalName("SNS_NotActive")]
	SnsNotActive,
	[OriginalName("SNS_Enter")]
	SnsEnter,
	[OriginalName("SNS_Action")]
	SnsAction
}
