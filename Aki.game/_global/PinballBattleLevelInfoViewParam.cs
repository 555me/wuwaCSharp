public class PinballBattleLevelInfoViewParam : IPinballBattleLevelInfoViewParam
{
	public int LevelId { get; set; }

	public EPinballLevelShowType LevelType { get; set; }

	public int Score { get; set; }

	public int[] StarInfo { get; set; }
}
