using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum BossRushBuffSelectionStatus
{
	[OriginalName("BuffEmpty")]
	BuffEmpty,
	[OriginalName("BuffSelected")]
	BuffSelected,
	[OriginalName("BuffLocked")]
	BuffLocked,
	[OriginalName("BuffInactive")]
	BuffInactive
}
