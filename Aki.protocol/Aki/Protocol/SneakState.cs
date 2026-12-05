using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SneakState
{
	[OriginalName("Open")]
	Open,
	[OriginalName("Close")]
	Close
}
