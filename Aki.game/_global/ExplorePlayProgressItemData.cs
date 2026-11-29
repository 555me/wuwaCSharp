public class ExplorePlayProgressItemData : IExplorePlayProgressItemData
{
	public EExploreType ExploreType { get; set; }

	public EPlayPointType PlayPointType { get; set; }

	public EPlayPointState PlayPointState { get; set; }

	public int? PlayPointId { get; set; }

	public EPlayPointState? LastPlayPointState { get; set; }

	public int? EntityId { get; set; }

	public bool? IgnoreHiddenType { get; set; }

	public bool? IsClear { get; set; }

	public string? ClearInfo { get; set; }

	public bool? IsUnlock { get; set; }
}
