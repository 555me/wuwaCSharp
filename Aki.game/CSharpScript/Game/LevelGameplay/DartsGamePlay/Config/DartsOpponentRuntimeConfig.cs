using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Ability;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

public class DartsOpponentRuntimeConfig
{
	public required int CompetitorId { get; init; }

	public required int DartId { get; init; }

	public required DartsOpponentConfig FormalConfig { get; init; }

	public required Dictionary<EDartsMode, DartsStrategyRuntimeConfig> StrategiesByMode { get; init; }

	public required Dictionary<EDartsMode, DartsSkillConfig> SkillsByMode { get; init; }

	public required Dictionary<EDartsMode, DartsCompiledAbilitySet> AbilitiesByMode { get; init; }
}
