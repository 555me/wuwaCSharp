public class PlayPointInfo : IPlayPointInfo
{
	public int PlayId { get; set; }

	public int EntityId { get; set; }

	public EPlayPointState PlayState { get; set; }

	public bool? IsClear { get; set; }

	public string? ClearInfo { get; set; }

	public bool? LevelPlayMarkUnlock { get; set; }

	public bool IsUnlock { get; set; }
}
