using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FoundationLeaveReason
{
	[OriginalName("FoundationLeaveReasonNone")]
	None,
	[OriginalName("FoundationLeaveReasonManual")]
	Manual,
	[OriginalName("FoundationLeaveReasonAutoDischarge")]
	AutoDischarge
}
