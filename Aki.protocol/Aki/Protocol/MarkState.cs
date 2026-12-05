using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum MarkState
{
	[OriginalName("MarkNormal")]
	MarkNormal,
	[OriginalName("MarkDisable")]
	MarkDisable,
	[OriginalName("MarkComplete")]
	MarkComplete
}
