using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum WanderingTrailsState
{
	[OriginalName("WanderingTrailsLocked")]
	WanderingTrailsLocked,
	[OriginalName("WanderingTrailsUnlocked")]
	WanderingTrailsUnlocked,
	[OriginalName("WanderingTrailsCompleted")]
	WanderingTrailsCompleted,
	[OriginalName("WanderingTrailsClosed")]
	WanderingTrailsClosed
}
