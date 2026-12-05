public class GuessJokerLevelInfo : IGuessJokerLevelInfo
{
	public int LevelId { get; set; }

	public bool Unlock { get; set; }

	public bool FirstPass { get; set; }

	public bool RewardGet { get; set; }

	public bool PlayerWin { get; set; }
}
