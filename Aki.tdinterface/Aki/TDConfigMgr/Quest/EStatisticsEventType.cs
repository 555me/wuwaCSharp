using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Quest;

[EnumExtensions]
public enum EStatisticsEventType
{
	Collect,
	UseSkill,
	UseSkillNew,
	PlayerTriggerMotion,
	Timer,
	MonsterPoint,
	MonsterRemainingHealth,
	MonsterHealthScore,
	PlayerHit,
	MechaTrackScore
}
