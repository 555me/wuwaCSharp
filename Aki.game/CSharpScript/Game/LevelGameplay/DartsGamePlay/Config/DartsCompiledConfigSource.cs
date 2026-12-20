using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Ability;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

public sealed class DartsCompiledConfigSource
{
	public required DartsAiRuntimeConfig Ai { get; init; }

	public required DartsProjectilePresentationRuntimeConfig ProjectilePresentation { get; init; }

	public required IReadOnlyDictionary<int, DartsStrategyRuntimeConfig> StrategiesById { get; init; }

	public required IReadOnlyDictionary<int, DartsOpponentRuntimeConfig> CompetitorsById { get; init; }

	public required IReadOnlyDictionary<int, DartsCompiledAbilitySet> SkillsById { get; init; }
}
