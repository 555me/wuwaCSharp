using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum EntranceState
{
	[OriginalName("NotUnlock")]
	NotUnlock,
	[OriginalName("Unlockable")]
	Unlockable,
	[OriginalName("Unlocked")]
	Unlocked,
	[OriginalName("Closed")]
	Closed
}
