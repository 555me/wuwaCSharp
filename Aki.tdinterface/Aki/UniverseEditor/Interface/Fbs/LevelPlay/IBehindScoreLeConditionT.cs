namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IBehindScoreLeConditionT
{
	public EDartSkillConditionType Type { get; set; }

	public int Score { get; set; }

	public IBehindScoreLeConditionT()
	{
		Type = EDartSkillConditionType.RemainScoreGe;
		Score = 0;
	}
}
