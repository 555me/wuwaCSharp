using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum WorldEnterWay
{
	[OriginalName("LobbyJoin")]
	LobbyJoin,
	[OriginalName("QueryJoin")]
	QueryJoin
}
