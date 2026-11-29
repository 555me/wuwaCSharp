using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcRandomGroupT
{
	public int Weight { get; set; }

	public int NpcCount { get; set; }

	public List<IPasserbyNpcStandPosT> StandPositions { get; set; }

	public IPasserbyNpcRandomGroupT()
	{
		Weight = 0;
		NpcCount = 0;
		StandPositions = null;
	}
}
