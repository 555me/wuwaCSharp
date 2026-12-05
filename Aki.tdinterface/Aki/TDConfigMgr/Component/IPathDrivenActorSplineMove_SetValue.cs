using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IPathDrivenActorSplineMove_SetValue
{
	public EPathDrivenActorMoveType Type;

	public List<int> SplineEntityIds;

	public bool? IsRandomSpline;

	public bool? IsChainedSpline;

	public bool? IsLoop;

	public bool? IsFollowSplineDir;
}
