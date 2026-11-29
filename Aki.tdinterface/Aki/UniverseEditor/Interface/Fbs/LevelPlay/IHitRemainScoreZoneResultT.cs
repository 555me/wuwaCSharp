namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IHitRemainScoreZoneResultT
{
	public EDartSkillResultType Type { get; set; }

	public int Probability { get; set; }

	public IHitRemainScoreZoneResultT()
	{
		Type = EDartSkillResultType.NoBust;
		Probability = 0;
	}
}
