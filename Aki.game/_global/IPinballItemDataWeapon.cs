public interface IPinballItemDataWeapon
{
	EPinballItemType Type { get; set; }

	int Id { get; set; }

	int IncId { get; set; }

	bool? IsUnavailable { get; set; }

	int? RoleId { get; set; }

	bool? IsLocked { get; set; }

	bool? NeedReduceBtn { get; set; }

	bool? IsRecommendedWeapon { get; set; }
}
