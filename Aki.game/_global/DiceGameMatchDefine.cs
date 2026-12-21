using System.Collections.Generic;
using UnrealEngine;

internal static class DiceGameMatchDefine
{
	internal const float DefaultPlaybackSpeed = 1f;

	internal const float MediumPlaybackSpeed = 1.5f;

	internal const float FastPlaybackSpeed = 2f;

	internal static readonly IReadOnlyList<float> SpeedList = new _003C_003Ez__ReadOnlyArray<float>(new float[3] { 1f, 1.5f, 2f });

	private const string ScoreHistoryOutlineColorHex = "#c6c6c6";

	private const string ScoreSelfCurrentOutlineColorHex = "#82f1d1";

	private const string ScoreNpcCurrentOutlineColorHex = "#ff7070";

	internal const int SelectionHaloInitialPoolSize = 2;

	internal const float SelectionHaloWarmupTimeSeconds = 0.5f;

	internal const float SelectionHaloWarmupTickSeconds = 1f / 60f;

	internal const int ParticleFlightDurationMs = 400;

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

	internal const float RollButtonPulseTimeScaleMs = 180f;

	internal const int FarkleResultHoldDelayMs = 800;

	internal const int HotDiceResultHoldDelayMs = 750;

	internal const int BuffDebuffLoopIntroDelayMs = 500;

	internal const int MatchResultHoldDelayMs = 800;

	internal const int PrepareHintHoldDelayMs = 1500;

	internal const int PrepareHintFadeStepDelayMs = 25;

	internal const int SettlementAmountRollDurationMs = 300;

	internal const int EmoteCooldownMs = 3000;

	internal const int PointerReleaseDelayMs = 1;

	internal const int SceneCameraDiagnosticDelayMs = 1000;

	internal const int BattleLoadingStartMaxWaitMs = 2000;

	internal const int TweenUpdateIntervalMs = 20;

	internal const int PointerReleasePollIntervalMs = 16;

	internal const int ActionStatusPollIntervalMs = 50;

	internal const int NativeOperationPollIntervalMs = 16;

	internal const int DiceEffectCompletionPollIntervalMs = 16;

	internal const int DiceEffectLoadingPollIntervalMs = 16;

	internal const int RewardEntryRefreshIntervalMs = 1000;

	internal const int RewardLimitTimeRefreshIntervalMs = 1000;

	internal const int RewardPreviewIntervalMs = 5000;

	internal const float DiceSwipeActivationDistancePx = 18f;

	internal const float DiceSwipeSampleStepPx = 24f;

	internal const int DiceSwipeMaxSampleSteps = 16;

	internal const int DiceHoverAudioCooldownMs = 80;

	internal const string AudioDiceFadeIn = "play_ui_dice_game_fadein";

	internal const string AudioDiceReselect = "play_ui_dice_game_reselect";

	internal const string AudioDiceRollMulti = "play_ui_dice_game_move_all";

	internal const string AudioDiceMoveAllLoop = "play_ui_dice_game_move_all_loop";

	internal const string AudioDiceRollSingle = "play_ui_dice_game_move_single";

	internal const string AudioDiceRollSingleWhoosh = "play_ui_dice_game_move_single_whoosh";

	internal const string AudioDiceMoveToSide = "play_ui_dice_game_side";

	internal const string AudioDiceShuffle = "play_ui_dice_game_shuffle";

	internal const string AudioDiceChange = "play_ui_dice_game_change";

	internal const string AudioDiceHover = "play_ui_dice_button_cursor_dice";

	internal const string AudioDiceClick = "play_ui_dice_button_click_dice";

	internal const string AudioDiceSkillAdd = "play_ui_dice_game_skill_add";

	internal const string AudioDiceSkillDelete = "play_ui_dice_game_skill_delete";

	internal const string AudioDiceSkillBuff = "play_ui_dice_game_skill_buff";

	internal const string AudioDiceSkillDebuff = "play_ui_dice_game_skill_debuff";

	internal const string AudioDiceSkillTransmit = "play_ui_dice_game_skill_transmit";

	internal const string AudioDiceSkillLightGold = "play_ui_dice_game_skill_light_gold";

	internal const string AudioDiceSkillLightPurple = "play_ui_dice_game_skill_light_purple";

	internal const string AudioScoreTail = "play_ui_dice_game_score_tail";

	internal const string AudioHitTail = "play_ui_dice_game_hit_tail";

	internal const string AudioResultFarkle = "play_ui_dice_result_farkle";

	internal const string AudioResultCombo = "play_ui_dice_result_combo";

	internal const string AudioSettlementSuccess = "play_ui_dice_settlement_success";

	internal const string AudioSettlementFail = "play_ui_dice_settlement_fail";

	internal static readonly IReadOnlyList<string> PreloadAudioEvents = new _003C_003Ez__ReadOnlyArray<string>(new string[24]
	{
		"play_ui_dice_game_fadein", "play_ui_dice_game_reselect", "play_ui_dice_game_move_all", "play_ui_dice_game_move_all_loop", "play_ui_dice_game_move_single", "play_ui_dice_game_move_single_whoosh", "play_ui_dice_game_side", "play_ui_dice_game_shuffle", "play_ui_dice_game_change", "play_ui_dice_button_cursor_dice",
		"play_ui_dice_button_click_dice", "play_ui_dice_game_skill_add", "play_ui_dice_game_skill_delete", "play_ui_dice_game_skill_buff", "play_ui_dice_game_skill_debuff", "play_ui_dice_game_skill_transmit", "play_ui_dice_game_skill_light_gold", "play_ui_dice_game_skill_light_purple", "play_ui_dice_game_score_tail", "play_ui_dice_game_hit_tail",
		"play_ui_dice_result_farkle", "play_ui_dice_result_combo", "play_ui_dice_settlement_success", "play_ui_dice_settlement_fail"
	});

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

	internal static FColor GetScoreSourceOutlineColor(DiceGameScoreDisplayStyle displayStyle)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		return FColor.FromHex(displayStyle switch
		{
			DiceGameScoreDisplayStyle.SelfCurrent => "#82f1d1", 
			DiceGameScoreDisplayStyle.NpcCurrent => "#ff7070", 
			_ => "#c6c6c6", 
		});
	}
}
