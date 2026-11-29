public interface IFlySkinGetWayData
{
	int Id { get; set; }

	int ConfigId { get; set; }

	EFlySkinGetWayType Type { get; set; }

	string Text { get; set; }

	int SortIndex { get; set; }
}
