namespace CSharpScript.Game.LevelFlow;

public class LevelFlowTransitionToSplineParam
{
	public int EntityId { get; set; }

	public int SplineId { get; set; }

	public bool SnapToWall { get; set; }

	public bool NeedSync { get; set; }

	public bool SimulateRotation { get; set; }

	public bool KeepForward { get; set; }

	public float Speed { get; set; }
}
