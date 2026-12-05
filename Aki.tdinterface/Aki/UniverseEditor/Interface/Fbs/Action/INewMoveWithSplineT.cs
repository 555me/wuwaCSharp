namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INewMoveWithSplineT
{
	public TNewSplineMoveTargetUnion MoveTarget { get; set; }

	public IFrontAxleTrackingSplineMoveT Move { get; set; }

	public int SplineEntityId { get; set; }

	public int StartPointIndex { get; set; }

	public int EndPointIndex { get; set; }

	public bool IsStartFromCurrentPos { get; set; }

	public bool IsFollowStrictly { get; set; }

	public byte NullMask { get; set; }

	public INewMoveWithSplineT()
	{
		MoveTarget = null;
		Move = null;
		SplineEntityId = 0;
		StartPointIndex = 0;
		EndPointIndex = 0;
		IsStartFromCurrentPos = false;
		IsFollowStrictly = false;
		NullMask = 0;
	}
}
