using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RoleTowerRankType
{
	[OriginalName("RoleTowerRankTypeFriend")]
	Friend,
	[OriginalName("RoleTowerRankTypeServer")]
	Server
}
