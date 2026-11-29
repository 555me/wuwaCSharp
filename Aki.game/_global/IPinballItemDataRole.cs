public interface IPinballItemDataRole
{
	EPinballItemType Type { get; set; }

	int Id { get; set; }

	bool? IsRecommend { get; set; }

	int? BdId { get; set; }

	bool? IsLocked { get; set; }

	bool? IsUnavailable { get; set; }

	TableTextArgNew? BottomText { get; set; }

	string? BottomPlainText { get; set; }

	int? ClassId { get; set; }
}
