namespace Aki.Game.Module.AberrantWeather;

public enum ESeasonSwitchBlockReason
{
	None,
	OutsideRegion,
	NotAuthority,
	NotInitialized,
	InvalidSeason,
	SeasonNotUnlocked,
	GameplayLocked,
	PlayerLocked,
	RequestPending,
	Transitioning,
	AlreadyCurrent
}
