using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FishingTime
{
	[OriginalName("All")]
	All,
	[OriginalName("Day")]
	Day,
	[OriginalName("Night")]
	Night
}
