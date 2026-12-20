using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Ability;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.AI;

public sealed class DartsTurnPlanningRequest
{
	public required string TurnId { get; init; }

	public required int Round { get; init; }

	public required int RoundLimit { get; init; }

	public required EDartsSide ActingSide { get; init; }

	public required int PlayerRemain { get; init; }

	public required int OpponentRemain { get; init; }

	public required int RemainingProjectiles { get; init; }

	public required DartsRuntimeConfig RuntimeConfig { get; init; }

	public required DartsStrategyRuntimeConfig Strategy { get; init; }

	public required DartsCompiledAbilitySet Abilities { get; init; }

	public IReadOnlyList<DartsBoardLocal> PlayerPreviousTurnBoardLocals { get; init; } = Array.Empty<DartsBoardLocal>();

	public int PlayerPreviousTurnScore { get; init; }

	public IDartsRandomSource Random { get; init; } = DartsRuntimeRandomSource.Shared;
}
