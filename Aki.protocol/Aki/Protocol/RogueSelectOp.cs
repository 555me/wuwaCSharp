using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RogueSelectOp
{
	[OriginalName("NormalSelect")]
	NormalSelect = 0,
	[OriginalName("Refresh")]
	Refresh = -1,
	[OriginalName("GiveUp")]
	GiveUp = -2
}
