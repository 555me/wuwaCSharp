namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public enum IQuestScheduleType_Union : byte
{
	NONE,
	IQuestScheduleType,
	IQuestScheduleNone,
	IQuestScheduleEntityHP,
	IQuestScheduleScore,
	IQuestScheduleChildQuestCompleted,
	IQuestScheduleChildQuestCompletedCount,
	IQuestScheduleTowerChallengeTitle,
	IQuestScheduleRoleTowerChallengeTitle,
	IQuestScheduleBtTreeVar,
	IQuestScheduleMultiBtTreeVar,
	IQuestScheduleTimeLeft,
	IQuestScheduleMeetCondition,
	IQuestScheduleProgressValue,
	IQuestScheduleDistanceValue
}
