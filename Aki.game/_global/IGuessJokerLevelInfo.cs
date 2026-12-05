public interface IGuessJokerLevelInfo
{
	int LevelId { get; set; }

	bool Unlock { get; set; }

	bool FirstPass { get; set; }

	bool RewardGet { get; set; }

	bool PlayerWin { get; set; }
}
