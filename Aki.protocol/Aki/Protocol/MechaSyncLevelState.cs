using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum MechaSyncLevelState
{
	[OriginalName("MechaSyncLevelLocked")]
	MechaSyncLevelLocked,
	[OriginalName("MechaSyncLevelUnlocked")]
	MechaSyncLevelUnlocked,
	[OriginalName("MechaSyncLevelPassed")]
	MechaSyncLevelPassed
}
