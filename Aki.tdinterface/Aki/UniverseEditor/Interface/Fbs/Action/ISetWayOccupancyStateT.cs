using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetWayOccupancyStateT
{
	public bool Occupy { get; set; }

	public List<int> TargetWay { get; set; }

	public ISetWayOccupancyStateT()
	{
		Occupy = false;
		TargetWay = null;
	}
}
