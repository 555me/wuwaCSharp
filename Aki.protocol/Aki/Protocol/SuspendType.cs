using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SuspendType
{
	[OriginalName("Occupation")]
	Occupation,
	[OriginalName("Online")]
	Online,
	[OriginalName("ScreenOccupation")]
	ScreenOccupation
}
