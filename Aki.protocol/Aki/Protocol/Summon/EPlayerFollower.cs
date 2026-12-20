using Google.Protobuf.Reflection;

namespace Aki.Protocol.Summon;

public enum EPlayerFollower
{
	[OriginalName("EPlayerFollowerDefault")]
	Default,
	[OriginalName("EPlayerFollowerExploreSkill")]
	ExploreSkill,
	[OriginalName("EPlayerFollowerAuxiliary")]
	Auxiliary,
	[OriginalName("EPlayerFollowerSpecialItem")]
	SpecialItem,
	[OriginalName("EPlayerFollowerMotor")]
	Motor,
	[OriginalName("EPlayerFollowerMecha")]
	Mecha,
	[OriginalName("EPlayerFollowerMax")]
	Max
}
