using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FollowShooterInteractPointEventType
{
	[OriginalName("Arrived")]
	Arrived,
	[OriginalName("Leaved")]
	Leaved
}
