using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public class SplineRuntime
{
	public USplineComponent? SourceSplineUe;

	public SplineCurve SourceSpline = new SplineCurve(10);

	public SplineCurve WallSpline = new SplineCurve(10);

	public float DistanceInSource;

	public float DistanceInWallSpline;

	public SplineRuntime()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
	}
}
