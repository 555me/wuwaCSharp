using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RoverRogueRoleTypeDefine
{
	[OriginalName("RoverRogueRoleLight")]
	RoverRogueRoleLight,
	[OriginalName("RoverRogueRoleDark")]
	RoverRogueRoleDark,
	[OriginalName("RoverRogueRoleCommon")]
	RoverRogueRoleCommon,
	[OriginalName("RoverRogueRoleChaos")]
	RoverRogueRoleChaos
}
