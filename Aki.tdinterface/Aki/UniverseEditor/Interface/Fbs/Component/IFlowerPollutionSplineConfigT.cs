using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFlowerPollutionSplineConfigT
{
	public List<int> SplineEntityIds { get; set; }

	public IFlowerPollutionSplineConfigT()
	{
		SplineEntityIds = null;
	}
}
