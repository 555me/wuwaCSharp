using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.AI;

public readonly struct DartsTargetSelection(in DartsTargetZone baseTarget, in DartsTargetZone finalTarget, bool strategyErrorApplied)
{
	public DartsTargetZone BaseTarget { get; } = baseTarget;

	public DartsTargetZone FinalTarget { get; } = finalTarget;

	public bool StrategyErrorApplied { get; } = strategyErrorApplied;
}
