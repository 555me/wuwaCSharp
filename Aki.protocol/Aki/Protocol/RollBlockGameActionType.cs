using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RollBlockGameActionType
{
	[OriginalName("RbMidWayExit")]
	RbMidWayExit,
	[OriginalName("RbPass")]
	RbPass,
	[OriginalName("RbEnter")]
	RbEnter
}
