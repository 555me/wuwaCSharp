using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum PhantomBatchOper
{
	[OriginalName("Lock")]
	Lock,
	[OriginalName("Disuse")]
	Disuse,
	[OriginalName("Reset")]
	Reset
}
