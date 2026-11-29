using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum TimeHandleType
{
	[OriginalName("Lock")]
	Lock,
	[OriginalName("Unlock")]
	Unlock
}
