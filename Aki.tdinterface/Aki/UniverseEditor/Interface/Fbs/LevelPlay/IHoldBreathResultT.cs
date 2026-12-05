namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IHoldBreathResultT
{
	public EDartSkillResultType Type { get; set; }

	public int Probability { get; set; }

	public int SpeedReducePercent { get; set; }

	public IHoldBreathResultT()
	{
		Type = EDartSkillResultType.NoBust;
		Probability = 0;
		SpeedReducePercent = 0;
	}
}
