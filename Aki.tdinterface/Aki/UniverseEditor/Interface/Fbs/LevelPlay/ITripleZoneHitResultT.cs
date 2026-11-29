using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ITripleZoneHitResultT
{
	public EDartSkillResultType Type { get; set; }

	public int Probability { get; set; }

	public List<TDartboardZoneUnion> Zones { get; set; }

	public ITripleZoneHitResultT()
	{
		Type = EDartSkillResultType.NoBust;
		Probability = 0;
		Zones = null;
	}
}
