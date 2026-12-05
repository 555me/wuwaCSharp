public class PinballItemDataRole : IPinballItemDataRole
{
	public EPinballItemType Type { get; set; }

	public int Id { get; set; }

	public bool? IsRecommend { get; set; }

	public int? BdId { get; set; }

	public bool? IsLocked { get; set; }

	public bool? IsUnavailable { get; set; }

	public TableTextArgNew? BottomText { get; set; }

	public string? BottomPlainText { get; set; }

	public int? ClassId { get; set; }
}
