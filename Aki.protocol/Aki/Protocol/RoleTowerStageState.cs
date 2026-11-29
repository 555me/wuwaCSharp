using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RoleTowerStageState
{
	[OriginalName("RoleTowerStageStateNotPass")]
	NotPass,
	[OriginalName("RoleTowerStageStateCurrent")]
	Current,
	[OriginalName("RoleTowerStageStatePassed")]
	Passed,
	[OriginalName("RoleTowerStageStateLocked")]
	Locked
}
