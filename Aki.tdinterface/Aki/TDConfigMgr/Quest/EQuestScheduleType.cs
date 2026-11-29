using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Quest;

[EnumExtensions]
public enum EQuestScheduleType
{
	None,
	ChildQuestCompleted,
	EntityHP,
	Score,
	ChildQuestCompletedCount,
	TowerChallengeTitle,
	RoleTowerChallengeTitle,
	Var,
	MultiVar,
	TimeLeft,
	Condition,
	ProgressValue,
	DistanceValue
}
