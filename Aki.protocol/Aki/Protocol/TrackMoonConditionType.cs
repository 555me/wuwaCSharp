using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum TrackMoonConditionType
{
	[OriginalName("TrackMoonEntrust")]
	TrackMoonEntrust,
	[OriginalName("TrackMoonRole")]
	TrackMoonRole,
	[OriginalName("TrackMoonBuild")]
	TrackMoonBuild
}
