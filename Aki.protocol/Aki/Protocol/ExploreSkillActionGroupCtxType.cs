using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ExploreSkillActionGroupCtxType
{
	[OriginalName("ExploreSkillActionGroupCtxTypeCustom")]
	Custom,
	[OriginalName("ExploreSkillActionGroupCtxTypeMonsterSummonInteractPoint")]
	MonsterSummonInteractPoint,
	[OriginalName("ExploreSkillActionGroupCtxTypeEavesdrop")]
	Eavesdrop,
	[OriginalName("ExploreSkillActionGroupCtxTypeGraffitiPuzzle")]
	GraffitiPuzzle
}
