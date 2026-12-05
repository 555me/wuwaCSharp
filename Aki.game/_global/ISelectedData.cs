public interface ISelectedData
{
	int ItemId { get; set; }

	int IncId { get; set; }

	int Count { get; set; }

	int SelectedCount { get; set; }

	bool? OnlyTextFlag { get; set; }
}
