public class PinballLevelInfoData : IPinballLevelInfoData
{
	public int LevelId { get; set; }

	public int RealLevelId { get; set; }

	public int[]? LevelStarConditionIds { get; set; }

	public int? LevelScore { get; set; }

	public bool? LevelLock { get; set; }

	public string? LevelLockTexts { get; set; }

	public bool? ShowDesc { get; set; }

	public bool? ShowStar { get; set; }

	public bool? ShowScore { get; set; }

	public bool? ShowReward { get; set; }

	public int? RewardDropId { get; set; }

	public bool? RewardReceived { get; set; }

	public string? RewardClearTitle { get; set; }
}
