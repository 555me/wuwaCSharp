using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum TrackMoonTargetState
{
	[OriginalName("TrackMoonTargetRunning")]
	TrackMoonTargetRunning,
	[OriginalName("TrackMoonTargetFinish")]
	TrackMoonTargetFinish,
	[OriginalName("TrackMoonTargetTaken")]
	TrackMoonTargetTaken
}
