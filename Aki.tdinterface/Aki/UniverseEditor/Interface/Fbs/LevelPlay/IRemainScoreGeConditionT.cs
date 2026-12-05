namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRemainScoreGeConditionT
{
	public EDartSkillConditionType Type { get; set; }

	public int Score { get; set; }

	public IRemainScoreGeConditionT()
	{
		Type = EDartSkillConditionType.RemainScoreGe;
		Score = 0;
	}
}
