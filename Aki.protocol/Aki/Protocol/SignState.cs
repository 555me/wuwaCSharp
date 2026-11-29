using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SignState
{
	[OriginalName("Lock")]
	Lock,
	[OriginalName("Unlock")]
	Unlock,
	[OriginalName("IsReceive")]
	IsReceive
}
