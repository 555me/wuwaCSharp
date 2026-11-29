public interface IExplorePlayProgressItemData
{
	EExploreType ExploreType { get; set; }

	EPlayPointType PlayPointType { get; set; }

	EPlayPointState PlayPointState { get; set; }

	int? PlayPointId { get; set; }

	EPlayPointState? LastPlayPointState { get; set; }

	int? EntityId { get; set; }

	bool? IgnoreHiddenType { get; set; }

	bool? IsClear { get; set; }

	string? ClearInfo { get; set; }

	bool? IsUnlock { get; set; }
}
