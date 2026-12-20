using Google.Protobuf.Reflection;

namespace Aki.Protocol.Summon;

public enum ESummonType
{
	[OriginalName("ESummonTypeDefault")]
	Default,
	[OriginalName("ESummonTypeConcomitantVision")]
	ConcomitantVision,
	[OriginalName("ESummonTypeConcomitantCustom")]
	ConcomitantCustom,
	[OriginalName("ESummonTypeConcomitantPhantomRole")]
	ConcomitantPhantomRole,
	[OriginalName("ESummonTypeConcomitantWeakVision")]
	ConcomitantWeakVision,
	[OriginalName("ESummonTypeConcomitantMotorcycle")]
	ConcomitantMotorcycle,
	[OriginalName("ESummonTypeConcomitantSkillAvatar")]
	ConcomitantSkillAvatar,
	[OriginalName("ESummonTypeConcomitantClone")]
	ConcomitantClone
}
