public interface IPinballLevelInfoData
{
	int LevelId { get; set; }

	int RealLevelId { get; set; }

	int[]? LevelStarConditionIds { get; set; }

	int? LevelScore { get; set; }

	bool? LevelLock { get; set; }

	string? LevelLockTexts { get; set; }

	bool? ShowDesc { get; set; }

	bool? ShowStar { get; set; }

	bool? ShowScore { get; set; }

	bool? ShowReward { get; set; }

	int? RewardDropId { get; set; }

	bool? RewardReceived { get; set; }

	string? RewardClearTitle { get; set; }
}
