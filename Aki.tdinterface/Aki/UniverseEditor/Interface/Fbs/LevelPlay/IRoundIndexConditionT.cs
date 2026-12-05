namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRoundIndexConditionT
{
	public EDartSkillConditionType Type { get; set; }

	public int Round { get; set; }

	public IRoundIndexConditionT()
	{
		Type = EDartSkillConditionType.RemainScoreGe;
		Round = 0;
	}
}
