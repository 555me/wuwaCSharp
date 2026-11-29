using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View;

public class DartsSettlementRewardResult
{
	public string? MatchId { get; init; }

	public required int MatchGeneration { get; init; }

	public required EDartsRewardState State { get; init; }

	public required List<DartsRewardItem> Rewards { get; init; }

	public required bool IsFirstWin { get; init; }

	public required List<string> NewlyUnlockedOpponentIds { get; init; }

	public string? ErrorTextId { get; init; }
}
