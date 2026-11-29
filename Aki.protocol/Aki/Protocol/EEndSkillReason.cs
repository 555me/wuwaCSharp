using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum EEndSkillReason
{
	[OriginalName("EEndSkillReason_Default")]
	Default,
	[OriginalName("EEndSkillReason_BeginOtherSkill")]
	BeginOtherSkill,
	[OriginalName("EEndSkillReason_BeHit")]
	BeHit,
	[OriginalName("EEndSkillReason_BeCounter")]
	BeCounter
}
