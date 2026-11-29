using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

public class DartsTurnSummary
{
	public required EDartsSide Side { get; init; }

	public required int AppliedTotal { get; init; }

	public required EDartsSpecialTurnScore SpecialScore { get; init; }

	public required List<DartsThrowRecord> Records { get; init; }
}
