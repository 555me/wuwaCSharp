namespace Aki.TDConfigMgr.Action;

public class NewMoveWithSpline_SetValue
{
	public INewSplineMoveTarget MoveTarget;

	public IFrontAxleTrackingSplineMove? Move;

	public int SplineEntityId;

	public int? StartPointIndex;

	public int? EndPointIndex;

	public bool? IsStartFromCurrentPos;

	public bool? IsFollowStrictly;
}
