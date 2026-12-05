using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ENetPingState
{
	[OriginalName("UNKNOWN")]
	Unknown,
	[OriginalName("GREAT")]
	Great,
	[OriginalName("GOOD")]
	Good,
	[OriginalName("POOR")]
	Poor,
	[OriginalName("MAX")]
	Max
}
