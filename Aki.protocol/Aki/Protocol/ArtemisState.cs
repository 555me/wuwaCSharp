using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ArtemisState
{
	[OriginalName("ArtemisLocked")]
	ArtemisLocked,
	[OriginalName("ArtemisUnlock")]
	ArtemisUnlock,
	[OriginalName("ArtemisFixed")]
	ArtemisFixed,
	[OriginalName("ArtemisRewarded")]
	ArtemisRewarded
}
