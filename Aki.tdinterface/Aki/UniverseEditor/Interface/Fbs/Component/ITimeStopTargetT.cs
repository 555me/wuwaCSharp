using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITimeStopTargetT
{
	public List<int> EntityIds { get; set; }

	public IDynamicEntityMatchT EntityMatch { get; set; }

	public ITimeStopTargetT()
	{
		EntityIds = null;
		EntityMatch = null;
	}
}
