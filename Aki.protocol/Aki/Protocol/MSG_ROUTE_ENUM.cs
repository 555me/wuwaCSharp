using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum MSG_ROUTE_ENUM
{
	[OriginalName("RouteNone")]
	RouteNone,
	[OriginalName("Gateway")]
	Gateway,
	[OriginalName("GameServer")]
	GameServer
}
