namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IBlockFinishRouteResultT
{
	public EDartSkillResultType Type { get; set; }

	public int ZoneCount { get; set; }

	public IBlockFinishRouteResultT()
	{
		Type = EDartSkillResultType.NoBust;
		ZoneCount = 0;
	}
}
