using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFlowerPollutionPointLightConfigT
{
	public List<int> PointLightEntityIds { get; set; }

	public List<IPointLightOperationsT> PointLightConfig { get; set; }

	public IFlowerPollutionPointLightConfigT()
	{
		PointLightEntityIds = null;
		PointLightConfig = null;
	}
}
