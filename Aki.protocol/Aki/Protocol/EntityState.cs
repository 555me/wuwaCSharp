using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum EntityState
{
	[OriginalName("Default")]
	Default,
	[OriginalName("Sleep")]
	Sleep,
	[OriginalName("Born")]
	Born,
	[OriginalName("Other")]
	Other
}
