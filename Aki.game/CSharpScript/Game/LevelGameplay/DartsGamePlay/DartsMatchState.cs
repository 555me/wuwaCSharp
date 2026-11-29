using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

public class DartsMatchState
{
	public required EDartsLaunchStage LaunchStage { get; init; }

	public required EDartsStage Stage { get; init; }

	public string? MatchId { get; init; }

	public required int MatchGeneration { get; init; }

	public string? MatchStartAttemptId { get; init; }

	public required int MachineEntityId { get; init; }

	public required EDartsMode Mode { get; init; }

	public required int Round { get; init; }

	public required int RoundLimit { get; init; }

	public required EDartsSide ActingSide { get; init; }

	public required int PlayerRemain { get; init; }

	public required int OpponentRemain { get; init; }

	public DartsPendingThrowResult? PendingThrow { get; init; }

	public IReadOnlyList<DartsPendingThrowResult> PendingThrows { get; init; } = Array.Empty<DartsPendingThrowResult>();

	public string? ActiveActionId { get; init; }

	public required List<string> CommittedThrowIds { get; init; }

	public IReadOnlyList<string> CommittedActionIds { get; init; } = Array.Empty<string>();

	public required List<DartsThrowRecord> TurnRecords { get; init; }

	public required List<DartsThrowRecord> AllRecords { get; init; }

	public IReadOnlyList<DartsBlockedRegion> PlayerScoreBlockedRegions { get; init; } = Array.Empty<DartsBlockedRegion>();

	public DartsAimState? Aim { get; init; }

	public DartsQteState? Qte { get; init; }

	public required int SelectedDartId { get; init; }

	public required string SelectedOpponentId { get; init; }

	public required int SelectedCompetitorId { get; init; }

	public required bool UseOpponentHologram { get; init; }

	public required EDartsFinishState FinishState { get; init; }

	public EDartsSide? CheckoutWinner { get; init; }

	public DartsFinishPayload? FinishPayload { get; init; }
}
