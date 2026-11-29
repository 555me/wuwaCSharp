using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IPatrolPositionRefreshConfig_SetValue
{
	public List<IPatrolPositionRefreshTrigger> TriggerConditions;

	public IPatrolPositionRefreshAtNearestSplinePointToPlayer Refresh;
}
