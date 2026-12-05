public interface IJumpToItemData
{
	int LevelId { get; set; }

	bool Done { get; set; }

	bool IsUnlock { get; set; }

	int StarNumber { get; set; }
}
