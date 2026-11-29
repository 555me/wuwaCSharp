namespace Aki.Game.Module.AberrantWeather;

public readonly record struct SeasonSwitchInfo
{
	public int SeasonId { get; init; }

	public bool IsUnlocked { get; init; }

	public ESeasonSwitchBlockReason BlockReason { get; init; }

	public bool CanSwitch => BlockReason == ESeasonSwitchBlockReason.None;
}
