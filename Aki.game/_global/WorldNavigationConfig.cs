public class WorldNavigationConfig : IWorldNavigationConfig
{
	public Vector SourcePosition { get; set; }

	public Vector DestPosition { get; set; }

	public int MapId { get; set; }

	public BaseMoveComponent? MoveComponent { get; set; }

	public int? DistanceThreshold { get; set; }

	public int? TryFindPathTimes { get; set; }

	public TWorldNavigationCallback? Callback { get; set; }
}
