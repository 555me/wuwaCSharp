using System.Collections.Generic;

internal static class DiceGameMatchDefine
{
	internal const float DefaultPlaybackSpeed = 1f;

	internal const float MediumPlaybackSpeed = 1.5f;

	internal const float FastPlaybackSpeed = 2f;

	internal static readonly IReadOnlyList<float> SpeedList = new _003C_003Ez__ReadOnlyArray<float>(new float[3] { 1f, 1.5f, 2f });

	internal const int SelectionHaloInitialPoolSize = 2;

	internal const float SelectionHaloWarmupTimeSeconds = 0.5f;

	internal const float SelectionHaloWarmupTickSeconds = 1f / 60f;

	internal const int ParticleFlightDurationMs = 300;

	internal const int RoundBannerDurationMs = 1000;

	internal const int EmoteDisplayDurationMs = 5000;

	internal const int UpdateScoreDurationMs = 320;

	internal const int ContinueScoreFallbackDurationMs = 300;

	internal const int ScoreClearDurationMs = 500;

	internal const int BankScoreDurationMs = 300;

	internal const int HotDiceButtonPulseDurationMs = 280;

	internal const int HealthRecoverDurationMs = 300;

	internal const int RecoveryLeadingBarDurationMs = 200;

	internal const int DamageHealthDurationMs = 430;

	internal const int HealthBarCountPulseDurationMs = 220;

	internal const int NextHealthBarFillDurationMs = 800;

	internal const int DamageTrailingBarDurationMs = 250;

	internal const int DiceLongPressDurationMs = 500;

	internal const int RankFadeOutDurationMs = 250;

	internal const int RankGrowDurationMs = 350;

	internal const int RankSettleDurationMs = 300;

	internal const int ScoreRefreshDurationMs = 240;

	internal const int NpcGrabScoreDurationMs = 300;

	internal const float RollButtonPulseTimeScaleMs = 180f;

	internal const int FarkleResultHoldDelayMs = 800;

	internal const int HotDiceResultHoldDelayMs = 750;

	internal const int MatchResultHoldDelayMs = 800;

	internal const int PrepareHintHoldDelayMs = 1500;

	internal const int PrepareHintFadeStepDelayMs = 25;

	internal const int SettlementAmountRollDurationMs = 300;

	internal const int EmoteCooldownMs = 3000;

	internal const int PointerReleaseDelayMs = 1;

	internal const int SceneCameraDiagnosticDelayMs = 1000;

	internal const int TweenUpdateIntervalMs = 20;

	internal const int PointerReleasePollIntervalMs = 16;

	internal const int ActionStatusPollIntervalMs = 50;

	internal const int NativeOperationPollIntervalMs = 16;

	internal const int DiceEffectCompletionPollIntervalMs = 16;

	internal const int DiceEffectLoadingPollIntervalMs = 16;

	internal const int GameplayRequestPollIntervalMs = 50;

	internal const int RewardEntryRefreshIntervalMs = 1000;

	internal const int RewardLimitTimeRefreshIntervalMs = 1000;

	internal const int RewardPreviewIntervalMs = 5000;

	internal static float GetNextPlaybackSpeed(float currentSpeed)
	{
		foreach (float speed in SpeedList)
		{
			if (speed > currentSpeed)
			{
				return speed;
			}
		}
		return 1f;
	}

	internal static string GetScoreEntryBackgroundResourceId(DiceGameScoreDisplayStyle displayStyle)
	{
		return displayStyle switch
		{
			DiceGameScoreDisplayStyle.SelfCurrent => "SP_DiceScoreNumBgGreen", 
			DiceGameScoreDisplayStyle.NpcCurrent => "SP_DiceScoreNumBgRed", 
			_ => "SP_DiceScoreNumBgGray", 
		};
	}
}
