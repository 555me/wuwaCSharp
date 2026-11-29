public class Binding : HoldingHandsRelation
{
	public HandRuntime? LeaderRuntime;

	public HandRuntime? FollowerRuntime;

	public EBindingState State;

	public double BindDirDamping = 100.0;

	public bool Updated;

	public bool Reachable;

	public bool LastReachable;

	public double ReachableTime;

	public double UnReachableTime;

	public double ToReachableDistance;

	public bool NoLerpNextUpdate;

	public Vector Down = Vector.Create();

	public Vector ShoulderDelta = Vector.Create();

	public Vector ShoulderDeltaUnit = Vector.Create();

	public Vector FoShoulderToLeAnimBindPos = Vector.Create();

	public Vector BindPosDelta = Vector.Create();
}
