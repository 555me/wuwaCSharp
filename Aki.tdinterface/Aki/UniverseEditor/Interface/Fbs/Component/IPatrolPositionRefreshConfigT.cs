using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPatrolPositionRefreshConfigT
{
	public List<TPatrolPositionRefreshTriggerUnion> TriggerConditions { get; set; }

	public IPatrolPositionRefreshAtNearestSplinePointToPlayerT Refresh { get; set; }

	public IPatrolPositionRefreshConfigT()
	{
		TriggerConditions = null;
		Refresh = null;
	}
}
