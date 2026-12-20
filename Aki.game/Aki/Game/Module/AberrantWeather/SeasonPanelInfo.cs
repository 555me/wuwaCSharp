using System.Collections.Generic;

namespace Aki.Game.Module.AberrantWeather;

public readonly record struct SeasonPanelInfo
{
	public int? CurrentSeasonId { get; init; }

	public bool IsTransitioning { get; init; }

	public bool IsRequestPending { get; init; }

	public bool IsPlayerLocked { get; init; }

	public bool IsGameplayLocked { get; init; }

	public IReadOnlyList<SeasonSwitchInfo> Seasons { get; init; }

	public SeasonCycleInfo? CycleInfo { get; init; }
}
