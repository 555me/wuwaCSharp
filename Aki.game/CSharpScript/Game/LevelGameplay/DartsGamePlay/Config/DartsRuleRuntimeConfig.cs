using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

public class DartsRuleRuntimeConfig
{
	public required Dictionary<EDartsMode, DartsModeRule> ModeRules { get; init; }

	public required int DartsPerTurn { get; init; }

	public required bool PlayerAlwaysFirst { get; init; }

	public required bool StraightOutEnabled { get; init; }

	public required int BustAppliedScore { get; init; }

	public required int LowTonMin { get; init; }

	public required int LowTonMax { get; init; }

	public required int HatTrickMin { get; init; }

	public required bool RoundLimitTieGuardEnabled { get; init; }

	public required List<int> FallbackLegalScores { get; init; }

	public required DartsBoardGeometryConfig BoardGeometry { get; init; }
}
