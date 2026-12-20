namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

public static class DartsLogReporter
{
	private const int UNKNOWN_LOG_VALUE = 0;

	private const int MODE_301_LOG_VALUE = 1;

	private const int MODE_501_LOG_VALUE = 2;

	private const int MODE_701_LOG_VALUE = 3;

	private const int RESULT_SUCCESS = 1;

	private const int RESULT_FAILURE = 2;

	private const int RESULT_PLAYER_EXIT = 3;

	public static void ReportGameStart(int challengeId, DartsMatchState state)
	{
		DartsGameStartLogData logData = new DartsGameStartLogData
		{
			i_challenge_id = challengeId,
			i_role_id = state.SelectedDartId,
			i_type = GetModeLogValue(state.Mode),
			s_inst_unique_id = (state.MatchId ?? string.Empty)
		};
		LogReportController.Instance.LogReport(logData);
	}

	public static void ReportPlayerThrow(int challengeId, DartsMatchState state, DartsThrowRecord record)
	{
		if (record.Owner == EDartsSide.Player)
		{
			DartsGameThrowSettleLogData logData = new DartsGameThrowSettleLogData
			{
				i_challenge_id = challengeId,
				s_inst_unique_id = (state.MatchId ?? string.Empty),
				i_score = record.AppliedScore,
				i_round = record.Round,
				i_role_hp = state.PlayerRemain,
				i_enemy_hp = state.OpponentRemain
			};
			LogReportController.Instance.LogReport(logData);
		}
	}

	public static void ReportGameFinish(int challengeId, DartsFinishPayload payload)
	{
		int result = ((payload.Winner == EDartsSide.Player) ? 1 : 2);
		ReportGameFinish(challengeId, payload.MatchId, result, payload.Round, payload.PlayerRemain, payload.OpponentRemain);
	}

	public static void ReportPlayerExit(int challengeId, DartsMatchState state)
	{
		ReportGameFinish(challengeId, state.MatchId, 3, state.Round, state.PlayerRemain, state.OpponentRemain);
	}

	private static void ReportGameFinish(int challengeId, string? matchId, int result, int round, int playerRemain, int opponentRemain)
	{
		DartsGameFinishLogData logData = new DartsGameFinishLogData
		{
			i_challenge_id = challengeId,
			s_inst_unique_id = (matchId ?? string.Empty),
			i_result = result,
			i_round = round,
			i_role_hp = playerRemain,
			i_enemy_hp = opponentRemain
		};
		LogReportController.Instance.LogReport(logData);
	}

	private static int GetModeLogValue(EDartsMode mode)
	{
		return mode switch
		{
			EDartsMode.M301 => 1, 
			EDartsMode.M501 => 2, 
			EDartsMode.M701 => 3, 
			_ => 0, 
		};
	}
}
