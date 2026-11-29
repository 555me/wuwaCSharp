using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IDartStrategyErrorT
{
	public int Probability { get; set; }

	public List<TDartboardZoneUnion> Zones { get; set; }

	public IDartStrategyErrorT()
	{
		Probability = 0;
		Zones = null;
	}
}
