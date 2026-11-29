namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IHitPlayerLastZoneResultT
{
	public EDartSkillResultType Type { get; set; }

	public int HitTimes { get; set; }

	public IHitPlayerLastZoneResultT()
	{
		Type = EDartSkillResultType.NoBust;
		HitTimes = 0;
	}
}
