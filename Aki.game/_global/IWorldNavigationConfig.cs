public interface IWorldNavigationConfig
{
	Vector SourcePosition { get; set; }

	Vector DestPosition { get; set; }

	int MapId { get; set; }

	BaseMoveComponent? MoveComponent { get; set; }

	int? DistanceThreshold { get; set; }

	int? TryFindPathTimes { get; set; }

	TWorldNavigationCallback? Callback { get; set; }
}
