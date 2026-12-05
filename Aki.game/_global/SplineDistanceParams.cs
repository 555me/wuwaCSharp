public class SplineDistanceParams
{
	public int SplineId;

	public float MinSplineDistanceRange = 300f;

	public float MaxSplineDistanceRange = 500f;

	public bool SingleLane;

	public float WaitingSplineDistanceRange = 500f;

	public SplineDistanceParams(int spline, float r0, float r1, float wt, bool single)
	{
		SplineId = spline;
		MinSplineDistanceRange = r0;
		MaxSplineDistanceRange = r1;
		WaitingSplineDistanceRange = wt;
		SingleLane = single;
	}
}
