namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class INoBustResultT
{
	public EDartSkillResultType Type { get; set; }

	public int Probability { get; set; }

	public INoBustResultT()
	{
		Type = EDartSkillResultType.NoBust;
		Probability = 0;
	}
}
