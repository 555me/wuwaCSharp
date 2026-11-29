namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRemainScoreLeConditionT
{
	public EDartSkillConditionType Type { get; set; }

	public int Score { get; set; }

	public IRemainScoreLeConditionT()
	{
		Type = EDartSkillConditionType.RemainScoreGe;
		Score = 0;
	}
}
