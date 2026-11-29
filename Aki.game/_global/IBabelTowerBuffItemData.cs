public interface IBabelTowerBuffItemData
{
	int Id { get; set; }

	bool IsDeTerm { get; set; }

	bool CanClick { get; set; }

	bool? ShowStar { get; set; }

	bool? IsNecessary { get; set; }

	bool? IsLock { get; set; }

	bool? IsSelect { get; set; }

	int? GroupId { get; set; }
}
