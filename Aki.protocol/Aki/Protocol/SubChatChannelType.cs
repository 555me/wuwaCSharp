using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SubChatChannelType
{
	[OriginalName("WorldTeam")]
	WorldTeam,
	[OriginalName("MatchTeam")]
	MatchTeam
}
