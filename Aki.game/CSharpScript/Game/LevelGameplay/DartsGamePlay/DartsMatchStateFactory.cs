using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

public class DartsMatchStateFactory
{
	public static DartsMatchState CreateIdle()
	{
		return new DartsMatchState
		{
			LaunchStage = EDartsLaunchStage.Prepare,
			Stage = EDartsStage.Idle,
			MatchId = null,
			MatchGeneration = 0,
			MatchStartAttemptId = null,
			MachineEntityId = 0,
			Mode = EDartsMode.M301,
			Round = 1,
			RoundLimit = 5,
			ActingSide = EDartsSide.Player,
			PlayerRemain = 301,
			OpponentRemain = 301,
			PendingThrow = null,
			PendingThrows = Array.Empty<DartsPendingThrowResult>(),
			ActiveActionId = null,
			CommittedThrowIds = new List<string>(),
			CommittedActionIds = Array.Empty<string>(),
			TurnRecords = new List<DartsThrowRecord>(),
			AllRecords = new List<DartsThrowRecord>(),
			PlayerScoreBlockedRegions = Array.Empty<DartsBlockedRegion>(),
			Aim = null,
			Qte = null,
			SelectedDartId = 0,
			SelectedOpponentId = "",
			SelectedCompetitorId = 0,
			UseOpponentHologram = false,
			FinishState = EDartsFinishState.None,
			CheckoutWinner = null,
			FinishPayload = null
		};
	}
}
