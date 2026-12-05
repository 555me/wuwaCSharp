namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IBehindScoreGeConditionT
{
	public EDartSkillConditionType Type { get; set; }

	public int Score { get; set; }

	public IBehindScoreGeConditionT()
	{
		Type = EDartSkillConditionType.RemainScoreGe;
		Score = 0;
	}
}
