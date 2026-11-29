using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FishingItemRotate
{
	[OriginalName("No")]
	No,
	[OriginalName("DirectionDown")]
	DirectionDown,
	[OriginalName("DirectionLeft")]
	DirectionLeft,
	[OriginalName("DirectionUp")]
	DirectionUp
}
