using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum GiantEcoNetStatus
{
	[OriginalName("Lock")]
	Lock,
	[OriginalName("Noraml")]
	Noraml,
	[OriginalName("MaxLevel")]
	MaxLevel,
	[OriginalName("MaxStableValue")]
	MaxStableValue
}
