namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public enum IDartSkillConditionType_Union : byte
{
	NONE,
	IDartSkillConditionType,
	IRemainScoreGeCondition,
	IRemainScoreLeCondition,
	IBehindScoreGeCondition,
	IBehindScoreLeCondition,
	IRemainScoreCanWinCondition,
	IRoundIndexCondition,
	IFirstRoundsCondition,
	IPlayerRemainScoreCondition,
	IPlayerLastRoundScoreCondition
}
