using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum AnimalCollectStateType
{
	[OriginalName("SlotCollected")]
	SlotCollected,
	[OriginalName("SlotRefreshed")]
	SlotRefreshed
}
