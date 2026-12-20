namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public enum TDartSkillCondition : byte
{
	NONE,
	IBehindScoreGeCondition,
	IBehindScoreLeCondition,
	IFirstRoundsCondition,
	IPlayerLastRoundScoreCondition,
	IPlayerRemainScoreCondition,
	IRemainScoreCanWinCondition,
	IRemainScoreGeCondition,
	IRemainScoreLeCondition,
	IRoundIndexCondition
}
