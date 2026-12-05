namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IFirstRoundsConditionT
{
	public EDartSkillConditionType Type { get; set; }

	public int Round { get; set; }

	public IFirstRoundsConditionT()
	{
		Type = EDartSkillConditionType.RemainScoreGe;
		Round = 0;
	}
}
