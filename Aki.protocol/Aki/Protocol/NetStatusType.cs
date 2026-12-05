using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum NetStatusType
{
	[OriginalName("Wifi")]
	Wifi,
	[OriginalName("Stream")]
	Stream,
	[OriginalName("Wired")]
	Wired,
	[OriginalName("Other")]
	Other
}
