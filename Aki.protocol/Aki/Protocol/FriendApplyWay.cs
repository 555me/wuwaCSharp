using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FriendApplyWay
{
	[OriginalName("Search")]
	Search,
	[OriginalName("RecentlyTeam")]
	RecentlyTeam
}
