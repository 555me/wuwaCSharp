namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MotorcycleRailMove;

public class RailMoveContext
{
	public Vector SourceLoc = Vector.Create();

	public Rotator SourceRot = Rotator.Create();

	public Vector SourceVel = Vector.Create();

	public SplineCurve? RailSpline;

	public bool IsForward;

	public RailMoveTarget RailMoveTarget = new RailMoveTarget();
}
