using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RogueResOpType
{
	[OriginalName("Unkonw")]
	Unkonw = 0,
	[OriginalName("Move")]
	Move = 1,
	[OriginalName("GridEvent")]
	GridEvent = 2,
	[OriginalName("SelectView")]
	SelectView = 3,
	[OriginalName("ShowView")]
	ShowView = 4,
	[OriginalName("RogueGotoLevelPlay")]
	RogueGotoLevelPlay = 5,
	[OriginalName("RollBuffBondLinkId")]
	RollBuffBondLinkId = 6,
	[OriginalName("FallbackView")]
	FallbackView = 9,
	[OriginalName("LightBlockByLocationEffect")]
	LightBlockByLocationEffect = 10,
	[OriginalName("MapTeleportByLocationEffect")]
	MapTeleportByLocationEffect = 11,
	[OriginalName("ChangeEventByPos")]
	ChangeEventByPos = 12
}
