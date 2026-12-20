using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ExploreSkillActionGroupType
{
	[OriginalName("ExploreSkillActionGroupTypeCustom")]
	Custom,
	[OriginalName("ExploreSkillActionGroupTypeMonsterSummonInteractPoint")]
	MonsterSummonInteractPoint,
	[OriginalName("ExploreSkillActionGroupTypeEavesdrop")]
	Eavesdrop,
	[OriginalName("ExploreSkillActionGroupTypeGraffitiPuzzle")]
	GraffitiPuzzle
}
