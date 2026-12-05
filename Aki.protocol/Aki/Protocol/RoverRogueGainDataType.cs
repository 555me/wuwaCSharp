using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RoverRogueGainDataType
{
	[OriginalName("RoverRogueGainUnknown")]
	RoverRogueGainUnknown,
	[OriginalName("RoverRogueGainBless")]
	RoverRogueGainBless,
	[OriginalName("RoverRogueGainRoleEnhance")]
	RoverRogueGainRoleEnhance,
	[OriginalName("RoverRogueGainLootItem")]
	RoverRogueGainLootItem,
	[OriginalName("RoverRogueGainItem")]
	RoverRogueGainItem
}
