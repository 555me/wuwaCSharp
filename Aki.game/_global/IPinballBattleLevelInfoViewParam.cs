public interface IPinballBattleLevelInfoViewParam
{
	int LevelId { get; set; }

	EPinballLevelShowType LevelType { get; set; }

	int Score { get; set; }

	int[] StarInfo { get; set; }
}
