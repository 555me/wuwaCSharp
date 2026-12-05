namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MotorcycleRailMove;

public class RailMoveTarget
{
	public Vector TargetLoc = Vector.Create();

	public Rotator TargetRot = Rotator.Create();

	public Vector TargetVel = Vector.Create();

	public SplineCurve? TargetSpline;

	public float TargetSplineInputKey;

	public float TargetSplineDist;

	public Vector TargetSplineDir = Vector.Create();

	public Rotator TargetSplineRot = Rotator.Create();

	public bool IsForward;
}
