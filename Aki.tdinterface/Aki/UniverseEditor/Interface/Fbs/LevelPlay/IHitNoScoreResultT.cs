namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IHitNoScoreResultT
{
	public EDartSkillResultType Type { get; set; }

	public IHitNoScoreResultT()
	{
		Type = EDartSkillResultType.NoBust;
	}
}
