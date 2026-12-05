using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IHitZoneTimesResultT
{
	public EDartSkillResultType Type { get; set; }

	public int HitTimes { get; set; }

	public List<TDartboardZoneUnion> Zones { get; set; }

	public IHitZoneTimesResultT()
	{
		Type = EDartSkillResultType.NoBust;
		HitTimes = 0;
		Zones = null;
	}
}
