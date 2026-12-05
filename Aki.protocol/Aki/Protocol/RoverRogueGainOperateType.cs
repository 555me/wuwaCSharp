using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RoverRogueGainOperateType
{
	[OriginalName("RoverRogueBlessSelect")]
	RoverRogueBlessSelect,
	[OriginalName("RoverRogueRoleEnhanceSelect")]
	RoverRogueRoleEnhanceSelect,
	[OriginalName("RoverRogueBlessEnhanceSelect")]
	RoverRogueBlessEnhanceSelect,
	[OriginalName("RoverRogueBlessGroupSelect")]
	RoverRogueBlessGroupSelect
}
