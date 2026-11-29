using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum GridDataUpdateReason
{
	[OriginalName("GridUpdate")]
	GridUpdate = 0,
	[OriginalName("ByMoveOp")]
	ByMoveOp = 1,
	[OriginalName("Teleport")]
	Teleport = 2,
	[OriginalName("LightBlockByLocation")]
	LightBlockByLocation = 4
}
