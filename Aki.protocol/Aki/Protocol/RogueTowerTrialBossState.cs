using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RogueTowerTrialBossState
{
	[OriginalName("IsLock")]
	IsLock,
	[OriginalName("Selectable")]
	Selectable,
	[OriginalName("Completed")]
	Completed
}
