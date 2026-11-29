using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

public class DartsFinishPayload
{
	public string? MatchId { get; init; }

	public required int MatchGeneration { get; init; }

	public required EDartsSide Winner { get; init; }

	public required EDartsSettlementReason Reason { get; init; }

	public required EDartsMode Mode { get; init; }

	public required int Round { get; init; }

	public required int PlayerRemain { get; init; }

	public required int OpponentRemain { get; init; }

	public required List<DartsThrowRecord> Records { get; init; }
}
