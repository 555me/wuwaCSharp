namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRemainScoreCanWinConditionT
{
	public EDartSkillConditionType Type { get; set; }

	public IRemainScoreCanWinConditionT()
	{
		Type = EDartSkillConditionType.RemainScoreGe;
	}
}
