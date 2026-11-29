using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FollowShooterInteractPointCtxType
{
	[OriginalName("Arrived")]
	Arrived,
	[OriginalName("Leaved")]
	Leaved
}
