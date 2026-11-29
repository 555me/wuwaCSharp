using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum TeamType
{
	[OriginalName("WorldTeam")]
	WorldTeam,
	[OriginalName("MatchTeam")]
	MatchTeam
}
