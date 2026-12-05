using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ELevelPlaySportMode
{
	[OriginalName("None")]
	None,
	[OriginalName("Ski")]
	Ski,
	[OriginalName("WingSuitFly")]
	WingSuitFly,
	[OriginalName("RailSlide")]
	RailSlide
}
