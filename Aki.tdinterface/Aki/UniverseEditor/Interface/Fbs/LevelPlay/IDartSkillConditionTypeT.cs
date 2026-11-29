namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IDartSkillConditionTypeT
{
	public EDartSkillConditionType Type { get; set; }

	public IDartSkillConditionTypeT()
	{
		Type = EDartSkillConditionType.RemainScoreGe;
	}
}
