using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FriendApplyOperator
{
	[OriginalName("Approve")]
	Approve,
	[OriginalName("Reject")]
	Reject
}
