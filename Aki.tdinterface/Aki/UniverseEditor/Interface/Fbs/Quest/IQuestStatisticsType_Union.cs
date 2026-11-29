namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public enum IQuestStatisticsType_Union : byte
{
	NONE,
	IQuestStatisticsType,
	IQuestStatisticsCollect,
	IQuestStatisticsUseSkill,
	IQuestStatisticsUseSkillNew,
	IQuestStatisticsPlayerTriggerMotion,
	IQuestStaticTimer,
	IQuestMonsterPoint,
	IQuestMonsterRemainingHealth,
	IQuestMonsterHealthScore,
	IQuestPlayerHitStatistics,
	IQuestMechaTrackScore
}
