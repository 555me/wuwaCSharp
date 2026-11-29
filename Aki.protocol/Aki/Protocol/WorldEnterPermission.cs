using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum WorldEnterPermission
{
	[OriginalName("ConfirmJoin")]
	ConfirmJoin,
	[OriginalName("DirectJoin")]
	DirectJoin,
	[OriginalName("ForbidJoin")]
	ForbidJoin,
	[OriginalName("OnlyFriendJoin")]
	OnlyFriendJoin
}
