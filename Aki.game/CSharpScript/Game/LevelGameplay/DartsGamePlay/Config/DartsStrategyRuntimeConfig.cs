namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

public sealed class DartsStrategyRuntimeConfig
{
	public required int StrategyId { get; init; }

	public required DartsTargetZone[] NormalTargets { get; init; }

	public required DartsTargetZone[] CatchUpTargets { get; init; }

	public required DartsTargetZone[] FinalRoundTargets { get; init; }

	public required DartsTargetZone[] ErrorTargets { get; init; }

	public required int ErrorProbabilityPercent { get; init; }

	public required int PreciseProbabilityPercent { get; init; }

	public required int ScatterProbabilityPercent { get; init; }

	public required int MissProbabilityPercent { get; init; }

	public required float ScatterRangeMm { get; init; }

	public required float MissRangeMm { get; init; }

	public int PreciseCumulativePercent => PreciseProbabilityPercent;

	public int ScatterCumulativePercent => PreciseProbabilityPercent + ScatterProbabilityPercent;
}
