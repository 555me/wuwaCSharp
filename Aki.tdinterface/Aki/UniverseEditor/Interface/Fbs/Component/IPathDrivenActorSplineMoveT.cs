using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPathDrivenActorSplineMoveT
{
	public EPathDrivenActorMoveType Type { get; set; }

	public List<int> SplineEntityIds { get; set; }

	public bool IsRandomSpline { get; set; }

	public bool IsChainedSpline { get; set; }

	public bool IsLoop { get; set; }

	public bool IsFollowSplineDir { get; set; }

	public byte NullMask { get; set; }

	public IPathDrivenActorSplineMoveT()
	{
		Type = EPathDrivenActorMoveType.Spline;
		SplineEntityIds = null;
		IsRandomSpline = false;
		IsChainedSpline = false;
		IsLoop = false;
		IsFollowSplineDir = false;
		NullMask = 0;
	}
}
