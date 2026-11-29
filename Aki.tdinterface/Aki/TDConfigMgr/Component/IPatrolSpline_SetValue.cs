using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IPatrolSpline_SetValue
{
	public ESplineType Type;

	public ICycleModeType? CycleOption;

	public bool? IsNavigation;

	public float? TurnSpeed;

	public bool? IsFloating;

	public List<IPatrolPositionRefreshConfig>? PositionRefreshConfigs;

	public List<IPatrolSplinePoint> Points;

	public IPatrolRange? PatrolRange;
}
