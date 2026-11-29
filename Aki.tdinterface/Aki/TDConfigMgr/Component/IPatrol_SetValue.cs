using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IPatrol_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public int SplineEntityId;

	public List<int>? SplineEntityIds;

	public bool IsCircle;

	public List<IPatrolAction>? Actions;
}
