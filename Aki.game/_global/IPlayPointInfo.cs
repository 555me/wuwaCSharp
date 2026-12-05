public interface IPlayPointInfo
{
	int PlayId { get; set; }

	int EntityId { get; set; }

	EPlayPointState PlayState { get; set; }

	bool? IsClear { get; set; }

	string? ClearInfo { get; set; }

	bool? LevelPlayMarkUnlock { get; set; }

	bool IsUnlock { get; set; }
}
