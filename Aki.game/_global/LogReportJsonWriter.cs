using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.PhantomArena;

public static class LogReportJsonWriter
{
	private const string HexDigits = "0123456789ABCDEF";

	public static string? Write(CommonLogData value)
	{
		StringBuilder stringBuilder = new StringBuilder(512);
		try
		{
			if (TryWrite(stringBuilder, value))
			{
				return stringBuilder.ToString();
			}
		}
		catch (Exception)
		{
		}
		return Json.Encode((object)value, (JsonSerializerOptions)null);
	}

	internal static bool TryWrite(StringBuilder sb, CommonLogData value)
	{
		bool handled = false;
		TryWriteRoot(sb, value, ref handled);
		return handled;
	}

	private static void TryWriteRoot(StringBuilder sb, object value, ref bool handled)
	{
		string fullName = value.GetType().FullName;
		if (fullName != null)
		{
			switch (GetRootBucket(fullName))
			{
			case 0:
				handled = TryWriteBucket_0(sb, value, fullName);
				break;
			case 1:
				handled = TryWriteBucket_1(sb, value, fullName);
				break;
			case 2:
				handled = TryWriteBucket_2(sb, value, fullName);
				break;
			case 3:
				handled = TryWriteBucket_3(sb, value, fullName);
				break;
			case 4:
				handled = TryWriteBucket_4(sb, value, fullName);
				break;
			case 5:
				handled = TryWriteBucket_5(sb, value, fullName);
				break;
			case 6:
				handled = TryWriteBucket_6(sb, value, fullName);
				break;
			case 7:
				handled = TryWriteBucket_7(sb, value, fullName);
				break;
			case 8:
				handled = TryWriteBucket_8(sb, value, fullName);
				break;
			case 9:
				handled = TryWriteBucket_9(sb, value, fullName);
				break;
			case 10:
				handled = TryWriteBucket_10(sb, value, fullName);
				break;
			case 11:
				handled = TryWriteBucket_11(sb, value, fullName);
				break;
			case 12:
				handled = TryWriteBucket_12(sb, value, fullName);
				break;
			case 13:
				handled = TryWriteBucket_13(sb, value, fullName);
				break;
			case 14:
				handled = TryWriteBucket_14(sb, value, fullName);
				break;
			case 15:
				handled = TryWriteBucket_15(sb, value, fullName);
				break;
			}
		}
	}

	private static void WriteName(StringBuilder sb, ref bool first, string encodedNameWithColon)
	{
		if (!first)
		{
			sb.Append(',');
		}
		first = false;
		sb.Append(encodedNameWithColon);
	}

	private static void WriteBool(StringBuilder sb, bool value)
	{
		sb.Append(value ? "true" : "false");
	}

	private static void WriteInteger(StringBuilder sb, long value)
	{
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(0, 1, sb, invariantCulture);
		handler.AppendFormatted(value);
		sb.Append(invariantCulture, ref handler);
	}

	private static void WriteInteger(StringBuilder sb, ulong value)
	{
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(0, 1, sb, invariantCulture);
		handler.AppendFormatted(value);
		sb.Append(invariantCulture, ref handler);
	}

	private static void WriteSingle(StringBuilder sb, float value)
	{
		if (!float.IsFinite(value))
		{
			throw new ArgumentException("非有限浮点数无法序列化为 JSON", "value");
		}
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(0, 1, sb, invariantCulture);
		handler.AppendFormatted(value);
		sb.Append(invariantCulture, ref handler);
	}

	private static void WriteDouble(StringBuilder sb, double value)
	{
		if (!double.IsFinite(value))
		{
			throw new ArgumentException("非有限浮点数无法序列化为 JSON", "value");
		}
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(0, 1, sb, invariantCulture);
		handler.AppendFormatted(value);
		sb.Append(invariantCulture, ref handler);
	}

	private static void WriteString(StringBuilder sb, string value)
	{
		sb.Append('"');
		int num = 0;
		for (int i = 0; i < value.Length; i++)
		{
			char c = value[i];
			if (c >= ' ' && c < '\u007f' && c != '"' && c != '\\' && c != '&' && c != '\'' && c != '+' && c != '<' && c != '>' && c != '`')
			{
				continue;
			}
			sb.Append(value, num, i - num);
			switch (c)
			{
			case '\\':
				sb.Append("\\\\");
				break;
			case '\b':
				sb.Append("\\b");
				break;
			case '\t':
				sb.Append("\\t");
				break;
			case '\n':
				sb.Append("\\n");
				break;
			case '\f':
				sb.Append("\\f");
				break;
			case '\r':
				sb.Append("\\r");
				break;
			default:
				if (char.IsHighSurrogate(c) && i + 1 < value.Length && char.IsLowSurrogate(value[i + 1]))
				{
					WriteUnicodeEscape(sb, c);
					WriteUnicodeEscape(sb, value[i + 1]);
					i++;
				}
				else
				{
					WriteUnicodeEscape(sb, char.IsSurrogate(c) ? '\ufffd' : c);
				}
				break;
			}
			num = i + 1;
		}
		sb.Append(value, num, value.Length - num);
		sb.Append('"');
	}

	private static void WriteUnicodeEscape(StringBuilder sb, char c)
	{
		sb.Append('\\').Append('u').Append("0123456789ABCDEF"[((int)c >> 12) & 0xF])
			.Append("0123456789ABCDEF"[((int)c >> 8) & 0xF])
			.Append("0123456789ABCDEF"[((int)c >> 4) & 0xF])
			.Append("0123456789ABCDEF"[c & 0xF]);
	}

	private static int GetRootBucket(string name)
	{
		uint num = 2166136261u;
		for (int i = 0; i < name.Length; i++)
		{
			num = (num ^ name[i]) * 16777619;
		}
		return (int)(num % 16);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteBucket_0(StringBuilder sb, object value, string name)
	{
		return name switch
		{
			"DartsGameThrowSettleLogData" => TryWriteRoot_Write_global_3A__3A_DartsGameThrowSettleLogData(sb, value), 
			"DirectTrainOpenModuleLogEvent" => TryWriteRoot_Write_global_3A__3A_DirectTrainOpenModuleLogEvent(sb, value), 
			"FindSunSpiritFinishLogEvent" => TryWriteRoot_Write_global_3A__3A_FindSunSpiritFinishLogEvent(sb, value), 
			"MatchThreeLevelEnterLogData" => TryWriteRoot_Write_global_3A__3A_MatchThreeLevelEnterLogData(sb, value), 
			"NewTowerMedalShareEvent" => TryWriteRoot_Write_global_3A__3A_NewTowerMedalShareEvent(sb, value), 
			"PhantomDiscardPlanSmartDiscardConfirmReport" => TryWriteRoot_Write_global_3A__3A_PhantomDiscardPlanSmartDiscardConfirmReport(sb, value), 
			"RecallQuestClickLogEvent" => TryWriteRoot_Write_global_3A__3A_RecallQuestClickLogEvent(sb, value), 
			"ShareEvent" => TryWriteRoot_Write_global_3A__3A_ShareEvent(sb, value), 
			_ => false, 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteBucket_1(StringBuilder sb, object value, string name)
	{
		return name switch
		{
			"ChronicleFunFactClickLogEvent" => TryWriteRoot_Write_global_3A__3A_ChronicleFunFactClickLogEvent(sb, value), 
			"FailSdkPayEvent" => TryWriteRoot_Write_global_3A__3A_FailSdkPayEvent(sb, value), 
			"FightPhotoDurationLogEvent" => TryWriteRoot_Write_global_3A__3A_FightPhotoDurationLogEvent(sb, value), 
			"GolemHackingEndEvent" => TryWriteRoot_Write_global_3A__3A_GolemHackingEndEvent(sb, value), 
			"InstReactionLogRecord" => TryWriteRoot_Write_global_3A__3A_InstReactionLogRecord(sb, value), 
			"MainLineProgressCountryClickLogEvent" => TryWriteRoot_Write_global_3A__3A_MainLineProgressCountryClickLogEvent(sb, value), 
			"MotorSkillLogEvent" => TryWriteRoot_Write_global_3A__3A_MotorSkillLogEvent(sb, value), 
			"NewPlayerSupportEntranceClickLogEvent" => TryWriteRoot_Write_global_3A__3A_NewPlayerSupportEntranceClickLogEvent(sb, value), 
			"NewTowerRewardPreviewEvent" => TryWriteRoot_Write_global_3A__3A_NewTowerRewardPreviewEvent(sb, value), 
			"OnClickBattlePassTabViewLogEvent" => TryWriteRoot_Write_global_3A__3A_OnClickBattlePassTabViewLogEvent(sb, value), 
			"OnClickRecommendMechaSkinButtonLogEvent" => TryWriteRoot_Write_global_3A__3A_OnClickRecommendMechaSkinButtonLogEvent(sb, value), 
			"PeriodicActivityRewardClearReport" => TryWriteRoot_Write_global_3A__3A_PeriodicActivityRewardClearReport(sb, value), 
			"PreDownloadEntranceRecord" => TryWriteRoot_Write_global_3A__3A_PreDownloadEntranceRecord(sb, value), 
			_ => false, 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteBucket_2(StringBuilder sb, object value, string name)
	{
		return name switch
		{
			"AreaTerminalOpenLogEvent" => TryWriteRoot_Write_global_3A__3A_AreaTerminalOpenLogEvent(sb, value), 
			"GolemHackingStartEvent" => TryWriteRoot_Write_global_3A__3A_GolemHackingStartEvent(sb, value), 
			"MechaMusicPlayLogEvent" => TryWriteRoot_Write_global_3A__3A_MechaMusicPlayLogEvent(sb, value), 
			"MonsterSkillReportLog" => TryWriteRoot_Write_global_3A__3A_MonsterSkillReportLog(sb, value), 
			"RoleLangCustomSettingEvent" => TryWriteRoot_Write_global_3A__3A_RoleLangCustomSettingEvent(sb, value), 
			"TetrisStartLogEvent" => TryWriteRoot_Write_global_3A__3A_TetrisStartLogEvent(sb, value), 
			"TotalTopUpVideoOpenLogData" => TryWriteRoot_Write_global_3A__3A_TotalTopUpVideoOpenLogData(sb, value), 
			"WeeklyChallengeEndTimeRefreshLogEvent" => TryWriteRoot_Write_global_3A__3A_WeeklyChallengeEndTimeRefreshLogEvent(sb, value), 
			_ => false, 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteBucket_3(StringBuilder sb, object value, string name)
	{
		return name switch
		{
			"ActivityRecommendGotoLogEvent" => TryWriteRoot_Write_global_3A__3A_ActivityRecommendGotoLogEvent(sb, value), 
			"AdventureGuideBtnClickLogEvent" => TryWriteRoot_Write_global_3A__3A_AdventureGuideBtnClickLogEvent(sb, value), 
			"ChronicleBossClickLogEvent" => TryWriteRoot_Write_global_3A__3A_ChronicleBossClickLogEvent(sb, value), 
			"ChronicleContentClickLogEvent" => TryWriteRoot_Write_global_3A__3A_ChronicleContentClickLogEvent(sb, value), 
			"DropCatchGameplayStartReport" => TryWriteRoot_Write_global_3A__3A_DropCatchGameplayStartReport(sb, value), 
			"GameInformationClickLogEvent" => TryWriteRoot_Write_global_3A__3A_GameInformationClickLogEvent(sb, value), 
			"InstMonsterStateRecord" => TryWriteRoot_Write_global_3A__3A_InstMonsterStateRecord(sb, value), 
			"InstRoleStateRecord" => TryWriteRoot_Write_global_3A__3A_InstRoleStateRecord(sb, value), 
			"LoginProcessLink" => TryWriteRoot_Write_global_3A__3A_LoginProcessLink(sb, value), 
			"MatchThreeLevelSettleLogData" => TryWriteRoot_Write_global_3A__3A_MatchThreeLevelSettleLogData(sb, value), 
			"MechaSceneChangeLogEvent" => TryWriteRoot_Write_global_3A__3A_MechaSceneChangeLogEvent(sb, value), 
			"OnOpenGiftPackageDetailsViewLogEvent" => TryWriteRoot_Write_global_3A__3A_OnOpenGiftPackageDetailsViewLogEvent(sb, value), 
			"OnOpenPhoneViewLogEvent" => TryWriteRoot_Write_global_3A__3A_OnOpenPhoneViewLogEvent(sb, value), 
			"PeriodicActivityRedClearReport" => TryWriteRoot_Write_global_3A__3A_PeriodicActivityRedClearReport(sb, value), 
			"PhantomArenaDeckUpdateEvent" => TryWriteRoot_Write_global_3A__3A_PhantomArenaDeckUpdateEvent(sb, value), 
			"PhonographPlayLogEvent" => TryWriteRoot_Write_global_3A__3A_PhonographPlayLogEvent(sb, value), 
			"RoleDevelopSkillRecommendClickLogEvent" => TryWriteRoot_Write_global_3A__3A_RoleDevelopSkillRecommendClickLogEvent(sb, value), 
			"SolarSchoolImportantAttrSelectLogData" => TryWriteRoot_Write_global_3A__3A_SolarSchoolImportantAttrSelectLogData(sb, value), 
			"SolarSchoolItemGetLogData" => TryWriteRoot_Write_global_3A__3A_SolarSchoolItemGetLogData(sb, value), 
			"Team3DSwitchLogData" => TryWriteRoot_Write_global_3A__3A_Team3DSwitchLogData(sb, value), 
			"UiInteractRouletteLogEvent" => TryWriteRoot_Write_global_3A__3A_UiInteractRouletteLogEvent(sb, value), 
			_ => false, 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteBucket_4(StringBuilder sb, object value, string name)
	{
		return name switch
		{
			"AntiCheatHeartbeatData" => TryWriteRoot_Write_global_3A__3A_AntiCheatHeartbeatData(sb, value), 
			"AreaTerminalActivitySkipLogEvent" => TryWriteRoot_Write_global_3A__3A_AreaTerminalActivitySkipLogEvent(sb, value), 
			"BirthdaySelectRoleEvent" => TryWriteRoot_Write_global_3A__3A_BirthdaySelectRoleEvent(sb, value), 
			"DeathRecord" => TryWriteRoot_Write_global_3A__3A_DeathRecord(sb, value), 
			"DownloadVideoResLogData" => TryWriteRoot_Write_global_3A__3A_DownloadVideoResLogData(sb, value), 
			"LinkageSwitchModuleEvent" => TryWriteRoot_Write_global_3A__3A_LinkageSwitchModuleEvent(sb, value), 
			"MailJumpLogEvent" => TryWriteRoot_Write_global_3A__3A_MailJumpLogEvent(sb, value), 
			"MechaUseTrickSkillLogData" => TryWriteRoot_Write_global_3A__3A_MechaUseTrickSkillLogData(sb, value), 
			"MoonChasingSource" => TryWriteRoot_Write_global_3A__3A_MoonChasingSource(sb, value), 
			"MotorSummonGetOnLogEvent" => TryWriteRoot_Write_global_3A__3A_MotorSummonGetOnLogEvent(sb, value), 
			"ParallelDownloadConfirmBoxOperation" => TryWriteRoot_Write_global_3A__3A_ParallelDownloadConfirmBoxOperation(sb, value), 
			"PhantomDiscardPlanAutoDiscardFiveReport" => TryWriteRoot_Write_global_3A__3A_PhantomDiscardPlanAutoDiscardFiveReport(sb, value), 
			"QuestDiscoverLogData" => TryWriteRoot_Write_global_3A__3A_QuestDiscoverLogData(sb, value), 
			"QuestViewEnterLogEvent" => TryWriteRoot_Write_global_3A__3A_QuestViewEnterLogEvent(sb, value), 
			"RoleSkillInputLogEvent" => TryWriteRoot_Write_global_3A__3A_RoleSkillInputLogEvent(sb, value), 
			"SubPackageOutOfSpaceLogEvent" => TryWriteRoot_Write_global_3A__3A_SubPackageOutOfSpaceLogEvent(sb, value), 
			_ => false, 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteBucket_5(StringBuilder sb, object value, string name)
	{
		return name switch
		{
			"ActivityRegressLogData" => TryWriteRoot_Write_global_3A__3A_ActivityRegressLogData(sb, value), 
			"ActivityViewOpenLogData" => TryWriteRoot_Write_global_3A__3A_ActivityViewOpenLogData(sb, value), 
			"BirthdayRepeatEnterEvent" => TryWriteRoot_Write_global_3A__3A_BirthdayRepeatEnterEvent(sb, value), 
			"ChronicleBranchQuestGotoLogEvent" => TryWriteRoot_Write_global_3A__3A_ChronicleBranchQuestGotoLogEvent(sb, value), 
			"ChronicleExploreClickLogEvent" => TryWriteRoot_Write_global_3A__3A_ChronicleExploreClickLogEvent(sb, value), 
			"DartsGameStartLogData" => TryWriteRoot_Write_global_3A__3A_DartsGameStartLogData(sb, value), 
			"DrinksGameplayInviteLogEvent" => TryWriteRoot_Write_global_3A__3A_DrinksGameplayInviteLogEvent(sb, value), 
			"ExploreEntityLogEvent" => TryWriteRoot_Write_global_3A__3A_ExploreEntityLogEvent(sb, value), 
			"MailBindClickEvent" => TryWriteRoot_Write_global_3A__3A_MailBindClickEvent(sb, value), 
			"MainLineRewardActivityGotoQuestLogEvent" => TryWriteRoot_Write_global_3A__3A_MainLineRewardActivityGotoQuestLogEvent(sb, value), 
			"OnClickGachaOperationLogEvent" => TryWriteRoot_Write_global_3A__3A_OnClickGachaOperationLogEvent(sb, value), 
			"OnClickRecommendSkinButtonLogEvent" => TryWriteRoot_Write_global_3A__3A_OnClickRecommendSkinButtonLogEvent(sb, value), 
			"PlayerCommonLogData" => TryWriteRoot_Write_global_3A__3A_PlayerCommonLogData(sb, value), 
			"QuestTreeClickAcceptableLogEvent" => TryWriteRoot_Write_global_3A__3A_QuestTreeClickAcceptableLogEvent(sb, value), 
			"QuestTreeClickLogEvent" => TryWriteRoot_Write_global_3A__3A_QuestTreeClickLogEvent(sb, value), 
			"ReactionLogRecord" => TryWriteRoot_Write_global_3A__3A_ReactionLogRecord(sb, value), 
			"RedNameMonsterEnterBattleLogData" => TryWriteRoot_Write_global_3A__3A_RedNameMonsterEnterBattleLogData(sb, value), 
			"SdkStartReview" => TryWriteRoot_Write_global_3A__3A_SdkStartReview(sb, value), 
			"SolarSchoolInfluenceJoinLogData" => TryWriteRoot_Write_global_3A__3A_SolarSchoolInfluenceJoinLogData(sb, value), 
			_ => false, 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteBucket_6(StringBuilder sb, object value, string name)
	{
		return name switch
		{
			"AberrantWeatherSwitchEntranceLogData" => TryWriteRoot_Write_global_3A__3A_AberrantWeatherSwitchEntranceLogData(sb, value), 
			"ActivityFinishSinkLogData" => TryWriteRoot_Write_global_3A__3A_ActivityFinishSinkLogData(sb, value), 
			"BabelTowerEnterSelectionLogEvent" => TryWriteRoot_Write_global_3A__3A_BabelTowerEnterSelectionLogEvent(sb, value), 
			"BattleEndLogData" => TryWriteRoot_Write_global_3A__3A_BattleEndLogData(sb, value), 
			"ChronicleBranchQuestUnlockClickLogEvent" => TryWriteRoot_Write_global_3A__3A_ChronicleBranchQuestUnlockClickLogEvent(sb, value), 
			"CommonLogData" => TryWriteRoot_Write_global_3A__3A_CommonLogData(sb, value), 
			"DartsGameFinishLogData" => TryWriteRoot_Write_global_3A__3A_DartsGameFinishLogData(sb, value), 
			"DefaultFilterLogEvent" => TryWriteRoot_Write_global_3A__3A_DefaultFilterLogEvent(sb, value), 
			"DropCatchGameplayEndReport" => TryWriteRoot_Write_global_3A__3A_DropCatchGameplayEndReport(sb, value), 
			"ExploreToolItemUseLogData" => TryWriteRoot_Write_global_3A__3A_ExploreToolItemUseLogData(sb, value), 
			"FightPhotoTakePhotoLogEvent" => TryWriteRoot_Write_global_3A__3A_FightPhotoTakePhotoLogEvent(sb, value), 
			"FightPhotoTimeDilationLogEvent" => TryWriteRoot_Write_global_3A__3A_FightPhotoTimeDilationLogEvent(sb, value), 
			"FurnitureSaveLogEvent" => TryWriteRoot_Write_global_3A__3A_FurnitureSaveLogEvent(sb, value), 
			"InstMonsterSkillReportLog" => TryWriteRoot_Write_global_3A__3A_InstMonsterSkillReportLog(sb, value), 
			"InstRoleSkillReportLog" => TryWriteRoot_Write_global_3A__3A_InstRoleSkillReportLog(sb, value), 
			"MainLineProgressBadgeClickLogEvent" => TryWriteRoot_Write_global_3A__3A_MainLineProgressBadgeClickLogEvent(sb, value), 
			"MechaScoreFinishLogData" => TryWriteRoot_Write_global_3A__3A_MechaScoreFinishLogData(sb, value), 
			"OnBattlePassOperationLogEvent" => TryWriteRoot_Write_global_3A__3A_OnBattlePassOperationLogEvent(sb, value), 
			"OnClickAddCurrencyLogEvent" => TryWriteRoot_Write_global_3A__3A_OnClickAddCurrencyLogEvent(sb, value), 
			"PhantomDiscardLockPlanReport" => TryWriteRoot_Write_global_3A__3A_PhantomDiscardLockPlanReport(sb, value), 
			"SuccessSdkPayEvent" => TryWriteRoot_Write_global_3A__3A_SuccessSdkPayEvent(sb, value), 
			"UiInteractSpaceKeyLogEvent" => TryWriteRoot_Write_global_3A__3A_UiInteractSpaceKeyLogEvent(sb, value), 
			"WeeklyChallengeGoToClickLogData" => TryWriteRoot_Write_global_3A__3A_WeeklyChallengeGoToClickLogData(sb, value), 
			_ => false, 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteBucket_7(StringBuilder sb, object value, string name)
	{
		return name switch
		{
			"InstFightEndRecord" => TryWriteRoot_Write_global_3A__3A_InstFightEndRecord(sb, value), 
			"MobileResCleanUpLogEvent" => TryWriteRoot_Write_global_3A__3A_MobileResCleanUpLogEvent(sb, value), 
			"MonsterStateRecord" => TryWriteRoot_Write_global_3A__3A_MonsterStateRecord(sb, value), 
			"MotorFirstSightLogEvent" => TryWriteRoot_Write_global_3A__3A_MotorFirstSightLogEvent(sb, value), 
			"NextVersionContentLogEvent" => TryWriteRoot_Write_global_3A__3A_NextVersionContentLogEvent(sb, value), 
			"OnClickPayShopItemLogEvent" => TryWriteRoot_Write_global_3A__3A_OnClickPayShopItemLogEvent(sb, value), 
			"OnClickShortMessageLogEvent" => TryWriteRoot_Write_global_3A__3A_OnClickShortMessageLogEvent(sb, value), 
			"OnSelectShortMessageLogEvent" => TryWriteRoot_Write_global_3A__3A_OnSelectShortMessageLogEvent(sb, value), 
			"PeriodicActivityRedAppearReport" => TryWriteRoot_Write_global_3A__3A_PeriodicActivityRedAppearReport(sb, value), 
			"PlayFlowLogData" => TryWriteRoot_Write_global_3A__3A_PlayFlowLogData(sb, value), 
			"RedNameMonsterBtnClickLogData" => TryWriteRoot_Write_global_3A__3A_RedNameMonsterBtnClickLogData(sb, value), 
			"StartSdkPayEvent" => TryWriteRoot_Write_global_3A__3A_StartSdkPayEvent(sb, value), 
			"TetrisResultLogEvent" => TryWriteRoot_Write_global_3A__3A_TetrisResultLogEvent(sb, value), 
			_ => false, 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteBucket_8(StringBuilder sb, object value, string name)
	{
		return name switch
		{
			"ArtemisLevelUnlockLogEvent" => TryWriteRoot_Write_global_3A__3A_ArtemisLevelUnlockLogEvent(sb, value), 
			"ClickTermExplanationEvent" => TryWriteRoot_Write_global_3A__3A_ClickTermExplanationEvent(sb, value), 
			"InitialMobileResCleanUpViewLogEvent" => TryWriteRoot_Write_global_3A__3A_InitialMobileResCleanUpViewLogEvent(sb, value), 
			"OnClickActivityCategorytab" => TryWriteRoot_Write_global_3A__3A_OnClickActivityCategorytab(sb, value), 
			"OnJumpInShortMessageLogEvent" => TryWriteRoot_Write_global_3A__3A_OnJumpInShortMessageLogEvent(sb, value), 
			"PhantomDiscardPlanSmartDiscardReport" => TryWriteRoot_Write_global_3A__3A_PhantomDiscardPlanSmartDiscardReport(sb, value), 
			"PhotographTakePhotoLogData" => TryWriteRoot_Write_global_3A__3A_PhotographTakePhotoLogData(sb, value), 
			"PhotographerLogData" => TryWriteRoot_Write_global_3A__3A_PhotographerLogData(sb, value), 
			"PreDownloadDownloadModeSwitchRecord" => TryWriteRoot_Write_global_3A__3A_PreDownloadDownloadModeSwitchRecord(sb, value), 
			"ShipTowerSwitch" => TryWriteRoot_Write_global_3A__3A_ShipTowerSwitch(sb, value), 
			"SplashScreenLogEvent" => TryWriteRoot_Write_global_3A__3A_SplashScreenLogEvent(sb, value), 
			"SubPackageClearSpaceLogEvent" => TryWriteRoot_Write_global_3A__3A_SubPackageClearSpaceLogEvent(sb, value), 
			"TetrisGameTriggerLogEvent" => TryWriteRoot_Write_global_3A__3A_TetrisGameTriggerLogEvent(sb, value), 
			_ => false, 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteBucket_9(StringBuilder sb, object value, string name)
	{
		return name switch
		{
			"BattleStartLogData" => TryWriteRoot_Write_global_3A__3A_BattleStartLogData(sb, value), 
			"EnterViewWithTermsEvent" => TryWriteRoot_Write_global_3A__3A_EnterViewWithTermsEvent(sb, value), 
			"HangUpTimeLogData" => TryWriteRoot_Write_global_3A__3A_HangUpTimeLogData(sb, value), 
			"MailBindJumpToWebViewEvent" => TryWriteRoot_Write_global_3A__3A_MailBindJumpToWebViewEvent(sb, value), 
			"NewTowerEnterMedalEvent" => TryWriteRoot_Write_global_3A__3A_NewTowerEnterMedalEvent(sb, value), 
			"NoticeClickLogEvent" => TryWriteRoot_Write_global_3A__3A_NoticeClickLogEvent(sb, value), 
			"OnClickGachaScrollLogEvent" => TryWriteRoot_Write_global_3A__3A_OnClickGachaScrollLogEvent(sb, value), 
			"SdkPayGetServerBillEvent" => TryWriteRoot_Write_global_3A__3A_SdkPayGetServerBillEvent(sb, value), 
			"SolarSchoolFavorLevelUpLogData" => TryWriteRoot_Write_global_3A__3A_SolarSchoolFavorLevelUpLogData(sb, value), 
			_ => false, 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteBucket_10(StringBuilder sb, object value, string name)
	{
		return name switch
		{
			"ChronicleBranchQuestClickLogEvent" => TryWriteRoot_Write_global_3A__3A_ChronicleBranchQuestClickLogEvent(sb, value), 
			"CiacconaEnterMainViewLogEvent" => TryWriteRoot_Write_global_3A__3A_CiacconaEnterMainViewLogEvent(sb, value), 
			"GachaRecordClickLogEvent" => TryWriteRoot_Write_global_3A__3A_GachaRecordClickLogEvent(sb, value), 
			"GuessJokerExitSaveReport" => TryWriteRoot_Write_global_3A__3A_GuessJokerExitSaveReport(sb, value), 
			"KingShipLogEvent" => TryWriteRoot_Write_global_3A__3A_KingShipLogEvent(sb, value), 
			"LinkageClickGoEvent" => TryWriteRoot_Write_global_3A__3A_LinkageClickGoEvent(sb, value), 
			"MainLineProgressChapterEnterLogEvent" => TryWriteRoot_Write_global_3A__3A_MainLineProgressChapterEnterLogEvent(sb, value), 
			"NewPlayerAdventureJumpLogEvent" => TryWriteRoot_Write_global_3A__3A_NewPlayerAdventureJumpLogEvent(sb, value), 
			"OnConfirmGachaSelectionLogEvent" => TryWriteRoot_Write_global_3A__3A_OnConfirmGachaSelectionLogEvent(sb, value), 
			"PhantomDiscardPlanRecycleReport" => TryWriteRoot_Write_global_3A__3A_PhantomDiscardPlanRecycleReport(sb, value), 
			"RoleSkillReportLog" => TryWriteRoot_Write_global_3A__3A_RoleSkillReportLog(sb, value), 
			"RoleSpineButtonClickLogEvent" => TryWriteRoot_Write_global_3A__3A_RoleSpineButtonClickLogEvent(sb, value), 
			"SettingMenuLogEvent" => TryWriteRoot_Write_global_3A__3A_SettingMenuLogEvent(sb, value), 
			"SolarSchoolQuestNodeLogData" => TryWriteRoot_Write_global_3A__3A_SolarSchoolQuestNodeLogData(sb, value), 
			"TriggerBuffDamageRecord" => TryWriteRoot_Write_global_3A__3A_TriggerBuffDamageRecord(sb, value), 
			_ => false, 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteBucket_11(StringBuilder sb, object value, string name)
	{
		return name switch
		{
			"ActivityPreheatLogData" => TryWriteRoot_Write_global_3A__3A_ActivityPreheatLogData(sb, value), 
			"CustomServiceLogEvent" => TryWriteRoot_Write_global_3A__3A_CustomServiceLogEvent(sb, value), 
			"DirectTrainGotoQuestLogEvent" => TryWriteRoot_Write_global_3A__3A_DirectTrainGotoQuestLogEvent(sb, value), 
			"ElevatorUsedRecord" => TryWriteRoot_Write_global_3A__3A_ElevatorUsedRecord(sb, value), 
			"LifePointDrawLogEvent" => TryWriteRoot_Write_global_3A__3A_LifePointDrawLogEvent(sb, value), 
			"MainLineProgressUnlockJumpLogEvent" => TryWriteRoot_Write_global_3A__3A_MainLineProgressUnlockJumpLogEvent(sb, value), 
			"MechaChangeLogData" => TryWriteRoot_Write_global_3A__3A_MechaChangeLogData(sb, value), 
			"MotorcycleMusicPlayLogEvent" => TryWriteRoot_Write_global_3A__3A_MotorcycleMusicPlayLogEvent(sb, value), 
			"OnClickFunctionViewButtonLogEvent" => TryWriteRoot_Write_global_3A__3A_OnClickFunctionViewButtonLogEvent(sb, value), 
			"PreDownloadDownloadNoSpaceBeforeStartRecord" => TryWriteRoot_Write_global_3A__3A_PreDownloadDownloadNoSpaceBeforeStartRecord(sb, value), 
			"QuestTreeEnterLogEvent" => TryWriteRoot_Write_global_3A__3A_QuestTreeEnterLogEvent(sb, value), 
			"QuestTreeJumpLogEvent" => TryWriteRoot_Write_global_3A__3A_QuestTreeJumpLogEvent(sb, value), 
			"SolarSchoolSkipClickLogData" => TryWriteRoot_Write_global_3A__3A_SolarSchoolSkipClickLogData(sb, value), 
			"SolarSchoolStageSettleLogData" => TryWriteRoot_Write_global_3A__3A_SolarSchoolStageSettleLogData(sb, value), 
			"SubPackageClearSpaceFinishLogEvent" => TryWriteRoot_Write_global_3A__3A_SubPackageClearSpaceFinishLogEvent(sb, value), 
			"TetrisGameFinishLogEvent" => TryWriteRoot_Write_global_3A__3A_TetrisGameFinishLogEvent(sb, value), 
			_ => false, 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteBucket_12(StringBuilder sb, object value, string name)
	{
		return name switch
		{
			"ActivityTabViewOpenLogData" => TryWriteRoot_Write_global_3A__3A_ActivityTabViewOpenLogData(sb, value), 
			"AntiCheatBundleData" => TryWriteRoot_Write_global_3A__3A_AntiCheatBundleData(sb, value), 
			"ExploreToolEquipLogData" => TryWriteRoot_Write_global_3A__3A_ExploreToolEquipLogData(sb, value), 
			"ExploreToolSwitchLogData" => TryWriteRoot_Write_global_3A__3A_ExploreToolSwitchLogData(sb, value), 
			"MobileResCleanUpFinishLogEvent" => TryWriteRoot_Write_global_3A__3A_MobileResCleanUpFinishLogEvent(sb, value), 
			"OnClickRechargeItemLogEvent" => TryWriteRoot_Write_global_3A__3A_OnClickRechargeItemLogEvent(sb, value), 
			"PhantomDiscardPlanShareReport" => TryWriteRoot_Write_global_3A__3A_PhantomDiscardPlanShareReport(sb, value), 
			"PlayerCommonLogData1" => TryWriteRoot_Write_global_3A__3A_PlayerCommonLogData1(sb, value), 
			"RoleSkillTreeLogEvent" => TryWriteRoot_Write_global_3A__3A_RoleSkillTreeLogEvent(sb, value), 
			"SheriffQuestLogEvent" => TryWriteRoot_Write_global_3A__3A_SheriffQuestLogEvent(sb, value), 
			"WuWaGoGameplayFinishEvent" => TryWriteRoot_Write_global_3A__3A_WuWaGoGameplayFinishEvent(sb, value), 
			_ => false, 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteBucket_13(StringBuilder sb, object value, string name)
	{
		return name switch
		{
			"AberrantWeatherLockLogData" => TryWriteRoot_Write_global_3A__3A_AberrantWeatherLockLogData(sb, value), 
			"ActivityGotoClickLogData" => TryWriteRoot_Write_global_3A__3A_ActivityGotoClickLogData(sb, value), 
			"ActivityRecallLogData" => TryWriteRoot_Write_global_3A__3A_ActivityRecallLogData(sb, value), 
			"AutoShowParallelDownloadConfirmBox" => TryWriteRoot_Write_global_3A__3A_AutoShowParallelDownloadConfirmBox(sb, value), 
			"DrinksGameplayResultLogEvent" => TryWriteRoot_Write_global_3A__3A_DrinksGameplayResultLogEvent(sb, value), 
			"ExploreToolUseLogData" => TryWriteRoot_Write_global_3A__3A_ExploreToolUseLogData(sb, value), 
			"FindSunSpiritStartLogEvent" => TryWriteRoot_Write_global_3A__3A_FindSunSpiritStartLogEvent(sb, value), 
			"FurnitureDesignLogEvent" => TryWriteRoot_Write_global_3A__3A_FurnitureDesignLogEvent(sb, value), 
			"HoldHandSitDownLogEvent" => TryWriteRoot_Write_global_3A__3A_HoldHandSitDownLogEvent(sb, value), 
			"OnClickFunctionItemLogEvent" => TryWriteRoot_Write_global_3A__3A_OnClickFunctionItemLogEvent(sb, value), 
			"OnClickGachaTryRoleLogEvent" => TryWriteRoot_Write_global_3A__3A_OnClickGachaTryRoleLogEvent(sb, value), 
			"PeriodicActivityRewardAppearReport" => TryWriteRoot_Write_global_3A__3A_PeriodicActivityRewardAppearReport(sb, value), 
			"PreDownloadDownloadModeSuccessRecord" => TryWriteRoot_Write_global_3A__3A_PreDownloadDownloadModeSuccessRecord(sb, value), 
			"PreDownloadPauseRecord" => TryWriteRoot_Write_global_3A__3A_PreDownloadPauseRecord(sb, value), 
			"SheriffReasoningCompleteEvent" => TryWriteRoot_Write_global_3A__3A_SheriffReasoningCompleteEvent(sb, value), 
			"SubPackageDownLoadLogEvent" => TryWriteRoot_Write_global_3A__3A_SubPackageDownLoadLogEvent(sb, value), 
			"UiInteractChatLogEvent" => TryWriteRoot_Write_global_3A__3A_UiInteractChatLogEvent(sb, value), 
			"WeeklyChallengeRedClearLogEvent" => TryWriteRoot_Write_global_3A__3A_WeeklyChallengeRedClearLogEvent(sb, value), 
			"WuWaGoGameplayEnterEvent" => TryWriteRoot_Write_global_3A__3A_WuWaGoGameplayEnterEvent(sb, value), 
			_ => false, 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteBucket_14(StringBuilder sb, object value, string name)
	{
		return name switch
		{
			"ActivityLockConditionClickLogData" => TryWriteRoot_Write_global_3A__3A_ActivityLockConditionClickLogData(sb, value), 
			"ActivityPreWarmOpenLogEvent" => TryWriteRoot_Write_global_3A__3A_ActivityPreWarmOpenLogEvent(sb, value), 
			"AdviceWatchLogData" => TryWriteRoot_Write_global_3A__3A_AdviceWatchLogData(sb, value), 
			"BabelTowerRankChangeEvent" => TryWriteRoot_Write_global_3A__3A_BabelTowerRankChangeEvent(sb, value), 
			"GamepadActiveEvent" => TryWriteRoot_Write_global_3A__3A_GamepadActiveEvent(sb, value), 
			"InstFightStartRecord" => TryWriteRoot_Write_global_3A__3A_InstFightStartRecord(sb, value), 
			"MessageDecodeData" => TryWriteRoot_Write_global_3A__3A_MessageDecodeData(sb, value), 
			"NewTowerClickMedalSkipEvent" => TryWriteRoot_Write_global_3A__3A_NewTowerClickMedalSkipEvent(sb, value), 
			"RecallDownLoadDialogLogEvent" => TryWriteRoot_Write_global_3A__3A_RecallDownLoadDialogLogEvent(sb, value), 
			"RoleDevLogEvent" => TryWriteRoot_Write_global_3A__3A_RoleDevLogEvent(sb, value), 
			"SettingMenuLogData" => TryWriteRoot_Write_global_3A__3A_SettingMenuLogData(sb, value), 
			"SolarSchoolQuestLogData" => TryWriteRoot_Write_global_3A__3A_SolarSchoolQuestLogData(sb, value), 
			"SubPackageKeySubPackageLogEvent" => TryWriteRoot_Write_global_3A__3A_SubPackageKeySubPackageLogEvent(sb, value), 
			"TetrisRoundLogEvent" => TryWriteRoot_Write_global_3A__3A_TetrisRoundLogEvent(sb, value), 
			_ => false, 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteBucket_15(StringBuilder sb, object value, string name)
	{
		return name switch
		{
			"ActivityPreWarmStayLogEvent" => TryWriteRoot_Write_global_3A__3A_ActivityPreWarmStayLogEvent(sb, value), 
			"ActivityViewJumpClickLogData" => TryWriteRoot_Write_global_3A__3A_ActivityViewJumpClickLogData(sb, value), 
			"AreaTerminalOpenActivityLogEvent" => TryWriteRoot_Write_global_3A__3A_AreaTerminalOpenActivityLogEvent(sb, value), 
			"AreaTerminalOpenSettingsLogEvent" => TryWriteRoot_Write_global_3A__3A_AreaTerminalOpenSettingsLogEvent(sb, value), 
			"DownloadVideoResNotEnoughSpaceLogData" => TryWriteRoot_Write_global_3A__3A_DownloadVideoResNotEnoughSpaceLogData(sb, value), 
			"HoldHandEnterLogEvent" => TryWriteRoot_Write_global_3A__3A_HoldHandEnterLogEvent(sb, value), 
			"HoldHandExitLogEvent" => TryWriteRoot_Write_global_3A__3A_HoldHandExitLogEvent(sb, value), 
			"MainLineRewardActivityJumpResultLogEvent" => TryWriteRoot_Write_global_3A__3A_MainLineRewardActivityJumpResultLogEvent(sb, value), 
			"MechaHoverLogData" => TryWriteRoot_Write_global_3A__3A_MechaHoverLogData(sb, value), 
			"MotorDriftLogEvent" => TryWriteRoot_Write_global_3A__3A_MotorDriftLogEvent(sb, value), 
			"NewTowerClickMedalEvent" => TryWriteRoot_Write_global_3A__3A_NewTowerClickMedalEvent(sb, value), 
			"OnClickPayShopTabLogEvent" => TryWriteRoot_Write_global_3A__3A_OnClickPayShopTabLogEvent(sb, value), 
			"ReconvProcessLink" => TryWriteRoot_Write_global_3A__3A_ReconvProcessLink(sb, value), 
			"RoleStateRecord" => TryWriteRoot_Write_global_3A__3A_RoleStateRecord(sb, value), 
			_ => false, 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_DartsGameThrowSettleLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(DartsGameThrowSettleLogData))
		{
			return false;
		}
		Write_global_3A__3A_DartsGameThrowSettleLogData(sb, (DartsGameThrowSettleLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_DirectTrainOpenModuleLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(DirectTrainOpenModuleLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_DirectTrainOpenModuleLogEvent(sb, (DirectTrainOpenModuleLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_FindSunSpiritFinishLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(FindSunSpiritFinishLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_FindSunSpiritFinishLogEvent(sb, (FindSunSpiritFinishLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MatchThreeLevelEnterLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MatchThreeLevelEnterLogData))
		{
			return false;
		}
		Write_global_3A__3A_MatchThreeLevelEnterLogData(sb, (MatchThreeLevelEnterLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_NewTowerMedalShareEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(NewTowerMedalShareEvent))
		{
			return false;
		}
		Write_global_3A__3A_NewTowerMedalShareEvent(sb, (NewTowerMedalShareEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_PhantomDiscardPlanSmartDiscardConfirmReport(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(PhantomDiscardPlanSmartDiscardConfirmReport))
		{
			return false;
		}
		Write_global_3A__3A_PhantomDiscardPlanSmartDiscardConfirmReport(sb, (PhantomDiscardPlanSmartDiscardConfirmReport)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_RecallQuestClickLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(RecallQuestClickLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_RecallQuestClickLogEvent(sb, (RecallQuestClickLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ShareEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ShareEvent))
		{
			return false;
		}
		Write_global_3A__3A_ShareEvent(sb, (ShareEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ChronicleFunFactClickLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ChronicleFunFactClickLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_ChronicleFunFactClickLogEvent(sb, (ChronicleFunFactClickLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_FailSdkPayEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(FailSdkPayEvent))
		{
			return false;
		}
		Write_global_3A__3A_FailSdkPayEvent(sb, (FailSdkPayEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_FightPhotoDurationLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(FightPhotoDurationLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_FightPhotoDurationLogEvent(sb, (FightPhotoDurationLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_GolemHackingEndEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(GolemHackingEndEvent))
		{
			return false;
		}
		Write_global_3A__3A_GolemHackingEndEvent(sb, (GolemHackingEndEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_InstReactionLogRecord(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(InstReactionLogRecord))
		{
			return false;
		}
		Write_global_3A__3A_InstReactionLogRecord(sb, (InstReactionLogRecord)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MainLineProgressCountryClickLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MainLineProgressCountryClickLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_MainLineProgressCountryClickLogEvent(sb, (MainLineProgressCountryClickLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MotorSkillLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MotorSkillLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_MotorSkillLogEvent(sb, (MotorSkillLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_NewPlayerSupportEntranceClickLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(NewPlayerSupportEntranceClickLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_NewPlayerSupportEntranceClickLogEvent(sb, (NewPlayerSupportEntranceClickLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_NewTowerRewardPreviewEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(NewTowerRewardPreviewEvent))
		{
			return false;
		}
		Write_global_3A__3A_NewTowerRewardPreviewEvent(sb, (NewTowerRewardPreviewEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_OnClickBattlePassTabViewLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(OnClickBattlePassTabViewLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_OnClickBattlePassTabViewLogEvent(sb, (OnClickBattlePassTabViewLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_OnClickRecommendMechaSkinButtonLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(OnClickRecommendMechaSkinButtonLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_OnClickRecommendMechaSkinButtonLogEvent(sb, (OnClickRecommendMechaSkinButtonLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_PeriodicActivityRewardClearReport(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(PeriodicActivityRewardClearReport))
		{
			return false;
		}
		Write_global_3A__3A_PeriodicActivityRewardClearReport(sb, (PeriodicActivityRewardClearReport)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_PreDownloadEntranceRecord(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(PreDownloadEntranceRecord))
		{
			return false;
		}
		Write_global_3A__3A_PreDownloadEntranceRecord(sb, (PreDownloadEntranceRecord)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_AreaTerminalOpenLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(AreaTerminalOpenLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_AreaTerminalOpenLogEvent(sb, (AreaTerminalOpenLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_GolemHackingStartEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(GolemHackingStartEvent))
		{
			return false;
		}
		Write_global_3A__3A_GolemHackingStartEvent(sb, (GolemHackingStartEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MechaMusicPlayLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MechaMusicPlayLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_MechaMusicPlayLogEvent(sb, (MechaMusicPlayLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MonsterSkillReportLog(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MonsterSkillReportLog))
		{
			return false;
		}
		Write_global_3A__3A_MonsterSkillReportLog(sb, (MonsterSkillReportLog)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_RoleLangCustomSettingEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(RoleLangCustomSettingEvent))
		{
			return false;
		}
		Write_global_3A__3A_RoleLangCustomSettingEvent(sb, (RoleLangCustomSettingEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_TetrisStartLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(TetrisStartLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_TetrisStartLogEvent(sb, (TetrisStartLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_TotalTopUpVideoOpenLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(TotalTopUpVideoOpenLogData))
		{
			return false;
		}
		Write_global_3A__3A_TotalTopUpVideoOpenLogData(sb, (TotalTopUpVideoOpenLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_WeeklyChallengeEndTimeRefreshLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(WeeklyChallengeEndTimeRefreshLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_WeeklyChallengeEndTimeRefreshLogEvent(sb, (WeeklyChallengeEndTimeRefreshLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ActivityRecommendGotoLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ActivityRecommendGotoLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_ActivityRecommendGotoLogEvent(sb, (ActivityRecommendGotoLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_AdventureGuideBtnClickLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(AdventureGuideBtnClickLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_AdventureGuideBtnClickLogEvent(sb, (AdventureGuideBtnClickLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ChronicleBossClickLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ChronicleBossClickLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_ChronicleBossClickLogEvent(sb, (ChronicleBossClickLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ChronicleContentClickLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ChronicleContentClickLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_ChronicleContentClickLogEvent(sb, (ChronicleContentClickLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_DropCatchGameplayStartReport(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(DropCatchGameplayStartReport))
		{
			return false;
		}
		Write_global_3A__3A_DropCatchGameplayStartReport(sb, (DropCatchGameplayStartReport)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_GameInformationClickLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(GameInformationClickLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_GameInformationClickLogEvent(sb, (GameInformationClickLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_InstMonsterStateRecord(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(InstMonsterStateRecord))
		{
			return false;
		}
		Write_global_3A__3A_InstMonsterStateRecord(sb, (InstMonsterStateRecord)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_InstRoleStateRecord(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(InstRoleStateRecord))
		{
			return false;
		}
		Write_global_3A__3A_InstRoleStateRecord(sb, (InstRoleStateRecord)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_LoginProcessLink(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(LoginProcessLink))
		{
			return false;
		}
		Write_global_3A__3A_LoginProcessLink(sb, (LoginProcessLink)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MatchThreeLevelSettleLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MatchThreeLevelSettleLogData))
		{
			return false;
		}
		Write_global_3A__3A_MatchThreeLevelSettleLogData(sb, (MatchThreeLevelSettleLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MechaSceneChangeLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MechaSceneChangeLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_MechaSceneChangeLogEvent(sb, (MechaSceneChangeLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_OnOpenGiftPackageDetailsViewLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(OnOpenGiftPackageDetailsViewLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_OnOpenGiftPackageDetailsViewLogEvent(sb, (OnOpenGiftPackageDetailsViewLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_OnOpenPhoneViewLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(OnOpenPhoneViewLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_OnOpenPhoneViewLogEvent(sb, (OnOpenPhoneViewLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_PeriodicActivityRedClearReport(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(PeriodicActivityRedClearReport))
		{
			return false;
		}
		Write_global_3A__3A_PeriodicActivityRedClearReport(sb, (PeriodicActivityRedClearReport)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_PhantomArenaDeckUpdateEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(PhantomArenaDeckUpdateEvent))
		{
			return false;
		}
		Write_global_3A__3A_PhantomArenaDeckUpdateEvent(sb, (PhantomArenaDeckUpdateEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_PhonographPlayLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(PhonographPlayLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_PhonographPlayLogEvent(sb, (PhonographPlayLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_RoleDevelopSkillRecommendClickLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(RoleDevelopSkillRecommendClickLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_RoleDevelopSkillRecommendClickLogEvent(sb, (RoleDevelopSkillRecommendClickLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_SolarSchoolImportantAttrSelectLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(SolarSchoolImportantAttrSelectLogData))
		{
			return false;
		}
		Write_global_3A__3A_SolarSchoolImportantAttrSelectLogData(sb, (SolarSchoolImportantAttrSelectLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_SolarSchoolItemGetLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(SolarSchoolItemGetLogData))
		{
			return false;
		}
		Write_global_3A__3A_SolarSchoolItemGetLogData(sb, (SolarSchoolItemGetLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_Team3DSwitchLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(Team3DSwitchLogData))
		{
			return false;
		}
		Write_global_3A__3A_Team3DSwitchLogData(sb, (Team3DSwitchLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_UiInteractRouletteLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(UiInteractRouletteLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_UiInteractRouletteLogEvent(sb, (UiInteractRouletteLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_AntiCheatHeartbeatData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(AntiCheatHeartbeatData))
		{
			return false;
		}
		Write_global_3A__3A_AntiCheatHeartbeatData(sb, (AntiCheatHeartbeatData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_AreaTerminalActivitySkipLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(AreaTerminalActivitySkipLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_AreaTerminalActivitySkipLogEvent(sb, (AreaTerminalActivitySkipLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_BirthdaySelectRoleEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(BirthdaySelectRoleEvent))
		{
			return false;
		}
		Write_global_3A__3A_BirthdaySelectRoleEvent(sb, (BirthdaySelectRoleEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_DeathRecord(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(DeathRecord))
		{
			return false;
		}
		Write_global_3A__3A_DeathRecord(sb, (DeathRecord)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_DownloadVideoResLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(DownloadVideoResLogData))
		{
			return false;
		}
		Write_global_3A__3A_DownloadVideoResLogData(sb, (DownloadVideoResLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_LinkageSwitchModuleEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(LinkageSwitchModuleEvent))
		{
			return false;
		}
		Write_global_3A__3A_LinkageSwitchModuleEvent(sb, (LinkageSwitchModuleEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MailJumpLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MailJumpLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_MailJumpLogEvent(sb, (MailJumpLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MechaUseTrickSkillLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MechaUseTrickSkillLogData))
		{
			return false;
		}
		Write_global_3A__3A_MechaUseTrickSkillLogData(sb, (MechaUseTrickSkillLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MoonChasingSource(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MoonChasingSource))
		{
			return false;
		}
		Write_global_3A__3A_MoonChasingSource(sb, (MoonChasingSource)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MotorSummonGetOnLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MotorSummonGetOnLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_MotorSummonGetOnLogEvent(sb, (MotorSummonGetOnLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ParallelDownloadConfirmBoxOperation(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ParallelDownloadConfirmBoxOperation))
		{
			return false;
		}
		Write_global_3A__3A_ParallelDownloadConfirmBoxOperation(sb, (ParallelDownloadConfirmBoxOperation)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_PhantomDiscardPlanAutoDiscardFiveReport(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(PhantomDiscardPlanAutoDiscardFiveReport))
		{
			return false;
		}
		Write_global_3A__3A_PhantomDiscardPlanAutoDiscardFiveReport(sb, (PhantomDiscardPlanAutoDiscardFiveReport)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_QuestDiscoverLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(QuestDiscoverLogData))
		{
			return false;
		}
		Write_global_3A__3A_QuestDiscoverLogData(sb, (QuestDiscoverLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_QuestViewEnterLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(QuestViewEnterLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_QuestViewEnterLogEvent(sb, (QuestViewEnterLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_RoleSkillInputLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(RoleSkillInputLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_RoleSkillInputLogEvent(sb, (RoleSkillInputLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_SubPackageOutOfSpaceLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(SubPackageOutOfSpaceLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_SubPackageOutOfSpaceLogEvent(sb, (SubPackageOutOfSpaceLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ActivityRegressLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ActivityRegressLogData))
		{
			return false;
		}
		Write_global_3A__3A_ActivityRegressLogData(sb, (ActivityRegressLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ActivityViewOpenLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ActivityViewOpenLogData))
		{
			return false;
		}
		Write_global_3A__3A_ActivityViewOpenLogData(sb, (ActivityViewOpenLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_BirthdayRepeatEnterEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(BirthdayRepeatEnterEvent))
		{
			return false;
		}
		Write_global_3A__3A_BirthdayRepeatEnterEvent(sb, (BirthdayRepeatEnterEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ChronicleBranchQuestGotoLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ChronicleBranchQuestGotoLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_ChronicleBranchQuestGotoLogEvent(sb, (ChronicleBranchQuestGotoLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ChronicleExploreClickLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ChronicleExploreClickLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_ChronicleExploreClickLogEvent(sb, (ChronicleExploreClickLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_DartsGameStartLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(DartsGameStartLogData))
		{
			return false;
		}
		Write_global_3A__3A_DartsGameStartLogData(sb, (DartsGameStartLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_DrinksGameplayInviteLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(DrinksGameplayInviteLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_DrinksGameplayInviteLogEvent(sb, (DrinksGameplayInviteLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ExploreEntityLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ExploreEntityLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_ExploreEntityLogEvent(sb, (ExploreEntityLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MailBindClickEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MailBindClickEvent))
		{
			return false;
		}
		Write_global_3A__3A_MailBindClickEvent(sb, (MailBindClickEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MainLineRewardActivityGotoQuestLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MainLineRewardActivityGotoQuestLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_MainLineRewardActivityGotoQuestLogEvent(sb, (MainLineRewardActivityGotoQuestLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_OnClickGachaOperationLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(OnClickGachaOperationLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_OnClickGachaOperationLogEvent(sb, (OnClickGachaOperationLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_OnClickRecommendSkinButtonLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(OnClickRecommendSkinButtonLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_OnClickRecommendSkinButtonLogEvent(sb, (OnClickRecommendSkinButtonLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_PlayerCommonLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(PlayerCommonLogData))
		{
			return false;
		}
		Write_global_3A__3A_PlayerCommonLogData(sb, (PlayerCommonLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_QuestTreeClickAcceptableLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(QuestTreeClickAcceptableLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_QuestTreeClickAcceptableLogEvent(sb, (QuestTreeClickAcceptableLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_QuestTreeClickLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(QuestTreeClickLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_QuestTreeClickLogEvent(sb, (QuestTreeClickLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ReactionLogRecord(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ReactionLogRecord))
		{
			return false;
		}
		Write_global_3A__3A_ReactionLogRecord(sb, (ReactionLogRecord)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_RedNameMonsterEnterBattleLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(RedNameMonsterEnterBattleLogData))
		{
			return false;
		}
		Write_global_3A__3A_RedNameMonsterEnterBattleLogData(sb, (RedNameMonsterEnterBattleLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_SdkStartReview(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(SdkStartReview))
		{
			return false;
		}
		Write_global_3A__3A_SdkStartReview(sb, (SdkStartReview)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_SolarSchoolInfluenceJoinLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(SolarSchoolInfluenceJoinLogData))
		{
			return false;
		}
		Write_global_3A__3A_SolarSchoolInfluenceJoinLogData(sb, (SolarSchoolInfluenceJoinLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_AberrantWeatherSwitchEntranceLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(AberrantWeatherSwitchEntranceLogData))
		{
			return false;
		}
		Write_global_3A__3A_AberrantWeatherSwitchEntranceLogData(sb, (AberrantWeatherSwitchEntranceLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ActivityFinishSinkLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ActivityFinishSinkLogData))
		{
			return false;
		}
		Write_global_3A__3A_ActivityFinishSinkLogData(sb, (ActivityFinishSinkLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_BabelTowerEnterSelectionLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(BabelTowerEnterSelectionLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_BabelTowerEnterSelectionLogEvent(sb, (BabelTowerEnterSelectionLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_BattleEndLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(BattleEndLogData))
		{
			return false;
		}
		Write_global_3A__3A_BattleEndLogData(sb, (BattleEndLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ChronicleBranchQuestUnlockClickLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ChronicleBranchQuestUnlockClickLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_ChronicleBranchQuestUnlockClickLogEvent(sb, (ChronicleBranchQuestUnlockClickLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_CommonLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(CommonLogData))
		{
			return false;
		}
		Write_global_3A__3A_CommonLogData(sb, (CommonLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_DartsGameFinishLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(DartsGameFinishLogData))
		{
			return false;
		}
		Write_global_3A__3A_DartsGameFinishLogData(sb, (DartsGameFinishLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_DefaultFilterLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(DefaultFilterLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_DefaultFilterLogEvent(sb, (DefaultFilterLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_DropCatchGameplayEndReport(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(DropCatchGameplayEndReport))
		{
			return false;
		}
		Write_global_3A__3A_DropCatchGameplayEndReport(sb, (DropCatchGameplayEndReport)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ExploreToolItemUseLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ExploreToolItemUseLogData))
		{
			return false;
		}
		Write_global_3A__3A_ExploreToolItemUseLogData(sb, (ExploreToolItemUseLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_FightPhotoTakePhotoLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(FightPhotoTakePhotoLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_FightPhotoTakePhotoLogEvent(sb, (FightPhotoTakePhotoLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_FightPhotoTimeDilationLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(FightPhotoTimeDilationLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_FightPhotoTimeDilationLogEvent(sb, (FightPhotoTimeDilationLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_FurnitureSaveLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(FurnitureSaveLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_FurnitureSaveLogEvent(sb, (FurnitureSaveLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_InstMonsterSkillReportLog(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(InstMonsterSkillReportLog))
		{
			return false;
		}
		Write_global_3A__3A_InstMonsterSkillReportLog(sb, (InstMonsterSkillReportLog)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_InstRoleSkillReportLog(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(InstRoleSkillReportLog))
		{
			return false;
		}
		Write_global_3A__3A_InstRoleSkillReportLog(sb, (InstRoleSkillReportLog)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MainLineProgressBadgeClickLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MainLineProgressBadgeClickLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_MainLineProgressBadgeClickLogEvent(sb, (MainLineProgressBadgeClickLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MechaScoreFinishLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MechaScoreFinishLogData))
		{
			return false;
		}
		Write_global_3A__3A_MechaScoreFinishLogData(sb, (MechaScoreFinishLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_OnBattlePassOperationLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(OnBattlePassOperationLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_OnBattlePassOperationLogEvent(sb, (OnBattlePassOperationLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_OnClickAddCurrencyLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(OnClickAddCurrencyLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_OnClickAddCurrencyLogEvent(sb, (OnClickAddCurrencyLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_PhantomDiscardLockPlanReport(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(PhantomDiscardLockPlanReport))
		{
			return false;
		}
		Write_global_3A__3A_PhantomDiscardLockPlanReport(sb, (PhantomDiscardLockPlanReport)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_SuccessSdkPayEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(SuccessSdkPayEvent))
		{
			return false;
		}
		Write_global_3A__3A_SuccessSdkPayEvent(sb, (SuccessSdkPayEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_UiInteractSpaceKeyLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(UiInteractSpaceKeyLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_UiInteractSpaceKeyLogEvent(sb, (UiInteractSpaceKeyLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_WeeklyChallengeGoToClickLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(WeeklyChallengeGoToClickLogData))
		{
			return false;
		}
		Write_global_3A__3A_WeeklyChallengeGoToClickLogData(sb, (WeeklyChallengeGoToClickLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_InstFightEndRecord(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(InstFightEndRecord))
		{
			return false;
		}
		Write_global_3A__3A_InstFightEndRecord(sb, (InstFightEndRecord)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MobileResCleanUpLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MobileResCleanUpLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_MobileResCleanUpLogEvent(sb, (MobileResCleanUpLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MonsterStateRecord(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MonsterStateRecord))
		{
			return false;
		}
		Write_global_3A__3A_MonsterStateRecord(sb, (MonsterStateRecord)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MotorFirstSightLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MotorFirstSightLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_MotorFirstSightLogEvent(sb, (MotorFirstSightLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_NextVersionContentLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(NextVersionContentLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_NextVersionContentLogEvent(sb, (NextVersionContentLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_OnClickPayShopItemLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(OnClickPayShopItemLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_OnClickPayShopItemLogEvent(sb, (OnClickPayShopItemLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_OnClickShortMessageLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(OnClickShortMessageLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_OnClickShortMessageLogEvent(sb, (OnClickShortMessageLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_OnSelectShortMessageLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(OnSelectShortMessageLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_OnSelectShortMessageLogEvent(sb, (OnSelectShortMessageLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_PeriodicActivityRedAppearReport(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(PeriodicActivityRedAppearReport))
		{
			return false;
		}
		Write_global_3A__3A_PeriodicActivityRedAppearReport(sb, (PeriodicActivityRedAppearReport)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_PlayFlowLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(PlayFlowLogData))
		{
			return false;
		}
		Write_global_3A__3A_PlayFlowLogData(sb, (PlayFlowLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_RedNameMonsterBtnClickLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(RedNameMonsterBtnClickLogData))
		{
			return false;
		}
		Write_global_3A__3A_RedNameMonsterBtnClickLogData(sb, (RedNameMonsterBtnClickLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_StartSdkPayEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(StartSdkPayEvent))
		{
			return false;
		}
		Write_global_3A__3A_StartSdkPayEvent(sb, (StartSdkPayEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_TetrisResultLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(TetrisResultLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_TetrisResultLogEvent(sb, (TetrisResultLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ArtemisLevelUnlockLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ArtemisLevelUnlockLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_ArtemisLevelUnlockLogEvent(sb, (ArtemisLevelUnlockLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ClickTermExplanationEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ClickTermExplanationEvent))
		{
			return false;
		}
		Write_global_3A__3A_ClickTermExplanationEvent(sb, (ClickTermExplanationEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_InitialMobileResCleanUpViewLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(InitialMobileResCleanUpViewLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_InitialMobileResCleanUpViewLogEvent(sb, (InitialMobileResCleanUpViewLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_OnClickActivityCategorytab(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(OnClickActivityCategorytab))
		{
			return false;
		}
		Write_global_3A__3A_OnClickActivityCategorytab(sb, (OnClickActivityCategorytab)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_OnJumpInShortMessageLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(OnJumpInShortMessageLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_OnJumpInShortMessageLogEvent(sb, (OnJumpInShortMessageLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_PhantomDiscardPlanSmartDiscardReport(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(PhantomDiscardPlanSmartDiscardReport))
		{
			return false;
		}
		Write_global_3A__3A_PhantomDiscardPlanSmartDiscardReport(sb, (PhantomDiscardPlanSmartDiscardReport)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_PhotographTakePhotoLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(PhotographTakePhotoLogData))
		{
			return false;
		}
		Write_global_3A__3A_PhotographTakePhotoLogData(sb, (PhotographTakePhotoLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_PhotographerLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(PhotographerLogData))
		{
			return false;
		}
		Write_global_3A__3A_PhotographerLogData(sb, (PhotographerLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_PreDownloadDownloadModeSwitchRecord(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(PreDownloadDownloadModeSwitchRecord))
		{
			return false;
		}
		Write_global_3A__3A_PreDownloadDownloadModeSwitchRecord(sb, (PreDownloadDownloadModeSwitchRecord)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ShipTowerSwitch(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ShipTowerSwitch))
		{
			return false;
		}
		Write_global_3A__3A_ShipTowerSwitch(sb, (ShipTowerSwitch)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_SplashScreenLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(SplashScreenLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_SplashScreenLogEvent(sb, (SplashScreenLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_SubPackageClearSpaceLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(SubPackageClearSpaceLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_SubPackageClearSpaceLogEvent(sb, (SubPackageClearSpaceLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_TetrisGameTriggerLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(TetrisGameTriggerLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_TetrisGameTriggerLogEvent(sb, (TetrisGameTriggerLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_BattleStartLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(BattleStartLogData))
		{
			return false;
		}
		Write_global_3A__3A_BattleStartLogData(sb, (BattleStartLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_EnterViewWithTermsEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(EnterViewWithTermsEvent))
		{
			return false;
		}
		Write_global_3A__3A_EnterViewWithTermsEvent(sb, (EnterViewWithTermsEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_HangUpTimeLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(HangUpTimeLogData))
		{
			return false;
		}
		Write_global_3A__3A_HangUpTimeLogData(sb, (HangUpTimeLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MailBindJumpToWebViewEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MailBindJumpToWebViewEvent))
		{
			return false;
		}
		Write_global_3A__3A_MailBindJumpToWebViewEvent(sb, (MailBindJumpToWebViewEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_NewTowerEnterMedalEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(NewTowerEnterMedalEvent))
		{
			return false;
		}
		Write_global_3A__3A_NewTowerEnterMedalEvent(sb, (NewTowerEnterMedalEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_NoticeClickLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(NoticeClickLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_NoticeClickLogEvent(sb, (NoticeClickLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_OnClickGachaScrollLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(OnClickGachaScrollLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_OnClickGachaScrollLogEvent(sb, (OnClickGachaScrollLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_SdkPayGetServerBillEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(SdkPayGetServerBillEvent))
		{
			return false;
		}
		Write_global_3A__3A_SdkPayGetServerBillEvent(sb, (SdkPayGetServerBillEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_SolarSchoolFavorLevelUpLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(SolarSchoolFavorLevelUpLogData))
		{
			return false;
		}
		Write_global_3A__3A_SolarSchoolFavorLevelUpLogData(sb, (SolarSchoolFavorLevelUpLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ChronicleBranchQuestClickLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ChronicleBranchQuestClickLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_ChronicleBranchQuestClickLogEvent(sb, (ChronicleBranchQuestClickLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_CiacconaEnterMainViewLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(CiacconaEnterMainViewLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_CiacconaEnterMainViewLogEvent(sb, (CiacconaEnterMainViewLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_GachaRecordClickLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(GachaRecordClickLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_GachaRecordClickLogEvent(sb, (GachaRecordClickLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_GuessJokerExitSaveReport(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(GuessJokerExitSaveReport))
		{
			return false;
		}
		Write_global_3A__3A_GuessJokerExitSaveReport(sb, (GuessJokerExitSaveReport)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_KingShipLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(KingShipLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_KingShipLogEvent(sb, (KingShipLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_LinkageClickGoEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(LinkageClickGoEvent))
		{
			return false;
		}
		Write_global_3A__3A_LinkageClickGoEvent(sb, (LinkageClickGoEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MainLineProgressChapterEnterLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MainLineProgressChapterEnterLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_MainLineProgressChapterEnterLogEvent(sb, (MainLineProgressChapterEnterLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_NewPlayerAdventureJumpLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(NewPlayerAdventureJumpLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_NewPlayerAdventureJumpLogEvent(sb, (NewPlayerAdventureJumpLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_OnConfirmGachaSelectionLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(OnConfirmGachaSelectionLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_OnConfirmGachaSelectionLogEvent(sb, (OnConfirmGachaSelectionLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_PhantomDiscardPlanRecycleReport(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(PhantomDiscardPlanRecycleReport))
		{
			return false;
		}
		Write_global_3A__3A_PhantomDiscardPlanRecycleReport(sb, (PhantomDiscardPlanRecycleReport)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_RoleSkillReportLog(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(RoleSkillReportLog))
		{
			return false;
		}
		Write_global_3A__3A_RoleSkillReportLog(sb, (RoleSkillReportLog)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_RoleSpineButtonClickLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(RoleSpineButtonClickLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_RoleSpineButtonClickLogEvent(sb, (RoleSpineButtonClickLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_SettingMenuLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(SettingMenuLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_SettingMenuLogEvent(sb, (SettingMenuLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_SolarSchoolQuestNodeLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(SolarSchoolQuestNodeLogData))
		{
			return false;
		}
		Write_global_3A__3A_SolarSchoolQuestNodeLogData(sb, (SolarSchoolQuestNodeLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_TriggerBuffDamageRecord(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(TriggerBuffDamageRecord))
		{
			return false;
		}
		Write_global_3A__3A_TriggerBuffDamageRecord(sb, (TriggerBuffDamageRecord)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ActivityPreheatLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ActivityPreheatLogData))
		{
			return false;
		}
		Write_global_3A__3A_ActivityPreheatLogData(sb, (ActivityPreheatLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_CustomServiceLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(CustomServiceLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_CustomServiceLogEvent(sb, (CustomServiceLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_DirectTrainGotoQuestLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(DirectTrainGotoQuestLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_DirectTrainGotoQuestLogEvent(sb, (DirectTrainGotoQuestLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ElevatorUsedRecord(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ElevatorUsedRecord))
		{
			return false;
		}
		Write_global_3A__3A_ElevatorUsedRecord(sb, (ElevatorUsedRecord)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_LifePointDrawLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(LifePointDrawLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_LifePointDrawLogEvent(sb, (LifePointDrawLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MainLineProgressUnlockJumpLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MainLineProgressUnlockJumpLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_MainLineProgressUnlockJumpLogEvent(sb, (MainLineProgressUnlockJumpLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MechaChangeLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MechaChangeLogData))
		{
			return false;
		}
		Write_global_3A__3A_MechaChangeLogData(sb, (MechaChangeLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MotorcycleMusicPlayLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MotorcycleMusicPlayLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_MotorcycleMusicPlayLogEvent(sb, (MotorcycleMusicPlayLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_OnClickFunctionViewButtonLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(OnClickFunctionViewButtonLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_OnClickFunctionViewButtonLogEvent(sb, (OnClickFunctionViewButtonLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_PreDownloadDownloadNoSpaceBeforeStartRecord(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(PreDownloadDownloadNoSpaceBeforeStartRecord))
		{
			return false;
		}
		Write_global_3A__3A_PreDownloadDownloadNoSpaceBeforeStartRecord(sb, (PreDownloadDownloadNoSpaceBeforeStartRecord)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_QuestTreeEnterLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(QuestTreeEnterLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_QuestTreeEnterLogEvent(sb, (QuestTreeEnterLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_QuestTreeJumpLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(QuestTreeJumpLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_QuestTreeJumpLogEvent(sb, (QuestTreeJumpLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_SolarSchoolSkipClickLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(SolarSchoolSkipClickLogData))
		{
			return false;
		}
		Write_global_3A__3A_SolarSchoolSkipClickLogData(sb, (SolarSchoolSkipClickLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_SolarSchoolStageSettleLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(SolarSchoolStageSettleLogData))
		{
			return false;
		}
		Write_global_3A__3A_SolarSchoolStageSettleLogData(sb, (SolarSchoolStageSettleLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_SubPackageClearSpaceFinishLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(SubPackageClearSpaceFinishLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_SubPackageClearSpaceFinishLogEvent(sb, (SubPackageClearSpaceFinishLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_TetrisGameFinishLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(TetrisGameFinishLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_TetrisGameFinishLogEvent(sb, (TetrisGameFinishLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ActivityTabViewOpenLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ActivityTabViewOpenLogData))
		{
			return false;
		}
		Write_global_3A__3A_ActivityTabViewOpenLogData(sb, (ActivityTabViewOpenLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_AntiCheatBundleData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(AntiCheatBundleData))
		{
			return false;
		}
		Write_global_3A__3A_AntiCheatBundleData(sb, (AntiCheatBundleData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ExploreToolEquipLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ExploreToolEquipLogData))
		{
			return false;
		}
		Write_global_3A__3A_ExploreToolEquipLogData(sb, (ExploreToolEquipLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ExploreToolSwitchLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ExploreToolSwitchLogData))
		{
			return false;
		}
		Write_global_3A__3A_ExploreToolSwitchLogData(sb, (ExploreToolSwitchLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MobileResCleanUpFinishLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MobileResCleanUpFinishLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_MobileResCleanUpFinishLogEvent(sb, (MobileResCleanUpFinishLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_OnClickRechargeItemLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(OnClickRechargeItemLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_OnClickRechargeItemLogEvent(sb, (OnClickRechargeItemLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_PhantomDiscardPlanShareReport(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(PhantomDiscardPlanShareReport))
		{
			return false;
		}
		Write_global_3A__3A_PhantomDiscardPlanShareReport(sb, (PhantomDiscardPlanShareReport)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_PlayerCommonLogData1(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(PlayerCommonLogData1))
		{
			return false;
		}
		Write_global_3A__3A_PlayerCommonLogData1(sb, (PlayerCommonLogData1)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_RoleSkillTreeLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(RoleSkillTreeLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_RoleSkillTreeLogEvent(sb, (RoleSkillTreeLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_SheriffQuestLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(SheriffQuestLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_SheriffQuestLogEvent(sb, (SheriffQuestLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_WuWaGoGameplayFinishEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(WuWaGoGameplayFinishEvent))
		{
			return false;
		}
		Write_global_3A__3A_WuWaGoGameplayFinishEvent(sb, (WuWaGoGameplayFinishEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_AberrantWeatherLockLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(AberrantWeatherLockLogData))
		{
			return false;
		}
		Write_global_3A__3A_AberrantWeatherLockLogData(sb, (AberrantWeatherLockLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ActivityGotoClickLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ActivityGotoClickLogData))
		{
			return false;
		}
		Write_global_3A__3A_ActivityGotoClickLogData(sb, (ActivityGotoClickLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ActivityRecallLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ActivityRecallLogData))
		{
			return false;
		}
		Write_global_3A__3A_ActivityRecallLogData(sb, (ActivityRecallLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_AutoShowParallelDownloadConfirmBox(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(AutoShowParallelDownloadConfirmBox))
		{
			return false;
		}
		Write_global_3A__3A_AutoShowParallelDownloadConfirmBox(sb, (AutoShowParallelDownloadConfirmBox)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_DrinksGameplayResultLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(DrinksGameplayResultLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_DrinksGameplayResultLogEvent(sb, (DrinksGameplayResultLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ExploreToolUseLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ExploreToolUseLogData))
		{
			return false;
		}
		Write_global_3A__3A_ExploreToolUseLogData(sb, (ExploreToolUseLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_FindSunSpiritStartLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(FindSunSpiritStartLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_FindSunSpiritStartLogEvent(sb, (FindSunSpiritStartLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_FurnitureDesignLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(FurnitureDesignLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_FurnitureDesignLogEvent(sb, (FurnitureDesignLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_HoldHandSitDownLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(HoldHandSitDownLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_HoldHandSitDownLogEvent(sb, (HoldHandSitDownLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_OnClickFunctionItemLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(OnClickFunctionItemLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_OnClickFunctionItemLogEvent(sb, (OnClickFunctionItemLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_OnClickGachaTryRoleLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(OnClickGachaTryRoleLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_OnClickGachaTryRoleLogEvent(sb, (OnClickGachaTryRoleLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_PeriodicActivityRewardAppearReport(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(PeriodicActivityRewardAppearReport))
		{
			return false;
		}
		Write_global_3A__3A_PeriodicActivityRewardAppearReport(sb, (PeriodicActivityRewardAppearReport)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_PreDownloadDownloadModeSuccessRecord(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(PreDownloadDownloadModeSuccessRecord))
		{
			return false;
		}
		Write_global_3A__3A_PreDownloadDownloadModeSuccessRecord(sb, (PreDownloadDownloadModeSuccessRecord)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_PreDownloadPauseRecord(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(PreDownloadPauseRecord))
		{
			return false;
		}
		Write_global_3A__3A_PreDownloadPauseRecord(sb, (PreDownloadPauseRecord)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_SheriffReasoningCompleteEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(SheriffReasoningCompleteEvent))
		{
			return false;
		}
		Write_global_3A__3A_SheriffReasoningCompleteEvent(sb, (SheriffReasoningCompleteEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_SubPackageDownLoadLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(SubPackageDownLoadLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_SubPackageDownLoadLogEvent(sb, (SubPackageDownLoadLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_UiInteractChatLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(UiInteractChatLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_UiInteractChatLogEvent(sb, (UiInteractChatLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_WeeklyChallengeRedClearLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(WeeklyChallengeRedClearLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_WeeklyChallengeRedClearLogEvent(sb, (WeeklyChallengeRedClearLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_WuWaGoGameplayEnterEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(WuWaGoGameplayEnterEvent))
		{
			return false;
		}
		Write_global_3A__3A_WuWaGoGameplayEnterEvent(sb, (WuWaGoGameplayEnterEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ActivityLockConditionClickLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ActivityLockConditionClickLogData))
		{
			return false;
		}
		Write_global_3A__3A_ActivityLockConditionClickLogData(sb, (ActivityLockConditionClickLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ActivityPreWarmOpenLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ActivityPreWarmOpenLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_ActivityPreWarmOpenLogEvent(sb, (ActivityPreWarmOpenLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_AdviceWatchLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(AdviceWatchLogData))
		{
			return false;
		}
		Write_global_3A__3A_AdviceWatchLogData(sb, (AdviceWatchLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_BabelTowerRankChangeEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(BabelTowerRankChangeEvent))
		{
			return false;
		}
		Write_global_3A__3A_BabelTowerRankChangeEvent(sb, (BabelTowerRankChangeEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_GamepadActiveEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(GamepadActiveEvent))
		{
			return false;
		}
		Write_global_3A__3A_GamepadActiveEvent(sb, (GamepadActiveEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_InstFightStartRecord(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(InstFightStartRecord))
		{
			return false;
		}
		Write_global_3A__3A_InstFightStartRecord(sb, (InstFightStartRecord)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MessageDecodeData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MessageDecodeData))
		{
			return false;
		}
		Write_global_3A__3A_MessageDecodeData(sb, (MessageDecodeData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_NewTowerClickMedalSkipEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(NewTowerClickMedalSkipEvent))
		{
			return false;
		}
		Write_global_3A__3A_NewTowerClickMedalSkipEvent(sb, (NewTowerClickMedalSkipEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_RecallDownLoadDialogLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(RecallDownLoadDialogLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_RecallDownLoadDialogLogEvent(sb, (RecallDownLoadDialogLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_RoleDevLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(RoleDevLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_RoleDevLogEvent(sb, (RoleDevLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_SettingMenuLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(SettingMenuLogData))
		{
			return false;
		}
		Write_global_3A__3A_SettingMenuLogData(sb, (SettingMenuLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_SolarSchoolQuestLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(SolarSchoolQuestLogData))
		{
			return false;
		}
		Write_global_3A__3A_SolarSchoolQuestLogData(sb, (SolarSchoolQuestLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_SubPackageKeySubPackageLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(SubPackageKeySubPackageLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_SubPackageKeySubPackageLogEvent(sb, (SubPackageKeySubPackageLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_TetrisRoundLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(TetrisRoundLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_TetrisRoundLogEvent(sb, (TetrisRoundLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ActivityPreWarmStayLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ActivityPreWarmStayLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_ActivityPreWarmStayLogEvent(sb, (ActivityPreWarmStayLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ActivityViewJumpClickLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ActivityViewJumpClickLogData))
		{
			return false;
		}
		Write_global_3A__3A_ActivityViewJumpClickLogData(sb, (ActivityViewJumpClickLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_AreaTerminalOpenActivityLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(AreaTerminalOpenActivityLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_AreaTerminalOpenActivityLogEvent(sb, (AreaTerminalOpenActivityLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_AreaTerminalOpenSettingsLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(AreaTerminalOpenSettingsLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_AreaTerminalOpenSettingsLogEvent(sb, (AreaTerminalOpenSettingsLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_DownloadVideoResNotEnoughSpaceLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(DownloadVideoResNotEnoughSpaceLogData))
		{
			return false;
		}
		Write_global_3A__3A_DownloadVideoResNotEnoughSpaceLogData(sb, (DownloadVideoResNotEnoughSpaceLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_HoldHandEnterLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(HoldHandEnterLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_HoldHandEnterLogEvent(sb, (HoldHandEnterLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_HoldHandExitLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(HoldHandExitLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_HoldHandExitLogEvent(sb, (HoldHandExitLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MainLineRewardActivityJumpResultLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MainLineRewardActivityJumpResultLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_MainLineRewardActivityJumpResultLogEvent(sb, (MainLineRewardActivityJumpResultLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MechaHoverLogData(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MechaHoverLogData))
		{
			return false;
		}
		Write_global_3A__3A_MechaHoverLogData(sb, (MechaHoverLogData)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_MotorDriftLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(MotorDriftLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_MotorDriftLogEvent(sb, (MotorDriftLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_NewTowerClickMedalEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(NewTowerClickMedalEvent))
		{
			return false;
		}
		Write_global_3A__3A_NewTowerClickMedalEvent(sb, (NewTowerClickMedalEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_OnClickPayShopTabLogEvent(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(OnClickPayShopTabLogEvent))
		{
			return false;
		}
		Write_global_3A__3A_OnClickPayShopTabLogEvent(sb, (OnClickPayShopTabLogEvent)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_ReconvProcessLink(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(ReconvProcessLink))
		{
			return false;
		}
		Write_global_3A__3A_ReconvProcessLink(sb, (ReconvProcessLink)value);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryWriteRoot_Write_global_3A__3A_RoleStateRecord(StringBuilder sb, object value)
	{
		if (value.GetType() != typeof(RoleStateRecord))
		{
			return false;
		}
		Write_global_3A__3A_RoleStateRecord(sb, (RoleStateRecord)value);
		return true;
	}

	private static void WriteDict_global_3A__3A_System_2E_Collections_2E_Generic_2E_Dictionary_3C_string_2C__20_int_3E_(StringBuilder sb, Dictionary<string, int> v)
	{
		sb.Append('{');
		bool flag = true;
		foreach (KeyValuePair<string, int> item in v)
		{
			if (!flag)
			{
				sb.Append(',');
			}
			flag = false;
			WriteString(sb, item.Key);
			sb.Append(':');
			WriteInteger(sb, item.Value);
		}
		sb.Append('}');
	}

	private static void WriteList_global_3A__3A_CSharpScript_2E_Game_2E_Module_2E_PhantomArena_2E_PhantomArenaReportCardInfo_5B__5D_(StringBuilder sb, PhantomArenaReportCardInfo[] v)
	{
		sb.Append('[');
		for (int i = 0; i < v.Length; i++)
		{
			if (i > 0)
			{
				sb.Append(',');
			}
			PhantomArenaReportCardInfo phantomArenaReportCardInfo = v[i];
			if (phantomArenaReportCardInfo == null)
			{
				sb.Append("null");
			}
			else
			{
				Write_global_3A__3A_CSharpScript_2E_Game_2E_Module_2E_PhantomArena_2E_PhantomArenaReportCardInfo(sb, phantomArenaReportCardInfo);
			}
		}
		sb.Append(']');
	}

	private static void WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_ActivityLogReportInfo_3E_(StringBuilder sb, List<ActivityLogReportInfo> v)
	{
		sb.Append('[');
		for (int i = 0; i < v.Count; i++)
		{
			if (i > 0)
			{
				sb.Append(',');
			}
			ActivityLogReportInfo activityLogReportInfo = v[i];
			if (activityLogReportInfo == null)
			{
				sb.Append("null");
			}
			else
			{
				Write_global_3A__3A_ActivityLogReportInfo(sb, activityLogReportInfo);
			}
		}
		sb.Append(']');
	}

	private static void WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_BuffSelectionData_3E_(StringBuilder sb, List<BuffSelectionData> v)
	{
		sb.Append('[');
		for (int i = 0; i < v.Count; i++)
		{
			if (i > 0)
			{
				sb.Append(',');
			}
			BuffSelectionData buffSelectionData = v[i];
			if (buffSelectionData == null)
			{
				sb.Append("null");
			}
			else
			{
				Write_global_3A__3A_BuffSelectionData(sb, buffSelectionData);
			}
		}
		sb.Append(']');
	}

	private static void WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_DeBuffSelectionData_3E_(StringBuilder sb, List<DeBuffSelectionData> v)
	{
		sb.Append('[');
		for (int i = 0; i < v.Count; i++)
		{
			if (i > 0)
			{
				sb.Append(',');
			}
			DeBuffSelectionData deBuffSelectionData = v[i];
			if (deBuffSelectionData == null)
			{
				sb.Append("null");
			}
			else
			{
				Write_global_3A__3A_DeBuffSelectionData(sb, deBuffSelectionData);
			}
		}
		sb.Append(']');
	}

	private static void WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_ExploreToolAuthorizationLogData_3E_(StringBuilder sb, List<ExploreToolAuthorizationLogData> v)
	{
		sb.Append('[');
		for (int i = 0; i < v.Count; i++)
		{
			if (i > 0)
			{
				sb.Append(',');
			}
			ExploreToolAuthorizationLogData exploreToolAuthorizationLogData = v[i];
			if (exploreToolAuthorizationLogData == null)
			{
				sb.Append("null");
			}
			else
			{
				Write_global_3A__3A_ExploreToolAuthorizationLogData(sb, exploreToolAuthorizationLogData);
			}
		}
		sb.Append(']');
	}

	private static void WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_FightPhotoTeamSkinData_3E_(StringBuilder sb, List<FightPhotoTeamSkinData> v)
	{
		sb.Append('[');
		for (int i = 0; i < v.Count; i++)
		{
			if (i > 0)
			{
				sb.Append(',');
			}
			FightPhotoTeamSkinData fightPhotoTeamSkinData = v[i];
			if (fightPhotoTeamSkinData == null)
			{
				sb.Append("null");
			}
			else
			{
				Write_global_3A__3A_FightPhotoTeamSkinData(sb, fightPhotoTeamSkinData);
			}
		}
		sb.Append(']');
	}

	private static void WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_FurniturePlaceDiffLogData_3E_(StringBuilder sb, List<FurniturePlaceDiffLogData> v)
	{
		sb.Append('[');
		for (int i = 0; i < v.Count; i++)
		{
			if (i > 0)
			{
				sb.Append(',');
			}
			FurniturePlaceDiffLogData furniturePlaceDiffLogData = v[i];
			if (furniturePlaceDiffLogData == null)
			{
				sb.Append("null");
			}
			else
			{
				Write_global_3A__3A_FurniturePlaceDiffLogData(sb, furniturePlaceDiffLogData);
			}
		}
		sb.Append(']');
	}

	private static void WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_FurniturePlaceLogData_3E_(StringBuilder sb, List<FurniturePlaceLogData> v)
	{
		sb.Append('[');
		for (int i = 0; i < v.Count; i++)
		{
			if (i > 0)
			{
				sb.Append(',');
			}
			FurniturePlaceLogData furniturePlaceLogData = v[i];
			if (furniturePlaceLogData == null)
			{
				sb.Append("null");
			}
			else
			{
				Write_global_3A__3A_FurniturePlaceLogData(sb, furniturePlaceLogData);
			}
		}
		sb.Append(']');
	}

	private static void WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_IUnitLogData_3E_(StringBuilder sb, List<IUnitLogData> v)
	{
		sb.Append('[');
		for (int i = 0; i < v.Count; i++)
		{
			if (i > 0)
			{
				sb.Append(',');
			}
			IUnitLogData unitLogData = v[i];
			if (unitLogData == null)
			{
				sb.Append("null");
			}
			else
			{
				Write_global_3A__3A_IUnitLogData(sb, unitLogData);
			}
		}
		sb.Append(']');
	}

	private static void WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_KuroConfigMonitorData_3E_(StringBuilder sb, List<KuroConfigMonitorData> v)
	{
		sb.Append('[');
		for (int i = 0; i < v.Count; i++)
		{
			if (i > 0)
			{
				sb.Append(',');
			}
			KuroConfigMonitorData kuroConfigMonitorData = v[i];
			if (kuroConfigMonitorData == null)
			{
				sb.Append("null");
			}
			else
			{
				Write_global_3A__3A_KuroConfigMonitorData(sb, kuroConfigMonitorData);
			}
		}
		sb.Append(']');
	}

	private static void WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_LogAdviceData_3E_(StringBuilder sb, List<LogAdviceData> v)
	{
		sb.Append('[');
		for (int i = 0; i < v.Count; i++)
		{
			if (i > 0)
			{
				sb.Append(',');
			}
			LogAdviceData logAdviceData = v[i];
			if (logAdviceData == null)
			{
				sb.Append("null");
			}
			else
			{
				Write_global_3A__3A_LogAdviceData(sb, logAdviceData);
			}
		}
		sb.Append(']');
	}

	private static void WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_MatchThreeTargetDetailData_3E_(StringBuilder sb, List<MatchThreeTargetDetailData> v)
	{
		sb.Append('[');
		for (int i = 0; i < v.Count; i++)
		{
			if (i > 0)
			{
				sb.Append(',');
			}
			MatchThreeTargetDetailData matchThreeTargetDetailData = v[i];
			if (matchThreeTargetDetailData == null)
			{
				sb.Append("null");
			}
			else
			{
				Write_global_3A__3A_MatchThreeTargetDetailData(sb, matchThreeTargetDetailData);
			}
		}
		sb.Append(']');
	}

	private static void WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_MobileResCleanUpLogEventContentData_3E_(StringBuilder sb, List<MobileResCleanUpLogEventContentData> v)
	{
		sb.Append('[');
		for (int i = 0; i < v.Count; i++)
		{
			if (i > 0)
			{
				sb.Append(',');
			}
			MobileResCleanUpLogEventContentData mobileResCleanUpLogEventContentData = v[i];
			if (mobileResCleanUpLogEventContentData == null)
			{
				sb.Append("null");
			}
			else
			{
				Write_global_3A__3A_MobileResCleanUpLogEventContentData(sb, mobileResCleanUpLogEventContentData);
			}
		}
		sb.Append(']');
	}

	private static void WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_MonsterInfoLogData_3E_(StringBuilder sb, List<MonsterInfoLogData> v)
	{
		sb.Append('[');
		for (int i = 0; i < v.Count; i++)
		{
			if (i > 0)
			{
				sb.Append(',');
			}
			MonsterInfoLogData monsterInfoLogData = v[i];
			if (monsterInfoLogData == null)
			{
				sb.Append("null");
			}
			else
			{
				Write_global_3A__3A_MonsterInfoLogData(sb, monsterInfoLogData);
			}
		}
		sb.Append(']');
	}

	private static void WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_PhantomDiscardPlanPlanLogData_3E_(StringBuilder sb, List<PhantomDiscardPlanPlanLogData> v)
	{
		sb.Append('[');
		for (int i = 0; i < v.Count; i++)
		{
			if (i > 0)
			{
				sb.Append(',');
			}
			PhantomDiscardPlanPlanLogData phantomDiscardPlanPlanLogData = v[i];
			if (phantomDiscardPlanPlanLogData == null)
			{
				sb.Append("null");
			}
			else
			{
				Write_global_3A__3A_PhantomDiscardPlanPlanLogData(sb, phantomDiscardPlanPlanLogData);
			}
		}
		sb.Append(']');
	}

	private static void WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_SolarSchoolExamResultLogData_3E_(StringBuilder sb, List<SolarSchoolExamResultLogData> v)
	{
		sb.Append('[');
		for (int i = 0; i < v.Count; i++)
		{
			if (i > 0)
			{
				sb.Append(',');
			}
			SolarSchoolExamResultLogData solarSchoolExamResultLogData = v[i];
			if (solarSchoolExamResultLogData == null)
			{
				sb.Append("null");
			}
			else
			{
				Write_global_3A__3A_SolarSchoolExamResultLogData(sb, solarSchoolExamResultLogData);
			}
		}
		sb.Append(']');
	}

	private static void WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_int_3E__3E_(StringBuilder sb, List<List<int>> v)
	{
		sb.Append('[');
		for (int i = 0; i < v.Count; i++)
		{
			if (i > 0)
			{
				sb.Append(',');
			}
			List<int> list = v[i];
			if (list == null)
			{
				sb.Append("null");
			}
			else
			{
				WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_int_3E_(sb, list);
			}
		}
		sb.Append(']');
	}

	private static void WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_int_3E_(StringBuilder sb, List<int> v)
	{
		sb.Append('[');
		for (int i = 0; i < v.Count; i++)
		{
			if (i > 0)
			{
				sb.Append(',');
			}
			WriteInteger(sb, v[i]);
		}
		sb.Append(']');
	}

	private static void WriteMembers_global_3A__3A_CommonLogData(StringBuilder sb, CommonLogData v, ref bool first)
	{
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string event_uuid = v.event_uuid;
		if (event_uuid != null)
		{
			WriteName(sb, ref first, "\"event_uuid\":");
			WriteString(sb, event_uuid);
		}
		string client_version = v.client_version;
		if (client_version != null)
		{
			WriteName(sb, ref first, "\"client_version\":");
			WriteString(sb, client_version);
		}
		string project_id = v.project_id;
		if (project_id != null)
		{
			WriteName(sb, ref first, "\"project_id\":");
			WriteString(sb, project_id);
		}
		string platform = v.platform;
		if (platform != null)
		{
			WriteName(sb, ref first, "\"platform\":");
			WriteString(sb, platform);
		}
	}

	private static void WriteMembers_global_3A__3A_CommonLogData_W_event_5F_id(StringBuilder sb, CommonLogData v, ref bool first)
	{
		string event_uuid = v.event_uuid;
		if (event_uuid != null)
		{
			WriteName(sb, ref first, "\"event_uuid\":");
			WriteString(sb, event_uuid);
		}
		string client_version = v.client_version;
		if (client_version != null)
		{
			WriteName(sb, ref first, "\"client_version\":");
			WriteString(sb, client_version);
		}
		string project_id = v.project_id;
		if (project_id != null)
		{
			WriteName(sb, ref first, "\"project_id\":");
			WriteString(sb, project_id);
		}
		string platform = v.platform;
		if (platform != null)
		{
			WriteName(sb, ref first, "\"platform\":");
			WriteString(sb, platform);
		}
	}

	private static void WriteMembers_global_3A__3A_MonsterSkillReportLog_W_event_5F_id(StringBuilder sb, MonsterSkillReportLog v, ref bool first)
	{
		string s_battle_id = v.s_battle_id;
		if (s_battle_id != null)
		{
			WriteName(sb, ref first, "\"s_battle_id\":");
			WriteString(sb, s_battle_id);
		}
		WriteName(sb, ref first, "\"i_monster_id\":");
		WriteInteger(sb, v.i_monster_id);
		WriteName(sb, ref first, "\"i_monster_level\":");
		WriteInteger(sb, v.i_monster_level);
		string s_pb_model_config_id = v.s_pb_model_config_id;
		if (s_pb_model_config_id != null)
		{
			WriteName(sb, ref first, "\"s_pb_model_config_id\":");
			WriteString(sb, s_pb_model_config_id);
		}
		string s_reports = v.s_reports;
		if (s_reports != null)
		{
			WriteName(sb, ref first, "\"s_reports\":");
			WriteString(sb, s_reports);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
	}

	private static void WriteMembers_global_3A__3A_MonsterStateRecord_W_event_5F_id(StringBuilder sb, MonsterStateRecord v, ref bool first)
	{
		string s_battle_id = v.s_battle_id;
		if (s_battle_id != null)
		{
			WriteName(sb, ref first, "\"s_battle_id\":");
			WriteString(sb, s_battle_id);
		}
		WriteName(sb, ref first, "\"i_monster_id\":");
		WriteInteger(sb, v.i_monster_id);
		WriteName(sb, ref first, "\"i_monster_level\":");
		WriteInteger(sb, v.i_monster_level);
		WriteName(sb, ref first, "\"i_kill_role_times\":");
		WriteInteger(sb, v.i_kill_role_times);
		WriteName(sb, ref first, "\"l_acc_damage\":");
		WriteInteger(sb, v.l_acc_damage);
		WriteName(sb, ref first, "\"l_acc_shield_damage\":");
		WriteInteger(sb, v.l_acc_shield_damage);
		WriteName(sb, ref first, "\"l_acc_heal_other\":");
		WriteInteger(sb, v.l_acc_heal_other);
		WriteName(sb, ref first, "\"l_acc_heal_self\":");
		WriteInteger(sb, v.l_acc_heal_self);
		WriteName(sb, ref first, "\"i_monster_result\":");
		WriteInteger(sb, v.i_monster_result);
		WriteName(sb, ref first, "\"f_pos_x\":");
		WriteSingle(sb, v.f_pos_x);
		WriteName(sb, ref first, "\"f_pos_y\":");
		WriteSingle(sb, v.f_pos_y);
		WriteName(sb, ref first, "\"f_pos_z\":");
		WriteSingle(sb, v.f_pos_z);
		WriteName(sb, ref first, "\"InitTime\":");
		WriteDouble(sb, v.InitTime);
		WriteName(sb, ref first, "\"i_acc_time\":");
		WriteInteger(sb, v.i_acc_time);
		WriteName(sb, ref first, "\"i_counter_attack_times\":");
		WriteInteger(sb, v.i_counter_attack_times);
		WriteName(sb, ref first, "\"i_monster_score\":");
		WriteInteger(sb, v.i_monster_score);
		WriteName(sb, ref first, "\"l_acc_hardness\":");
		WriteInteger(sb, v.l_acc_hardness);
		WriteName(sb, ref first, "\"l_acc_rage\":");
		WriteSingle(sb, v.l_acc_rage);
		WriteName(sb, ref first, "\"l_acc_rage_normal\":");
		WriteInteger(sb, v.l_acc_rage_normal);
		WriteName(sb, ref first, "\"l_acc_rage_counter\":");
		WriteSingle(sb, v.l_acc_rage_counter);
		WriteName(sb, ref first, "\"l_acc_rage_vision\":");
		WriteInteger(sb, v.l_acc_rage_vision);
		WriteName(sb, ref first, "\"l_acc_rage_other\":");
		WriteInteger(sb, v.l_acc_rage_other);
		string s_pb_model_config_id = v.s_pb_model_config_id;
		if (s_pb_model_config_id != null)
		{
			WriteName(sb, ref first, "\"s_pb_model_config_id\":");
			WriteString(sb, s_pb_model_config_id);
		}
		WriteName(sb, ref first, "\"i_paralysis_times\":");
		WriteInteger(sb, v.i_paralysis_times);
		WriteName(sb, ref first, "\"i_bullet_rebound_times\":");
		WriteInteger(sb, v.i_bullet_rebound_times);
		WriteName(sb, ref first, "\"l_acc_be_damaged\":");
		WriteInteger(sb, v.l_acc_be_damaged);
		WriteName(sb, ref first, "\"l_acc_part_destroy\":");
		WriteInteger(sb, v.l_acc_part_destroy);
		WriteName(sb, ref first, "\"l_acc_weakness\":");
		WriteInteger(sb, v.l_acc_weakness);
		WriteName(sb, ref first, "\"i_from_quest\":");
		WriteInteger(sb, v.i_from_quest);
		WriteName(sb, ref first, "\"i_from_play\":");
		WriteInteger(sb, v.i_from_play);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
	}

	private static void WriteMembers_global_3A__3A_PlayerCommonLogData(StringBuilder sb, PlayerCommonLogData v, ref bool first)
	{
		string player_id = v.player_id;
		if (player_id != null)
		{
			WriteName(sb, ref first, "\"player_id\":");
			WriteString(sb, player_id);
		}
		string unique_id = v.unique_id;
		if (unique_id != null)
		{
			WriteName(sb, ref first, "\"unique_id\":");
			WriteString(sb, unique_id);
		}
		string world_level = v.world_level;
		if (world_level != null)
		{
			WriteName(sb, ref first, "\"world_level\":");
			WriteString(sb, world_level);
		}
		string player_level = v.player_level;
		if (player_level != null)
		{
			WriteName(sb, ref first, "\"player_level\":");
			WriteString(sb, player_level);
		}
		string region = v.region;
		if (region != null)
		{
			WriteName(sb, ref first, "\"region\":");
			WriteString(sb, region);
		}
		string client_platform = v.client_platform;
		if (client_platform != null)
		{
			WriteName(sb, ref first, "\"client_platform\":");
			WriteString(sb, client_platform);
		}
		string net_status = v.net_status;
		if (net_status != null)
		{
			WriteName(sb, ref first, "\"net_status\":");
			WriteString(sb, net_status);
		}
		string device_id = v.device_id;
		if (device_id != null)
		{
			WriteName(sb, ref first, "\"device_id\":");
			WriteString(sb, device_id);
		}
		string world_own_id = v.world_own_id;
		if (world_own_id != null)
		{
			WriteName(sb, ref first, "\"world_own_id\":");
			WriteString(sb, world_own_id);
		}
		WriteMembers_global_3A__3A_CommonLogData(sb, v, ref first);
	}

	private static void WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(StringBuilder sb, PlayerCommonLogData v, ref bool first)
	{
		string player_id = v.player_id;
		if (player_id != null)
		{
			WriteName(sb, ref first, "\"player_id\":");
			WriteString(sb, player_id);
		}
		string unique_id = v.unique_id;
		if (unique_id != null)
		{
			WriteName(sb, ref first, "\"unique_id\":");
			WriteString(sb, unique_id);
		}
		string world_level = v.world_level;
		if (world_level != null)
		{
			WriteName(sb, ref first, "\"world_level\":");
			WriteString(sb, world_level);
		}
		string player_level = v.player_level;
		if (player_level != null)
		{
			WriteName(sb, ref first, "\"player_level\":");
			WriteString(sb, player_level);
		}
		string region = v.region;
		if (region != null)
		{
			WriteName(sb, ref first, "\"region\":");
			WriteString(sb, region);
		}
		string client_platform = v.client_platform;
		if (client_platform != null)
		{
			WriteName(sb, ref first, "\"client_platform\":");
			WriteString(sb, client_platform);
		}
		string net_status = v.net_status;
		if (net_status != null)
		{
			WriteName(sb, ref first, "\"net_status\":");
			WriteString(sb, net_status);
		}
		string device_id = v.device_id;
		if (device_id != null)
		{
			WriteName(sb, ref first, "\"device_id\":");
			WriteString(sb, device_id);
		}
		string world_own_id = v.world_own_id;
		if (world_own_id != null)
		{
			WriteName(sb, ref first, "\"world_own_id\":");
			WriteString(sb, world_own_id);
		}
		WriteMembers_global_3A__3A_CommonLogData_W_event_5F_id(sb, v, ref first);
	}

	private static void WriteMembers_global_3A__3A_ReactionLogRecord_W_event_5F_id(StringBuilder sb, ReactionLogRecord v, ref bool first)
	{
		string s_battle_id = v.s_battle_id;
		if (s_battle_id != null)
		{
			WriteName(sb, ref first, "\"s_battle_id\":");
			WriteString(sb, s_battle_id);
		}
		string s_reports = v.s_reports;
		if (s_reports != null)
		{
			WriteName(sb, ref first, "\"s_reports\":");
			WriteString(sb, s_reports);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
	}

	private static void WriteMembers_global_3A__3A_RoleSkillReportLog_W_event_5F_id(StringBuilder sb, RoleSkillReportLog v, ref bool first)
	{
		string s_battle_id = v.s_battle_id;
		if (s_battle_id != null)
		{
			WriteName(sb, ref first, "\"s_battle_id\":");
			WriteString(sb, s_battle_id);
		}
		WriteName(sb, ref first, "\"i_role_id\":");
		WriteInteger(sb, v.i_role_id);
		WriteName(sb, ref first, "\"i_role_level\":");
		WriteInteger(sb, v.i_role_level);
		WriteName(sb, ref first, "\"i_role_quality\":");
		WriteInteger(sb, v.i_role_quality);
		string s_reports = v.s_reports;
		if (s_reports != null)
		{
			WriteName(sb, ref first, "\"s_reports\":");
			WriteString(sb, s_reports);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
	}

	private static void WriteMembers_global_3A__3A_RoleStateRecord_W_event_5F_id(StringBuilder sb, RoleStateRecord v, ref bool first)
	{
		string s_battle_id = v.s_battle_id;
		if (s_battle_id != null)
		{
			WriteName(sb, ref first, "\"s_battle_id\":");
			WriteString(sb, s_battle_id);
		}
		WriteName(sb, ref first, "\"i_role_id\":");
		WriteInteger(sb, v.i_role_id);
		WriteName(sb, ref first, "\"i_role_type\":");
		WriteInteger(sb, v.i_role_type);
		WriteName(sb, ref first, "\"i_role_level\":");
		WriteInteger(sb, v.i_role_level);
		WriteName(sb, ref first, "\"i_role_quality\":");
		WriteInteger(sb, v.i_role_quality);
		WriteName(sb, ref first, "\"i_role_reson\":");
		WriteInteger(sb, v.i_role_reson);
		WriteName(sb, ref first, "\"i_vision_skill_id\":");
		WriteInteger(sb, v.i_vision_skill_id);
		WriteName(sb, ref first, "\"i_vision_skill_level\":");
		WriteInteger(sb, v.i_vision_skill_level);
		WriteName(sb, ref first, "\"i_weapon_id\":");
		WriteInteger(sb, v.i_weapon_id);
		WriteName(sb, ref first, "\"i_weapon_type\":");
		WriteInteger(sb, v.i_weapon_type);
		WriteName(sb, ref first, "\"i_weapon_quality\":");
		WriteInteger(sb, v.i_weapon_quality);
		WriteName(sb, ref first, "\"i_weapon_level\":");
		WriteInteger(sb, v.i_weapon_level);
		WriteName(sb, ref first, "\"i_hp_max\":");
		WriteDouble(sb, v.i_hp_max);
		WriteName(sb, ref first, "\"i_begin_hp\":");
		WriteDouble(sb, v.i_begin_hp);
		WriteName(sb, ref first, "\"i_end_hp\":");
		WriteDouble(sb, v.i_end_hp);
		WriteName(sb, ref first, "\"i_death_times\":");
		WriteInteger(sb, v.i_death_times);
		WriteName(sb, ref first, "\"i_revive_times\":");
		WriteInteger(sb, v.i_revive_times);
		WriteName(sb, ref first, "\"l_acc_damage\":");
		WriteInteger(sb, v.l_acc_damage);
		WriteName(sb, ref first, "\"l_acc_shield_damage\":");
		WriteInteger(sb, v.l_acc_shield_damage);
		WriteName(sb, ref first, "\"TotalGetDamage\":");
		WriteInteger(sb, v.TotalGetDamage);
		WriteName(sb, ref first, "\"TotalGetDamageTimes\":");
		WriteInteger(sb, v.TotalGetDamageTimes);
		WriteName(sb, ref first, "\"l_acc_heal_self\":");
		WriteInteger(sb, v.l_acc_heal_self);
		WriteName(sb, ref first, "\"l_acc_heal_other\":");
		WriteInteger(sb, v.l_acc_heal_other);
		WriteName(sb, ref first, "\"l_acc_item_heal\":");
		WriteInteger(sb, v.l_acc_item_heal);
		WriteName(sb, ref first, "\"i_acc_dodge_times\":");
		WriteInteger(sb, v.i_acc_dodge_times);
		WriteName(sb, ref first, "\"i_dodge_succ_times\":");
		WriteInteger(sb, v.i_dodge_succ_times);
		WriteName(sb, ref first, "\"i_enter_times\":");
		WriteInteger(sb, v.i_enter_times);
		WriteName(sb, ref first, "\"i_leave_times\":");
		WriteInteger(sb, v.i_leave_times);
		WriteName(sb, ref first, "\"LastGoToBattleTimePoint\":");
		WriteDouble(sb, v.LastGoToBattleTimePoint);
		WriteName(sb, ref first, "\"i_acc_time\":");
		WriteDouble(sb, v.i_acc_time);
		WriteName(sb, ref first, "\"i_use_item_count\":");
		WriteInteger(sb, v.i_use_item_count);
		WriteName(sb, ref first, "\"i_counter_attack_times\":");
		WriteInteger(sb, v.i_counter_attack_times);
		WriteName(sb, ref first, "\"i_bullet_rebound_times\":");
		WriteInteger(sb, v.i_bullet_rebound_times);
		WriteName(sb, ref first, "\"i_full_element_times\":");
		WriteInteger(sb, v.i_full_element_times);
		WriteName(sb, ref first, "\"l_acc_element\":");
		WriteSingle(sb, v.l_acc_element);
		WriteName(sb, ref first, "\"i_full_energy_times\":");
		WriteInteger(sb, v.i_full_energy_times);
		WriteName(sb, ref first, "\"l_acc_energy\":");
		WriteSingle(sb, v.l_acc_energy);
		WriteName(sb, ref first, "\"i_team_position\":");
		WriteInteger(sb, v.i_team_position);
		WriteName(sb, ref first, "\"i_enter_battle_score\":");
		WriteInteger(sb, v.i_enter_battle_score);
		Dictionary<string, int> s_role_skill = v.s_role_skill;
		if (s_role_skill != null)
		{
			WriteName(sb, ref first, "\"s_role_skill\":");
			WriteDict_global_3A__3A_System_2E_Collections_2E_Generic_2E_Dictionary_3C_string_2C__20_int_3E_(sb, s_role_skill);
		}
		List<List<int>> s_phantom_battle_data = v.s_phantom_battle_data;
		if (s_phantom_battle_data != null)
		{
			WriteName(sb, ref first, "\"s_phantom_battle_data\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_int_3E__3E_(sb, s_phantom_battle_data);
		}
		List<int> s_phantom_fetter_list = v.s_phantom_fetter_list;
		if (s_phantom_fetter_list != null)
		{
			WriteName(sb, ref first, "\"s_phantom_fetter_list\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_int_3E_(sb, s_phantom_fetter_list);
		}
		WriteName(sb, ref first, "\"i_main_page\":");
		WriteInteger(sb, v.i_main_page);
		WriteName(sb, ref first, "\"i_sub_page\":");
		WriteInteger(sb, v.i_sub_page);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
	}

	private static void WriteMembers_global_3A__3A_SolarSchoolLogData_W_event_5F_id(StringBuilder sb, SolarSchoolLogData v, ref bool first)
	{
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_trace_id\":");
		WriteInteger(sb, v.i_trace_id);
		WriteName(sb, ref first, "\"i_round\":");
		WriteInteger(sb, v.i_round);
		WriteName(sb, ref first, "\"i_wave\":");
		WriteInteger(sb, v.i_wave);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
	}

	private static void Write_global_3A__3A_AberrantWeatherLockLogData(StringBuilder sb, AberrantWeatherLockLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_season_id\":");
		WriteInteger(sb, v.i_season_id);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteName(sb, ref first, "\"i_area_id\":");
		WriteInteger(sb, v.i_area_id);
		WriteName(sb, ref first, "\"i_father_area_id\":");
		WriteInteger(sb, v.i_father_area_id);
		WriteName(sb, ref first, "\"i_change\":");
		WriteInteger(sb, v.i_change);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_AberrantWeatherSwitchEntranceLogData(StringBuilder sb, AberrantWeatherSwitchEntranceLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_entrance_id\":");
		WriteInteger(sb, v.i_entrance_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ActivityFinishSinkLogData(StringBuilder sb, ActivityFinishSinkLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ActivityGotoClickLogData(StringBuilder sb, ActivityGotoClickLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteName(sb, ref first, "\"i_scene\":");
		WriteInteger(sb, v.i_scene);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ActivityLockConditionClickLogData(StringBuilder sb, ActivityLockConditionClickLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_activity_type\":");
		WriteInteger(sb, v.i_activity_type);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ActivityLogReportInfo(StringBuilder sb, ActivityLogReportInfo v)
	{
		sb.Append('{');
		bool first = true;
		WriteName(sb, ref first, "\"Id\":");
		WriteInteger(sb, v.Id);
		WriteName(sb, ref first, "\"Type\":");
		WriteInteger(sb, v.Type);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ActivityPreWarmOpenLogEvent(StringBuilder sb, ActivityPreWarmOpenLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_chapter_id\":");
		WriteInteger(sb, v.i_chapter_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ActivityPreWarmStayLogEvent(StringBuilder sb, ActivityPreWarmStayLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_chapter_id\":");
		WriteInteger(sb, v.i_chapter_id);
		WriteName(sb, ref first, "\"i_cost_time\":");
		WriteDouble(sb, v.i_cost_time);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ActivityPreheatLogData(StringBuilder sb, ActivityPreheatLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_activity_type\":");
		WriteInteger(sb, v.i_activity_type);
		WriteName(sb, ref first, "\"i_time_left\":");
		WriteInteger(sb, v.i_time_left);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ActivityRecallLogData(StringBuilder sb, ActivityRecallLogData v)
	{
		sb.Append('{');
		bool first = true;
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_activity_type\":");
		WriteInteger(sb, v.i_activity_type);
		WriteName(sb, ref first, "\"i_time_left\":");
		WriteInteger(sb, v.i_time_left);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteName(sb, ref first, "\"i_quest_id\":");
		WriteInteger(sb, v.i_quest_id);
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		WriteName(sb, ref first, "\"i_grade_id\":");
		WriteInteger(sb, v.i_grade_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ActivityRecommendGotoLogEvent(StringBuilder sb, ActivityRecommendGotoLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_task_type\":");
		WriteInteger(sb, v.i_task_type);
		WriteName(sb, ref first, "\"i_goto_id\":");
		WriteInteger(sb, v.i_goto_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ActivityRegressLogData(StringBuilder sb, ActivityRegressLogData v)
	{
		sb.Append('{');
		bool first = true;
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_grade_id\":");
		WriteInteger(sb, v.i_grade_id);
		WriteName(sb, ref first, "\"i_question_id\":");
		WriteInteger(sb, v.i_question_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ActivityTabViewOpenLogData(StringBuilder sb, ActivityTabViewOpenLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_activity_type\":");
		WriteInteger(sb, v.i_activity_type);
		WriteName(sb, ref first, "\"i_time_left\":");
		WriteInteger(sb, v.i_time_left);
		WriteName(sb, ref first, "\"i_unlock\":");
		WriteInteger(sb, v.i_unlock);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ActivityViewJumpClickLogData(StringBuilder sb, ActivityViewJumpClickLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_activity_type\":");
		WriteInteger(sb, v.i_activity_type);
		WriteName(sb, ref first, "\"i_unlock\":");
		WriteInteger(sb, v.i_unlock);
		WriteName(sb, ref first, "\"i_scene\":");
		WriteInteger(sb, v.i_scene);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ActivityViewOpenLogData(StringBuilder sb, ActivityViewOpenLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_open_way\":");
		WriteInteger(sb, v.i_open_way);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_AdventureGuideBtnClickLogEvent(StringBuilder sb, AdventureGuideBtnClickLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_btn_type\":");
		WriteInteger(sb, v.i_btn_type);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteName(sb, ref first, "\"i_inst_id\":");
		WriteInteger(sb, v.i_inst_id);
		WriteName(sb, ref first, "\"i_inst_sub_type\":");
		WriteInteger(sb, v.i_inst_sub_type);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_AdviceWatchLogData(StringBuilder sb, AdviceWatchLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string l_advice_id = v.l_advice_id;
		if (l_advice_id != null)
		{
			WriteName(sb, ref first, "\"l_advice_id\":");
			WriteString(sb, l_advice_id);
		}
		List<LogAdviceData> o_content = v.o_content;
		if (o_content != null)
		{
			WriteName(sb, ref first, "\"o_content\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_LogAdviceData_3E_(sb, o_content);
		}
		WriteName(sb, ref first, "\"i_creator_id\":");
		WriteInteger(sb, v.i_creator_id);
		WriteName(sb, ref first, "\"f_pos_x\":");
		WriteSingle(sb, v.f_pos_x);
		WriteName(sb, ref first, "\"f_pos_y\":");
		WriteSingle(sb, v.f_pos_y);
		WriteName(sb, ref first, "\"f_pos_z\":");
		WriteSingle(sb, v.f_pos_z);
		WriteName(sb, ref first, "\"i_area_id\":");
		WriteInteger(sb, v.i_area_id);
		WriteName(sb, ref first, "\"i_father_area_id\":");
		WriteInteger(sb, v.i_father_area_id);
		WriteName(sb, ref first, "\"i_expression\":");
		WriteInteger(sb, v.i_expression);
		WriteName(sb, ref first, "\"i_motion\":");
		WriteInteger(sb, v.i_motion);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_AntiCheatBundleData(StringBuilder sb, AntiCheatBundleData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string s_bundle_id = v.s_bundle_id;
		if (s_bundle_id != null)
		{
			WriteName(sb, ref first, "\"s_bundle_id\":");
			WriteString(sb, s_bundle_id);
		}
		string s_version = v.s_version;
		if (s_version != null)
		{
			WriteName(sb, ref first, "\"s_version\":");
			WriteString(sb, s_version);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_AntiCheatHeartbeatData(StringBuilder sb, AntiCheatHeartbeatData v)
	{
		sb.Append('{');
		bool first = true;
		WriteName(sb, ref first, "\"i_exception_count\":");
		WriteInteger(sb, v.i_exception_count);
		WriteMembers_global_3A__3A_PlayerCommonLogData(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_AreaTerminalActivitySkipLogEvent(StringBuilder sb, AreaTerminalActivitySkipLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_AreaTerminalOpenActivityLogEvent(StringBuilder sb, AreaTerminalOpenActivityLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_AreaTerminalOpenLogEvent(StringBuilder sb, AreaTerminalOpenLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_AreaTerminalOpenSettingsLogEvent(StringBuilder sb, AreaTerminalOpenSettingsLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ArtemisLevelUnlockLogEvent(StringBuilder sb, ArtemisLevelUnlockLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_AutoShowParallelDownloadConfirmBox(StringBuilder sb, AutoShowParallelDownloadConfirmBox v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_BabelTowerEnterSelectionLogEvent(StringBuilder sb, BabelTowerEnterSelectionLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		string s_battle_id = v.s_battle_id;
		if (s_battle_id != null)
		{
			WriteName(sb, ref first, "\"s_battle_id\":");
			WriteString(sb, s_battle_id);
		}
		WriteName(sb, ref first, "\"s_buff_selection\":");
		WriteBool(sb, v.s_buff_selection);
		string s_debuff_selection = v.s_debuff_selection;
		if (s_debuff_selection != null)
		{
			WriteName(sb, ref first, "\"s_debuff_selection\":");
			WriteString(sb, s_debuff_selection);
		}
		List<BuffSelectionData> o_buff_selection = v.o_buff_selection;
		if (o_buff_selection != null)
		{
			WriteName(sb, ref first, "\"o_buff_selection\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_BuffSelectionData_3E_(sb, o_buff_selection);
		}
		List<DeBuffSelectionData> o_debuff_selection = v.o_debuff_selection;
		if (o_debuff_selection != null)
		{
			WriteName(sb, ref first, "\"o_debuff_selection\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_DeBuffSelectionData_3E_(sb, o_debuff_selection);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_BabelTowerRankChangeEvent(StringBuilder sb, BabelTowerRankChangeEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_best_star\":");
		WriteInteger(sb, v.i_best_star);
		WriteName(sb, ref first, "\"i_current_star\":");
		WriteInteger(sb, v.i_current_star);
		WriteName(sb, ref first, "\"i_target_star\":");
		WriteInteger(sb, v.i_target_star);
		WriteName(sb, ref first, "\"i_dungeon_id\":");
		WriteInteger(sb, v.i_dungeon_id);
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		string s_battle_id = v.s_battle_id;
		if (s_battle_id != null)
		{
			WriteName(sb, ref first, "\"s_battle_id\":");
			WriteString(sb, s_battle_id);
		}
		WriteName(sb, ref first, "\"i_old_exp\":");
		WriteInteger(sb, v.i_old_exp);
		WriteName(sb, ref first, "\"i_new_exp\":");
		WriteInteger(sb, v.i_new_exp);
		WriteName(sb, ref first, "\"i_old_level\":");
		WriteInteger(sb, v.i_old_level);
		WriteName(sb, ref first, "\"i_new_level\":");
		WriteInteger(sb, v.i_new_level);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_BattleEndLogData(StringBuilder sb, BattleEndLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_area_id\":");
		WriteInteger(sb, v.i_area_id);
		WriteName(sb, ref first, "\"f_x\":");
		WriteDouble(sb, v.f_x);
		WriteName(sb, ref first, "\"f_y\":");
		WriteDouble(sb, v.f_y);
		WriteName(sb, ref first, "\"f_z\":");
		WriteDouble(sb, v.f_z);
		string s_battle_id = v.s_battle_id;
		if (s_battle_id != null)
		{
			WriteName(sb, ref first, "\"s_battle_id\":");
			WriteString(sb, s_battle_id);
		}
		List<int> s_team_character = v.s_team_character;
		if (s_team_character != null)
		{
			WriteName(sb, ref first, "\"s_team_character\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_int_3E_(sb, s_team_character);
		}
		List<int> s_team_hp_per = v.s_team_hp_per;
		if (s_team_hp_per != null)
		{
			WriteName(sb, ref first, "\"s_team_hp_per\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_int_3E_(sb, s_team_hp_per);
		}
		List<MonsterInfoLogData> s_monster_hate = v.s_monster_hate;
		if (s_monster_hate != null)
		{
			WriteName(sb, ref first, "\"s_monster_hate\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_MonsterInfoLogData_3E_(sb, s_monster_hate);
		}
		List<MonsterInfoLogData> s_death_monster = v.s_death_monster;
		if (s_death_monster != null)
		{
			WriteName(sb, ref first, "\"s_death_monster\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_MonsterInfoLogData_3E_(sb, s_death_monster);
		}
		List<MonsterInfoLogData> s_run_monster = v.s_run_monster;
		if (s_run_monster != null)
		{
			WriteName(sb, ref first, "\"s_run_monster\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_MonsterInfoLogData_3E_(sb, s_run_monster);
		}
		WriteName(sb, ref first, "\"i_result\":");
		WriteInteger(sb, v.i_result);
		WriteName(sb, ref first, "\"i_death_role_count\":");
		WriteInteger(sb, v.i_death_role_count);
		WriteName(sb, ref first, "\"i_revive_times\":");
		WriteInteger(sb, v.i_revive_times);
		WriteName(sb, ref first, "\"i_change_character_times\":");
		WriteInteger(sb, v.i_change_character_times);
		WriteName(sb, ref first, "\"i_qte_times\":");
		WriteInteger(sb, v.i_qte_times);
		WriteName(sb, ref first, "\"l_acc_damage\":");
		WriteInteger(sb, v.l_acc_damage);
		WriteName(sb, ref first, "\"l_acc_shield_damage\":");
		WriteInteger(sb, v.l_acc_shield_damage);
		WriteName(sb, ref first, "\"l_acc_self_damage\":");
		WriteInteger(sb, v.l_acc_self_damage);
		WriteName(sb, ref first, "\"l_acc_skill_heal\":");
		WriteInteger(sb, v.l_acc_skill_heal);
		WriteName(sb, ref first, "\"l_acc_item_heal\":");
		WriteInteger(sb, v.l_acc_item_heal);
		WriteName(sb, ref first, "\"i_stop_times\":");
		WriteInteger(sb, v.i_stop_times);
		WriteName(sb, ref first, "\"i_damage_max\":");
		WriteInteger(sb, v.i_damage_max);
		WriteName(sb, ref first, "\"i_acc_dodge_times\":");
		WriteInteger(sb, v.i_acc_dodge_times);
		WriteName(sb, ref first, "\"i_dodge_succ_times\":");
		WriteInteger(sb, v.i_dodge_succ_times);
		WriteName(sb, ref first, "\"i_non_character_damage\":");
		WriteInteger(sb, v.i_non_character_damage);
		WriteName(sb, ref first, "\"i_non_character_shield_damage\":");
		WriteInteger(sb, v.i_non_character_shield_damage);
		WriteName(sb, ref first, "\"i_cost_time\":");
		WriteInteger(sb, v.i_cost_time);
		WriteName(sb, ref first, "\"i_counter_attack_times\":");
		WriteInteger(sb, v.i_counter_attack_times);
		WriteName(sb, ref first, "\"i_bullet_rebound_times\":");
		WriteInteger(sb, v.i_bullet_rebound_times);
		WriteName(sb, ref first, "\"i_move_duration\":");
		WriteDouble(sb, v.i_move_duration);
		WriteName(sb, ref first, "\"i_swim_duration\":");
		WriteDouble(sb, v.i_swim_duration);
		WriteName(sb, ref first, "\"i_glide_duration\":");
		WriteDouble(sb, v.i_glide_duration);
		WriteName(sb, ref first, "\"i_climb_duration\":");
		WriteDouble(sb, v.i_climb_duration);
		WriteName(sb, ref first, "\"i_behit_duration\":");
		WriteDouble(sb, v.i_behit_duration);
		WriteName(sb, ref first, "\"i_skill_duration\":");
		WriteDouble(sb, v.i_skill_duration);
		WriteName(sb, ref first, "\"i_dash_duration\":");
		WriteDouble(sb, v.i_dash_duration);
		WriteName(sb, ref first, "\"i_other_duration\":");
		WriteDouble(sb, v.i_other_duration);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_BattleStartLogData(StringBuilder sb, BattleStartLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_area_id\":");
		WriteInteger(sb, v.i_area_id);
		WriteName(sb, ref first, "\"f_x\":");
		WriteDouble(sb, v.f_x);
		WriteName(sb, ref first, "\"f_y\":");
		WriteDouble(sb, v.f_y);
		WriteName(sb, ref first, "\"f_z\":");
		WriteDouble(sb, v.f_z);
		string s_battle_id = v.s_battle_id;
		if (s_battle_id != null)
		{
			WriteName(sb, ref first, "\"s_battle_id\":");
			WriteString(sb, s_battle_id);
		}
		List<int> s_team_character = v.s_team_character;
		if (s_team_character != null)
		{
			WriteName(sb, ref first, "\"s_team_character\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_int_3E_(sb, s_team_character);
		}
		List<int> s_team_hp_per = v.s_team_hp_per;
		if (s_team_hp_per != null)
		{
			WriteName(sb, ref first, "\"s_team_hp_per\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_int_3E_(sb, s_team_hp_per);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_BirthdayRepeatEnterEvent(StringBuilder sb, BirthdayRepeatEnterEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_item_id\":");
		WriteInteger(sb, v.i_item_id);
		WriteName(sb, ref first, "\"i_trigger_type\":");
		WriteInteger(sb, v.i_trigger_type);
		WriteName(sb, ref first, "\"bird_round_id\":");
		WriteInteger(sb, v.bird_round_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_BirthdaySelectRoleEvent(StringBuilder sb, BirthdaySelectRoleEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_role_id\":");
		WriteInteger(sb, v.i_role_id);
		WriteName(sb, ref first, "\"b_if_selected_role\":");
		WriteBool(sb, v.b_if_selected_role);
		WriteName(sb, ref first, "\"i_birthday_count\":");
		WriteInteger(sb, v.i_birthday_count);
		WriteName(sb, ref first, "\"i_trigger_type\":");
		WriteInteger(sb, v.i_trigger_type);
		WriteName(sb, ref first, "\"bird_round_id\":");
		WriteInteger(sb, v.bird_round_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_BuffSelectionData(StringBuilder sb, BuffSelectionData v)
	{
		sb.Append('{');
		bool first = true;
		WriteName(sb, ref first, "\"i_buff_id\":");
		WriteInteger(sb, v.i_buff_id);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_CSharpScript_2E_Game_2E_Module_2E_PhantomArena_2E_PhantomArenaReportCardInfo(StringBuilder sb, PhantomArenaReportCardInfo v)
	{
		sb.Append('{');
		bool first = true;
		List<int> cardIdList = v.CardIdList;
		if (cardIdList != null)
		{
			WriteName(sb, ref first, "\"CardIdList\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_int_3E_(sb, cardIdList);
		}
		WriteName(sb, ref first, "\"Cost\":");
		WriteInteger(sb, v.Cost);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ChronicleBossClickLogEvent(StringBuilder sb, ChronicleBossClickLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_from_play\":");
		WriteInteger(sb, v.i_from_play);
		WriteName(sb, ref first, "\"i_status\":");
		WriteInteger(sb, v.i_status);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ChronicleBranchQuestClickLogEvent(StringBuilder sb, ChronicleBranchQuestClickLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_country_id\":");
		WriteInteger(sb, v.i_country_id);
		WriteName(sb, ref first, "\"i_mission_type\":");
		WriteInteger(sb, v.i_mission_type);
		string s_mission_name = v.s_mission_name;
		if (s_mission_name != null)
		{
			WriteName(sb, ref first, "\"s_mission_name\":");
			WriteString(sb, s_mission_name);
		}
		WriteName(sb, ref first, "\"i_mission_id\":");
		WriteInteger(sb, v.i_mission_id);
		WriteName(sb, ref first, "\"i_mission_status\":");
		WriteInteger(sb, v.i_mission_status);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ChronicleBranchQuestGotoLogEvent(StringBuilder sb, ChronicleBranchQuestGotoLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_country_id\":");
		WriteInteger(sb, v.i_country_id);
		WriteName(sb, ref first, "\"i_mission_type\":");
		WriteInteger(sb, v.i_mission_type);
		string s_mission_name = v.s_mission_name;
		if (s_mission_name != null)
		{
			WriteName(sb, ref first, "\"s_mission_name\":");
			WriteString(sb, s_mission_name);
		}
		WriteName(sb, ref first, "\"i_mission_id\":");
		WriteInteger(sb, v.i_mission_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ChronicleBranchQuestUnlockClickLogEvent(StringBuilder sb, ChronicleBranchQuestUnlockClickLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_country_id\":");
		WriteInteger(sb, v.i_country_id);
		WriteName(sb, ref first, "\"i_mission_type\":");
		WriteInteger(sb, v.i_mission_type);
		string s_mission_name = v.s_mission_name;
		if (s_mission_name != null)
		{
			WriteName(sb, ref first, "\"s_mission_name\":");
			WriteString(sb, s_mission_name);
		}
		WriteName(sb, ref first, "\"i_unlock_id\":");
		WriteInteger(sb, v.i_unlock_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ChronicleContentClickLogEvent(StringBuilder sb, ChronicleContentClickLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_country_id\":");
		WriteInteger(sb, v.i_country_id);
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ChronicleExploreClickLogEvent(StringBuilder sb, ChronicleExploreClickLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_area_id\":");
		WriteInteger(sb, v.i_area_id);
		WriteName(sb, ref first, "\"i_explore_type\":");
		WriteInteger(sb, v.i_explore_type);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ChronicleFunFactClickLogEvent(StringBuilder sb, ChronicleFunFactClickLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		WriteName(sb, ref first, "\"i_status\":");
		WriteInteger(sb, v.i_status);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_CiacconaEnterMainViewLogEvent(StringBuilder sb, CiacconaEnterMainViewLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_trigger_type\":");
		WriteInteger(sb, v.i_trigger_type);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ClickTermExplanationEvent(StringBuilder sb, ClickTermExplanationEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_scene\":");
		WriteInteger(sb, v.i_scene);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_CommonLogData(StringBuilder sb, CommonLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string event_uuid = v.event_uuid;
		if (event_uuid != null)
		{
			WriteName(sb, ref first, "\"event_uuid\":");
			WriteString(sb, event_uuid);
		}
		string client_version = v.client_version;
		if (client_version != null)
		{
			WriteName(sb, ref first, "\"client_version\":");
			WriteString(sb, client_version);
		}
		string project_id = v.project_id;
		if (project_id != null)
		{
			WriteName(sb, ref first, "\"project_id\":");
			WriteString(sb, project_id);
		}
		string platform = v.platform;
		if (platform != null)
		{
			WriteName(sb, ref first, "\"platform\":");
			WriteString(sb, platform);
		}
		sb.Append('}');
	}

	private static void Write_global_3A__3A_CustomServiceLogEvent(StringBuilder sb, CustomServiceLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		WriteName(sb, ref first, "\"log_status\":");
		WriteInteger(sb, v.log_status);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_DartsGameFinishLogData(StringBuilder sb, DartsGameFinishLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_challenge_id\":");
		WriteInteger(sb, v.i_challenge_id);
		string s_inst_unique_id = v.s_inst_unique_id;
		if (s_inst_unique_id != null)
		{
			WriteName(sb, ref first, "\"s_inst_unique_id\":");
			WriteString(sb, s_inst_unique_id);
		}
		WriteName(sb, ref first, "\"i_result\":");
		WriteInteger(sb, v.i_result);
		WriteName(sb, ref first, "\"i_round\":");
		WriteInteger(sb, v.i_round);
		WriteName(sb, ref first, "\"i_role_hp\":");
		WriteInteger(sb, v.i_role_hp);
		WriteName(sb, ref first, "\"i_enemy_hp\":");
		WriteInteger(sb, v.i_enemy_hp);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_DartsGameStartLogData(StringBuilder sb, DartsGameStartLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_challenge_id\":");
		WriteInteger(sb, v.i_challenge_id);
		WriteName(sb, ref first, "\"i_role_id\":");
		WriteInteger(sb, v.i_role_id);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		string s_inst_unique_id = v.s_inst_unique_id;
		if (s_inst_unique_id != null)
		{
			WriteName(sb, ref first, "\"s_inst_unique_id\":");
			WriteString(sb, s_inst_unique_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_DartsGameThrowSettleLogData(StringBuilder sb, DartsGameThrowSettleLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_challenge_id\":");
		WriteInteger(sb, v.i_challenge_id);
		string s_inst_unique_id = v.s_inst_unique_id;
		if (s_inst_unique_id != null)
		{
			WriteName(sb, ref first, "\"s_inst_unique_id\":");
			WriteString(sb, s_inst_unique_id);
		}
		WriteName(sb, ref first, "\"i_score\":");
		WriteInteger(sb, v.i_score);
		WriteName(sb, ref first, "\"i_round\":");
		WriteInteger(sb, v.i_round);
		WriteName(sb, ref first, "\"i_role_hp\":");
		WriteInteger(sb, v.i_role_hp);
		WriteName(sb, ref first, "\"i_enemy_hp\":");
		WriteInteger(sb, v.i_enemy_hp);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_DeBuffSelectionData(StringBuilder sb, DeBuffSelectionData v)
	{
		sb.Append('{');
		bool first = true;
		WriteName(sb, ref first, "\"i_debuff_id\":");
		WriteInteger(sb, v.i_debuff_id);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_DeathRecord(StringBuilder sb, DeathRecord v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_area_id\":");
		WriteInteger(sb, v.i_area_id);
		WriteName(sb, ref first, "\"i_area_level\":");
		WriteInteger(sb, v.i_area_level);
		WriteName(sb, ref first, "\"f_x\":");
		WriteSingle(sb, v.f_x);
		WriteName(sb, ref first, "\"f_y\":");
		WriteSingle(sb, v.f_y);
		WriteName(sb, ref first, "\"f_z\":");
		WriteSingle(sb, v.f_z);
		WriteName(sb, ref first, "\"i_death_role_id\":");
		WriteInteger(sb, v.i_death_role_id);
		WriteName(sb, ref first, "\"i_death_reason\":");
		WriteInteger(sb, v.i_death_reason);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_DefaultFilterLogEvent(StringBuilder sb, DefaultFilterLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_DirectTrainGotoQuestLogEvent(StringBuilder sb, DirectTrainGotoQuestLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		WriteName(sb, ref first, "\"i_quest_id\":");
		WriteInteger(sb, v.i_quest_id);
		WriteName(sb, ref first, "\"i_if_finish\":");
		WriteInteger(sb, v.i_if_finish);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_DirectTrainOpenModuleLogEvent(StringBuilder sb, DirectTrainOpenModuleLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		WriteName(sb, ref first, "\"i_quest_id\":");
		WriteInteger(sb, v.i_quest_id);
		WriteName(sb, ref first, "\"i_if_finish\":");
		WriteInteger(sb, v.i_if_finish);
		WriteName(sb, ref first, "\"i_unlock\":");
		WriteInteger(sb, v.i_unlock);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_DownloadVideoResLogData(StringBuilder sb, DownloadVideoResLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_task_id\":");
		WriteInteger(sb, v.i_task_id);
		WriteName(sb, ref first, "\"b_if_storage_alert\":");
		WriteBool(sb, v.b_if_storage_alert);
		WriteName(sb, ref first, "\"i_peak_speed\":");
		WriteInteger(sb, v.i_peak_speed);
		WriteName(sb, ref first, "\"i_download_time\":");
		WriteInteger(sb, v.i_download_time);
		WriteName(sb, ref first, "\"i_download_status\":");
		WriteInteger(sb, v.i_download_status);
		WriteName(sb, ref first, "\"i_role_id\":");
		WriteInteger(sb, v.i_role_id);
		WriteName(sb, ref first, "\"i_resource_type\":");
		WriteInteger(sb, v.i_resource_type);
		WriteName(sb, ref first, "\"i_resource_size\":");
		WriteDouble(sb, v.i_resource_size);
		WriteMembers_global_3A__3A_CommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_DownloadVideoResNotEnoughSpaceLogData(StringBuilder sb, DownloadVideoResNotEnoughSpaceLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_popup_type\":");
		WriteInteger(sb, v.i_popup_type);
		WriteName(sb, ref first, "\"b_if_storage_alert\":");
		WriteBool(sb, v.b_if_storage_alert);
		WriteName(sb, ref first, "\"i_required_space\":");
		WriteInteger(sb, v.i_required_space);
		WriteName(sb, ref first, "\"i_remaining_space\":");
		WriteInteger(sb, v.i_remaining_space);
		WriteMembers_global_3A__3A_CommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_DrinksGameplayInviteLogEvent(StringBuilder sb, DrinksGameplayInviteLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_role_id\":");
		WriteInteger(sb, v.i_role_id);
		WriteName(sb, ref first, "\"i_inst_id\":");
		WriteInteger(sb, v.i_inst_id);
		WriteName(sb, ref first, "\"i_first_pass\":");
		WriteInteger(sb, v.i_first_pass);
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_DrinksGameplayResultLogEvent(StringBuilder sb, DrinksGameplayResultLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_role_id\":");
		WriteInteger(sb, v.i_role_id);
		WriteName(sb, ref first, "\"i_inst_id\":");
		WriteInteger(sb, v.i_inst_id);
		WriteName(sb, ref first, "\"i_first_pass\":");
		WriteInteger(sb, v.i_first_pass);
		WriteName(sb, ref first, "\"i_result\":");
		WriteInteger(sb, v.i_result);
		WriteName(sb, ref first, "\"i_first_tab\":");
		WriteInteger(sb, v.i_first_tab);
		WriteName(sb, ref first, "\"i_first_count\":");
		WriteInteger(sb, v.i_first_count);
		WriteName(sb, ref first, "\"i_second_tab\":");
		WriteInteger(sb, v.i_second_tab);
		WriteName(sb, ref first, "\"i_second_count\":");
		WriteInteger(sb, v.i_second_count);
		WriteName(sb, ref first, "\"i_third_tab\":");
		WriteInteger(sb, v.i_third_tab);
		WriteName(sb, ref first, "\"i_fourth_tab\":");
		WriteInteger(sb, v.i_fourth_tab);
		WriteName(sb, ref first, "\"i_fifth_tab\":");
		WriteInteger(sb, v.i_fifth_tab);
		WriteName(sb, ref first, "\"i_cost_time\":");
		WriteInteger(sb, v.i_cost_time);
		WriteName(sb, ref first, "\"i_require_id\":");
		WriteInteger(sb, v.i_require_id);
		List<int> o_score_buff = v.o_score_buff;
		if (o_score_buff != null)
		{
			WriteName(sb, ref first, "\"o_score_buff\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_int_3E_(sb, o_score_buff);
		}
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_DropCatchGameplayEndReport(StringBuilder sb, DropCatchGameplayEndReport v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_inst_id\":");
		WriteInteger(sb, v.i_inst_id);
		WriteName(sb, ref first, "\"i_first_pass\":");
		WriteInteger(sb, v.i_first_pass);
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		WriteName(sb, ref first, "\"i_result\":");
		WriteInteger(sb, v.i_result);
		WriteName(sb, ref first, "\"i_reason\":");
		WriteInteger(sb, v.i_reason);
		WriteName(sb, ref first, "\"i_get_score\":");
		WriteInteger(sb, v.i_get_score);
		WriteName(sb, ref first, "\"i_skill_times\":");
		WriteInteger(sb, v.i_skill_times);
		WriteName(sb, ref first, "\"i_cost_time\":");
		WriteInteger(sb, v.i_cost_time);
		WriteName(sb, ref first, "\"i_add_time\":");
		WriteInteger(sb, v.i_add_time);
		List<int> o_item_report = v.o_item_report;
		if (o_item_report != null)
		{
			WriteName(sb, ref first, "\"o_item_report\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_int_3E_(sb, o_item_report);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_DropCatchGameplayStartReport(StringBuilder sb, DropCatchGameplayStartReport v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_inst_id\":");
		WriteInteger(sb, v.i_inst_id);
		WriteName(sb, ref first, "\"i_first_pass\":");
		WriteInteger(sb, v.i_first_pass);
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ElevatorUsedRecord(StringBuilder sb, ElevatorUsedRecord v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string i_area_id = v.i_area_id;
		if (i_area_id != null)
		{
			WriteName(sb, ref first, "\"i_area_id\":");
			WriteString(sb, i_area_id);
		}
		string i_config_id = v.i_config_id;
		if (i_config_id != null)
		{
			WriteName(sb, ref first, "\"i_config_id\":");
			WriteString(sb, i_config_id);
		}
		string i_state_id = v.i_state_id;
		if (i_state_id != null)
		{
			WriteName(sb, ref first, "\"i_state_id\":");
			WriteString(sb, i_state_id);
		}
		string f_player_pos_x = v.f_player_pos_x;
		if (f_player_pos_x != null)
		{
			WriteName(sb, ref first, "\"f_player_pos_x\":");
			WriteString(sb, f_player_pos_x);
		}
		string f_player_pos_y = v.f_player_pos_y;
		if (f_player_pos_y != null)
		{
			WriteName(sb, ref first, "\"f_player_pos_y\":");
			WriteString(sb, f_player_pos_y);
		}
		string f_player_pos_z = v.f_player_pos_z;
		if (f_player_pos_z != null)
		{
			WriteName(sb, ref first, "\"f_player_pos_z\":");
			WriteString(sb, f_player_pos_z);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_EnterViewWithTermsEvent(StringBuilder sb, EnterViewWithTermsEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_scene\":");
		WriteInteger(sb, v.i_scene);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ExploreEntityLogEvent(StringBuilder sb, ExploreEntityLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_config_id\":");
		WriteInteger(sb, v.i_config_id);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteName(sb, ref first, "\"interaction\":");
		WriteInteger(sb, v.interaction);
		WriteName(sb, ref first, "\"i_status\":");
		WriteInteger(sb, v.i_status);
		WriteName(sb, ref first, "\"i_result\":");
		WriteInteger(sb, v.i_result);
		WriteName(sb, ref first, "\"f_pos_x\":");
		WriteSingle(sb, v.f_pos_x);
		WriteName(sb, ref first, "\"f_pos_y\":");
		WriteSingle(sb, v.f_pos_y);
		WriteName(sb, ref first, "\"f_pos_z\":");
		WriteSingle(sb, v.f_pos_z);
		WriteName(sb, ref first, "\"i_area_id\":");
		WriteInteger(sb, v.i_area_id);
		WriteName(sb, ref first, "\"i_father_area_id\":");
		WriteInteger(sb, v.i_father_area_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ExploreToolAuthorizationLogData(StringBuilder sb, ExploreToolAuthorizationLogData v)
	{
		sb.Append('{');
		bool first = true;
		WriteName(sb, ref first, "\"i_auth_id\":");
		WriteInteger(sb, v.i_auth_id);
		WriteName(sb, ref first, "\"i_item_id\":");
		WriteInteger(sb, v.i_item_id);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ExploreToolEquipLogData(StringBuilder sb, ExploreToolEquipLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_explore_tool_id\":");
		WriteInteger(sb, v.i_explore_tool_id);
		List<List<int>> o_authorization = v.o_authorization;
		if (o_authorization != null)
		{
			WriteName(sb, ref first, "\"o_authorization\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_int_3E__3E_(sb, o_authorization);
		}
		List<ExploreToolAuthorizationLogData> o_new_authorization = v.o_new_authorization;
		if (o_new_authorization != null)
		{
			WriteName(sb, ref first, "\"o_new_authorization\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_ExploreToolAuthorizationLogData_3E_(sb, o_new_authorization);
		}
		WriteName(sb, ref first, "\"i_item_id\":");
		WriteInteger(sb, v.i_item_id);
		WriteName(sb, ref first, "\"i_operation\":");
		WriteInteger(sb, v.i_operation);
		WriteName(sb, ref first, "\"i_roulette_id\":");
		WriteInteger(sb, v.i_roulette_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ExploreToolItemUseLogData(StringBuilder sb, ExploreToolItemUseLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_father_area_id\":");
		WriteInteger(sb, v.i_father_area_id);
		WriteName(sb, ref first, "\"i_area_id\":");
		WriteInteger(sb, v.i_area_id);
		WriteName(sb, ref first, "\"f_pos_x\":");
		WriteSingle(sb, v.f_pos_x);
		WriteName(sb, ref first, "\"f_pos_y\":");
		WriteSingle(sb, v.f_pos_y);
		WriteName(sb, ref first, "\"f_pos_z\":");
		WriteSingle(sb, v.f_pos_z);
		WriteName(sb, ref first, "\"i_item_id\":");
		WriteInteger(sb, v.i_item_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ExploreToolSwitchLogData(StringBuilder sb, ExploreToolSwitchLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_explore_tool_id\":");
		WriteInteger(sb, v.i_explore_tool_id);
		List<List<int>> o_authorization = v.o_authorization;
		if (o_authorization != null)
		{
			WriteName(sb, ref first, "\"o_authorization\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_int_3E__3E_(sb, o_authorization);
		}
		List<ExploreToolAuthorizationLogData> o_new_authorization = v.o_new_authorization;
		if (o_new_authorization != null)
		{
			WriteName(sb, ref first, "\"o_new_authorization\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_ExploreToolAuthorizationLogData_3E_(sb, o_new_authorization);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ExploreToolUseLogData(StringBuilder sb, ExploreToolUseLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string i_tool_id = v.i_tool_id;
		if (i_tool_id != null)
		{
			WriteName(sb, ref first, "\"i_tool_id\":");
			WriteString(sb, i_tool_id);
		}
		List<IUnitLogData> o_report = v.o_report;
		if (o_report != null)
		{
			WriteName(sb, ref first, "\"o_report\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_IUnitLogData_3E_(sb, o_report);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_FailSdkPayEvent(StringBuilder sb, FailSdkPayEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string s_sdk_pay_order = v.s_sdk_pay_order;
		if (s_sdk_pay_order != null)
		{
			WriteName(sb, ref first, "\"s_sdk_pay_order\":");
			WriteString(sb, s_sdk_pay_order);
		}
		string s_reason = v.s_reason;
		if (s_reason != null)
		{
			WriteName(sb, ref first, "\"s_reason\":");
			WriteString(sb, s_reason);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_FightPhotoDurationLogEvent(StringBuilder sb, FightPhotoDurationLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_total_duration\":");
		WriteInteger(sb, v.i_total_duration);
		WriteName(sb, ref first, "\"i_add_time\":");
		WriteInteger(sb, v.i_add_time);
		List<int> o_team_character = v.o_team_character;
		if (o_team_character != null)
		{
			WriteName(sb, ref first, "\"o_team_character\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_int_3E_(sb, o_team_character);
		}
		List<FightPhotoTeamSkinData> o_team_suit = v.o_team_suit;
		if (o_team_suit != null)
		{
			WriteName(sb, ref first, "\"o_team_suit\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_FightPhotoTeamSkinData_3E_(sb, o_team_suit);
		}
		WriteName(sb, ref first, "\"i_result\":");
		WriteInteger(sb, v.i_result);
		WriteName(sb, ref first, "\"i_inst_id\":");
		WriteInteger(sb, v.i_inst_id);
		WriteName(sb, ref first, "\"i_inst_diff\":");
		WriteInteger(sb, v.i_inst_diff);
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_FightPhotoTakePhotoLogEvent(StringBuilder sb, FightPhotoTakePhotoLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"inst_id\":");
		WriteInteger(sb, v.inst_id);
		WriteName(sb, ref first, "\"inst_diff\":");
		WriteInteger(sb, v.inst_diff);
		string trace_id = v.trace_id;
		if (trace_id != null)
		{
			WriteName(sb, ref first, "\"trace_id\":");
			WriteString(sb, trace_id);
		}
		WriteName(sb, ref first, "\"filter_id\":");
		WriteInteger(sb, v.filter_id);
		WriteName(sb, ref first, "\"photo_num\":");
		WriteInteger(sb, v.photo_num);
		WriteName(sb, ref first, "\"photo_status\":");
		WriteInteger(sb, v.photo_status);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_FightPhotoTeamSkinData(StringBuilder sb, FightPhotoTeamSkinData v)
	{
		sb.Append('{');
		bool first = true;
		WriteName(sb, ref first, "\"skin_id\":");
		WriteInteger(sb, v.skin_id);
		WriteName(sb, ref first, "\"is_trial\":");
		WriteInteger(sb, v.is_trial);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_FightPhotoTimeDilationLogEvent(StringBuilder sb, FightPhotoTimeDilationLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"inst_id\":");
		WriteInteger(sb, v.inst_id);
		WriteName(sb, ref first, "\"inst_diff\":");
		WriteInteger(sb, v.inst_diff);
		string trace_id = v.trace_id;
		if (trace_id != null)
		{
			WriteName(sb, ref first, "\"trace_id\":");
			WriteString(sb, trace_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_FindSunSpiritFinishLogEvent(StringBuilder sb, FindSunSpiritFinishLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_config_id\":");
		WriteInteger(sb, v.i_config_id);
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		string s_type_name = v.s_type_name;
		if (s_type_name != null)
		{
			WriteName(sb, ref first, "\"s_type_name\":");
			WriteString(sb, s_type_name);
		}
		WriteName(sb, ref first, "\"i_paint_count\":");
		WriteInteger(sb, v.i_paint_count);
		WriteName(sb, ref first, "\"i_count\":");
		WriteInteger(sb, v.i_count);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_FindSunSpiritStartLogEvent(StringBuilder sb, FindSunSpiritStartLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_config_id\":");
		WriteInteger(sb, v.i_config_id);
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		string s_type_name = v.s_type_name;
		if (s_type_name != null)
		{
			WriteName(sb, ref first, "\"s_type_name\":");
			WriteString(sb, s_type_name);
		}
		WriteName(sb, ref first, "\"i_paint_count\":");
		WriteInteger(sb, v.i_paint_count);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_FurnitureDesignLogEvent(StringBuilder sb, FurnitureDesignLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_area_id\":");
		WriteInteger(sb, v.i_area_id);
		WriteName(sb, ref first, "\"i_slot_id\":");
		WriteInteger(sb, v.i_slot_id);
		WriteName(sb, ref first, "\"i_sub_slot_index\":");
		WriteInteger(sb, v.i_sub_slot_index);
		WriteName(sb, ref first, "\"i_new_furniture_id\":");
		WriteInteger(sb, v.i_new_furniture_id);
		WriteName(sb, ref first, "\"i_old_furniture_id\":");
		WriteInteger(sb, v.i_old_furniture_id);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteName(sb, ref first, "\"i_if_finish\":");
		WriteInteger(sb, v.i_if_finish);
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_FurniturePlaceDiffLogData(StringBuilder sb, FurniturePlaceDiffLogData v)
	{
		sb.Append('{');
		bool first = true;
		WriteName(sb, ref first, "\"i_slot_id\":");
		WriteInteger(sb, v.i_slot_id);
		WriteName(sb, ref first, "\"i_sub_slot_index\":");
		WriteInteger(sb, v.i_sub_slot_index);
		WriteName(sb, ref first, "\"i_new_furniture_id\":");
		WriteInteger(sb, v.i_new_furniture_id);
		WriteName(sb, ref first, "\"i_old_furniture_id\":");
		WriteInteger(sb, v.i_old_furniture_id);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_FurniturePlaceLogData(StringBuilder sb, FurniturePlaceLogData v)
	{
		sb.Append('{');
		bool first = true;
		WriteName(sb, ref first, "\"i_slot_id\":");
		WriteInteger(sb, v.i_slot_id);
		WriteName(sb, ref first, "\"i_sub_slot_index\":");
		WriteInteger(sb, v.i_sub_slot_index);
		WriteName(sb, ref first, "\"i_furniture_id\":");
		WriteInteger(sb, v.i_furniture_id);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_FurnitureSaveLogEvent(StringBuilder sb, FurnitureSaveLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_area_id\":");
		WriteInteger(sb, v.i_area_id);
		List<FurniturePlaceLogData> o_old_place = v.o_old_place;
		if (o_old_place != null)
		{
			WriteName(sb, ref first, "\"o_old_place\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_FurniturePlaceLogData_3E_(sb, o_old_place);
		}
		List<FurniturePlaceLogData> o_new_place = v.o_new_place;
		if (o_new_place != null)
		{
			WriteName(sb, ref first, "\"o_new_place\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_FurniturePlaceLogData_3E_(sb, o_new_place);
		}
		List<FurniturePlaceDiffLogData> o_diff = v.o_diff;
		if (o_diff != null)
		{
			WriteName(sb, ref first, "\"o_diff\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_FurniturePlaceDiffLogData_3E_(sb, o_diff);
		}
		WriteName(sb, ref first, "\"i_old_atmosphere\":");
		WriteInteger(sb, v.i_old_atmosphere);
		WriteName(sb, ref first, "\"i_new_atmosphere\":");
		WriteInteger(sb, v.i_new_atmosphere);
		WriteName(sb, ref first, "\"i_is_save\":");
		WriteInteger(sb, v.i_is_save);
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_GachaRecordClickLogEvent(StringBuilder sb, GachaRecordClickLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_GameInformationClickLogEvent(StringBuilder sb, GameInformationClickLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_GamepadActiveEvent(StringBuilder sb, GamepadActiveEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_gamepad_count\":");
		WriteInteger(sb, v.i_gamepad_count);
		WriteName(sb, ref first, "\"i_gamepad_time\":");
		WriteSingle(sb, v.i_gamepad_time);
		string s_suit_name = v.s_suit_name;
		if (s_suit_name != null)
		{
			WriteName(sb, ref first, "\"s_suit_name\":");
			WriteString(sb, s_suit_name);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_GolemHackingEndEvent(StringBuilder sb, GolemHackingEndEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		WriteName(sb, ref first, "\"i_first_pass\":");
		WriteInteger(sb, v.i_first_pass);
		WriteName(sb, ref first, "\"i_result\":");
		WriteInteger(sb, v.i_result);
		WriteName(sb, ref first, "\"i_pass_time\":");
		WriteInteger(sb, v.i_pass_time);
		WriteName(sb, ref first, "\"i_total_duration\":");
		WriteInteger(sb, v.i_total_duration);
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		List<int> o_path = v.o_path;
		if (o_path != null)
		{
			WriteName(sb, ref first, "\"o_path\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_int_3E_(sb, o_path);
		}
		WriteName(sb, ref first, "\"i_count\":");
		WriteInteger(sb, v.i_count);
		WriteName(sb, ref first, "\"i_recount\":");
		WriteInteger(sb, v.i_recount);
		WriteName(sb, ref first, "\"i_false_count\":");
		WriteInteger(sb, v.i_false_count);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_GolemHackingStartEvent(StringBuilder sb, GolemHackingStartEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteName(sb, ref first, "\"i_first_pass\":");
		WriteInteger(sb, v.i_first_pass);
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_GuessJokerExitSaveReport(StringBuilder sb, GuessJokerExitSaveReport v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_level_id\":");
		WriteInteger(sb, v.i_level_id);
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		WriteName(sb, ref first, "\"i_turn_id\":");
		WriteInteger(sb, v.i_turn_id);
		WriteName(sb, ref first, "\"i_role_hp\":");
		WriteInteger(sb, v.i_role_hp);
		WriteName(sb, ref first, "\"i_enemy_hp\":");
		WriteInteger(sb, v.i_enemy_hp);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_HangUpTimeLogData(StringBuilder sb, HangUpTimeLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string f_hang_up_time = v.f_hang_up_time;
		if (f_hang_up_time != null)
		{
			WriteName(sb, ref first, "\"f_hang_up_time\":");
			WriteString(sb, f_hang_up_time);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_HoldHandEnterLogEvent(StringBuilder sb, HoldHandEnterLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string reason = v.reason;
		if (reason != null)
		{
			WriteName(sb, ref first, "\"reason\":");
			WriteString(sb, reason);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_HoldHandExitLogEvent(StringBuilder sb, HoldHandExitLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string reason = v.reason;
		if (reason != null)
		{
			WriteName(sb, ref first, "\"reason\":");
			WriteString(sb, reason);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_HoldHandSitDownLogEvent(StringBuilder sb, HoldHandSitDownLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_IUnitLogData(StringBuilder sb, IUnitLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		sb.Append('}');
	}

	private static void Write_global_3A__3A_InitialMobileResCleanUpViewLogEvent(StringBuilder sb, InitialMobileResCleanUpViewLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_remaining_space\":");
		WriteInteger(sb, v.i_remaining_space);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		string unique_id = v.unique_id;
		if (unique_id != null)
		{
			WriteName(sb, ref first, "\"unique_id\":");
			WriteString(sb, unique_id);
		}
		string player_id = v.player_id;
		if (player_id != null)
		{
			WriteName(sb, ref first, "\"player_id\":");
			WriteString(sb, player_id);
		}
		WriteMembers_global_3A__3A_CommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_InstFightEndRecord(StringBuilder sb, InstFightEndRecord v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_inst_id\":");
		WriteInteger(sb, v.i_inst_id);
		string s_fight_roles = v.s_fight_roles;
		if (s_fight_roles != null)
		{
			WriteName(sb, ref first, "\"s_fight_roles\":");
			WriteString(sb, s_fight_roles);
		}
		string s_fight_id = v.s_fight_id;
		if (s_fight_id != null)
		{
			WriteName(sb, ref first, "\"s_fight_id\":");
			WriteString(sb, s_fight_id);
		}
		WriteName(sb, ref first, "\"i_result\":");
		WriteInteger(sb, v.i_result);
		WriteName(sb, ref first, "\"i_reason\":");
		WriteInteger(sb, v.i_reason);
		WriteName(sb, ref first, "\"i_inst_use_time\":");
		WriteInteger(sb, v.i_inst_use_time);
		WriteName(sb, ref first, "\"i_fight_use_time\":");
		WriteInteger(sb, v.i_fight_use_time);
		WriteName(sb, ref first, "\"l_acc_damage\":");
		WriteInteger(sb, v.l_acc_damage);
		WriteName(sb, ref first, "\"l_acc_shield_damage\":");
		WriteInteger(sb, v.l_acc_shield_damage);
		WriteName(sb, ref first, "\"l_acc_self_damage\":");
		WriteInteger(sb, v.l_acc_self_damage);
		WriteName(sb, ref first, "\"l_acc_skill_heal\":");
		WriteInteger(sb, v.l_acc_skill_heal);
		WriteName(sb, ref first, "\"l_acc_item_heal\":");
		WriteInteger(sb, v.l_acc_item_heal);
		WriteName(sb, ref first, "\"i_stop_times\":");
		WriteInteger(sb, v.i_stop_times);
		WriteName(sb, ref first, "\"i_damage_max\":");
		WriteInteger(sb, v.i_damage_max);
		WriteName(sb, ref first, "\"i_acc_dodge_times\":");
		WriteInteger(sb, v.i_acc_dodge_times);
		WriteName(sb, ref first, "\"i_dodge_succ_times\":");
		WriteInteger(sb, v.i_dodge_succ_times);
		WriteName(sb, ref first, "\"i_death_role_count\":");
		WriteInteger(sb, v.i_death_role_count);
		WriteName(sb, ref first, "\"i_revive_times\":");
		WriteInteger(sb, v.i_revive_times);
		WriteName(sb, ref first, "\"i_counter_attack_times\":");
		WriteInteger(sb, v.i_counter_attack_times);
		WriteName(sb, ref first, "\"i_bullet_rebound_times\":");
		WriteInteger(sb, v.i_bullet_rebound_times);
		WriteName(sb, ref first, "\"i_move_duration\":");
		WriteDouble(sb, v.i_move_duration);
		WriteName(sb, ref first, "\"i_swim_duration\":");
		WriteDouble(sb, v.i_swim_duration);
		WriteName(sb, ref first, "\"i_glide_duration\":");
		WriteDouble(sb, v.i_glide_duration);
		WriteName(sb, ref first, "\"i_climb_duration\":");
		WriteDouble(sb, v.i_climb_duration);
		WriteName(sb, ref first, "\"i_behit_duration\":");
		WriteDouble(sb, v.i_behit_duration);
		WriteName(sb, ref first, "\"i_skill_duration\":");
		WriteDouble(sb, v.i_skill_duration);
		WriteName(sb, ref first, "\"i_dash_duration\":");
		WriteDouble(sb, v.i_dash_duration);
		WriteName(sb, ref first, "\"i_other_duration\":");
		WriteDouble(sb, v.i_other_duration);
		WriteName(sb, ref first, "\"i_area_index\":");
		WriteInteger(sb, v.i_area_index);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_InstFightStartRecord(StringBuilder sb, InstFightStartRecord v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_inst_id\":");
		WriteInteger(sb, v.i_inst_id);
		string s_fight_id = v.s_fight_id;
		if (s_fight_id != null)
		{
			WriteName(sb, ref first, "\"s_fight_id\":");
			WriteString(sb, s_fight_id);
		}
		string s_fight_roles = v.s_fight_roles;
		if (s_fight_roles != null)
		{
			WriteName(sb, ref first, "\"s_fight_roles\":");
			WriteString(sb, s_fight_roles);
		}
		WriteName(sb, ref first, "\"i_start_time\":");
		WriteDouble(sb, v.i_start_time);
		WriteName(sb, ref first, "\"i_area_index\":");
		WriteInteger(sb, v.i_area_index);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_InstMonsterSkillReportLog(StringBuilder sb, InstMonsterSkillReportLog v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_inst_id\":");
		WriteInteger(sb, v.i_inst_id);
		string s_fight_id = v.s_fight_id;
		if (s_fight_id != null)
		{
			WriteName(sb, ref first, "\"s_fight_id\":");
			WriteString(sb, s_fight_id);
		}
		WriteMembers_global_3A__3A_MonsterSkillReportLog_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_InstMonsterStateRecord(StringBuilder sb, InstMonsterStateRecord v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_inst_id\":");
		WriteInteger(sb, v.i_inst_id);
		string s_fight_id = v.s_fight_id;
		if (s_fight_id != null)
		{
			WriteName(sb, ref first, "\"s_fight_id\":");
			WriteString(sb, s_fight_id);
		}
		WriteMembers_global_3A__3A_MonsterStateRecord_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_InstReactionLogRecord(StringBuilder sb, InstReactionLogRecord v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_inst_id\":");
		WriteInteger(sb, v.i_inst_id);
		string s_fight_id = v.s_fight_id;
		if (s_fight_id != null)
		{
			WriteName(sb, ref first, "\"s_fight_id\":");
			WriteString(sb, s_fight_id);
		}
		WriteMembers_global_3A__3A_ReactionLogRecord_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_InstRoleSkillReportLog(StringBuilder sb, InstRoleSkillReportLog v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_inst_id\":");
		WriteInteger(sb, v.i_inst_id);
		string s_fight_id = v.s_fight_id;
		if (s_fight_id != null)
		{
			WriteName(sb, ref first, "\"s_fight_id\":");
			WriteString(sb, s_fight_id);
		}
		WriteMembers_global_3A__3A_RoleSkillReportLog_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_InstRoleStateRecord(StringBuilder sb, InstRoleStateRecord v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_inst_id\":");
		WriteInteger(sb, v.i_inst_id);
		string s_fight_id = v.s_fight_id;
		if (s_fight_id != null)
		{
			WriteName(sb, ref first, "\"s_fight_id\":");
			WriteString(sb, s_fight_id);
		}
		WriteMembers_global_3A__3A_RoleStateRecord_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_KingShipLogEvent(StringBuilder sb, KingShipLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_step_id\":");
		WriteInteger(sb, v.i_step_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_KuroConfigMonitorData(StringBuilder sb, KuroConfigMonitorData v)
	{
		sb.Append('{');
		bool first = true;
		string ini = v.ini;
		if (ini != null)
		{
			WriteName(sb, ref first, "\"ini\":");
			WriteString(sb, ini);
		}
		string count = v.count;
		if (count != null)
		{
			WriteName(sb, ref first, "\"count\":");
			WriteString(sb, count);
		}
		string time = v.time;
		if (time != null)
		{
			WriteName(sb, ref first, "\"time\":");
			WriteString(sb, time);
		}
		sb.Append('}');
	}

	private static void Write_global_3A__3A_LifePointDrawLogEvent(StringBuilder sb, LifePointDrawLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_config_id\":");
		WriteInteger(sb, v.i_config_id);
		WriteName(sb, ref first, "\"i_group_entity_id\":");
		WriteInteger(sb, v.i_group_entity_id);
		string s_type_name = v.s_type_name;
		if (s_type_name != null)
		{
			WriteName(sb, ref first, "\"s_type_name\":");
			WriteString(sb, s_type_name);
		}
		WriteName(sb, ref first, "\"i_result\":");
		WriteInteger(sb, v.i_result);
		WriteName(sb, ref first, "\"i_try_count\":");
		WriteInteger(sb, v.i_try_count);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_LinkageClickGoEvent(StringBuilder sb, LinkageClickGoEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_activity_type\":");
		WriteInteger(sb, v.i_activity_type);
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_LinkageSwitchModuleEvent(StringBuilder sb, LinkageSwitchModuleEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_activity_type\":");
		WriteInteger(sb, v.i_activity_type);
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		WriteName(sb, ref first, "\"i_if_finish\":");
		WriteInteger(sb, v.i_if_finish);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_LogAdviceData(StringBuilder sb, LogAdviceData v)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		sb.Append('{');
		bool first = true;
		WriteName(sb, ref first, "\"id\":");
		WriteInteger(sb, v.id);
		WriteName(sb, ref first, "\"word\":");
		WriteInteger(sb, v.word);
		WriteName(sb, ref first, "\"type\":");
		WriteInteger(sb, (long)v.type);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_LoginProcessLink(StringBuilder sb, LoginProcessLink v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		string s_user_id = v.s_user_id;
		if (s_user_id != null)
		{
			WriteName(sb, ref first, "\"s_user_id\":");
			WriteString(sb, s_user_id);
		}
		string s_user_name = v.s_user_name;
		if (s_user_name != null)
		{
			WriteName(sb, ref first, "\"s_user_name\":");
			WriteString(sb, s_user_name);
		}
		string s_login_step = v.s_login_step;
		if (s_login_step != null)
		{
			WriteName(sb, ref first, "\"s_login_step\":");
			WriteString(sb, s_login_step);
		}
		string s_app_version = v.s_app_version;
		if (s_app_version != null)
		{
			WriteName(sb, ref first, "\"s_app_version\":");
			WriteString(sb, s_app_version);
		}
		string s_launcher_version = v.s_launcher_version;
		if (s_launcher_version != null)
		{
			WriteName(sb, ref first, "\"s_launcher_version\":");
			WriteString(sb, s_launcher_version);
		}
		string s_resource_version = v.s_resource_version;
		if (s_resource_version != null)
		{
			WriteName(sb, ref first, "\"s_resource_version\":");
			WriteString(sb, s_resource_version);
		}
		string s_client_version = v.s_client_version;
		if (s_client_version != null)
		{
			WriteName(sb, ref first, "\"s_client_version\":");
			WriteString(sb, s_client_version);
		}
		WriteName(sb, ref first, "\"i_error_code\":");
		WriteInteger(sb, v.i_error_code);
		string s_cpu_info = v.s_cpu_info;
		if (s_cpu_info != null)
		{
			WriteName(sb, ref first, "\"s_cpu_info\":");
			WriteString(sb, s_cpu_info);
		}
		string s_device_info = v.s_device_info;
		if (s_device_info != null)
		{
			WriteName(sb, ref first, "\"s_device_info\":");
			WriteString(sb, s_device_info);
		}
		string s_driver_date = v.s_driver_date;
		if (s_driver_date != null)
		{
			WriteName(sb, ref first, "\"s_driver_date\":");
			WriteString(sb, s_driver_date);
		}
		string s_device_id = v.s_device_id;
		if (s_device_id != null)
		{
			WriteName(sb, ref first, "\"s_device_id\":");
			WriteString(sb, s_device_id);
		}
		string s_command_line = v.s_command_line;
		if (s_command_line != null)
		{
			WriteName(sb, ref first, "\"s_command_line\":");
			WriteString(sb, s_command_line);
		}
		string s_os = v.s_os;
		if (s_os != null)
		{
			WriteName(sb, ref first, "\"s_os\":");
			WriteString(sb, s_os);
		}
		string s_os_version = v.s_os_version;
		if (s_os_version != null)
		{
			WriteName(sb, ref first, "\"s_os_version\":");
			WriteString(sb, s_os_version);
		}
		List<KuroConfigMonitorData> o_ini_info = v.o_ini_info;
		if (o_ini_info != null)
		{
			WriteName(sb, ref first, "\"o_ini_info\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_KuroConfigMonitorData_3E_(sb, o_ini_info);
		}
		string s_selected_udp_host = v.s_selected_udp_host;
		if (s_selected_udp_host != null)
		{
			WriteName(sb, ref first, "\"s_selected_udp_host\":");
			WriteString(sb, s_selected_udp_host);
		}
		WriteName(sb, ref first, "\"b_udp_host_pick_by_detection\":");
		WriteBool(sb, v.b_udp_host_pick_by_detection);
		WriteName(sb, ref first, "\"i_connect_family\":");
		WriteInteger(sb, v.i_connect_family);
		WriteName(sb, ref first, "\"i_udp_port\":");
		WriteInteger(sb, v.i_udp_port);
		string s_resolved_ip = v.s_resolved_ip;
		if (s_resolved_ip != null)
		{
			WriteName(sb, ref first, "\"s_resolved_ip\":");
			WriteString(sb, s_resolved_ip);
		}
		string s_ping_results = v.s_ping_results;
		if (s_ping_results != null)
		{
			WriteName(sb, ref first, "\"s_ping_results\":");
			WriteString(sb, s_ping_results);
		}
		string s_ping_gar_results = v.s_ping_gar_results;
		if (s_ping_gar_results != null)
		{
			WriteName(sb, ref first, "\"s_ping_gar_results\":");
			WriteString(sb, s_ping_gar_results);
		}
		WriteName(sb, ref first, "\"s_quality_version\":");
		WriteInteger(sb, v.s_quality_version);
		WriteMembers_global_3A__3A_CommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MailBindClickEvent(StringBuilder sb, MailBindClickEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_language\":");
		WriteInteger(sb, v.i_language);
		WriteName(sb, ref first, "\"i_if_binded\":");
		WriteInteger(sb, v.i_if_binded);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MailBindJumpToWebViewEvent(StringBuilder sb, MailBindJumpToWebViewEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_language\":");
		WriteInteger(sb, v.i_language);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MailJumpLogEvent(StringBuilder sb, MailJumpLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string s_mail_id = v.s_mail_id;
		if (s_mail_id != null)
		{
			WriteName(sb, ref first, "\"s_mail_id\":");
			WriteString(sb, s_mail_id);
		}
		WriteName(sb, ref first, "\"i_level\":");
		WriteInteger(sb, v.i_level);
		WriteName(sb, ref first, "\"l_received_time\":");
		WriteInteger(sb, v.l_received_time);
		WriteName(sb, ref first, "\"i_reason\":");
		WriteInteger(sb, v.i_reason);
		WriteName(sb, ref first, "\"l_take_time\":");
		WriteInteger(sb, v.l_take_time);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MainLineProgressBadgeClickLogEvent(StringBuilder sb, MainLineProgressBadgeClickLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_country_id\":");
		WriteInteger(sb, v.i_country_id);
		WriteName(sb, ref first, "\"i_status\":");
		WriteInteger(sb, v.i_status);
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MainLineProgressChapterEnterLogEvent(StringBuilder sb, MainLineProgressChapterEnterLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_country_id\":");
		WriteInteger(sb, v.i_country_id);
		WriteName(sb, ref first, "\"i_country_progress\":");
		WriteInteger(sb, v.i_country_progress);
		WriteName(sb, ref first, "\"i_chapter_id\":");
		WriteInteger(sb, v.i_chapter_id);
		WriteName(sb, ref first, "\"i_chapter_progress\":");
		WriteInteger(sb, v.i_chapter_progress);
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MainLineProgressCountryClickLogEvent(StringBuilder sb, MainLineProgressCountryClickLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_country_id\":");
		WriteInteger(sb, v.i_country_id);
		WriteName(sb, ref first, "\"i_country_progress\":");
		WriteInteger(sb, v.i_country_progress);
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MainLineProgressUnlockJumpLogEvent(StringBuilder sb, MainLineProgressUnlockJumpLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_entrance\":");
		WriteInteger(sb, v.i_entrance);
		WriteName(sb, ref first, "\"i_country_id\":");
		WriteInteger(sb, v.i_country_id);
		WriteName(sb, ref first, "\"i_chapter_id\":");
		WriteInteger(sb, v.i_chapter_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MainLineRewardActivityGotoQuestLogEvent(StringBuilder sb, MainLineRewardActivityGotoQuestLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_activity_type\":");
		WriteInteger(sb, v.i_activity_type);
		WriteName(sb, ref first, "\"i_quest_id\":");
		WriteInteger(sb, v.i_quest_id);
		WriteName(sb, ref first, "\"i_trigger\":");
		WriteInteger(sb, v.i_trigger);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MainLineRewardActivityJumpResultLogEvent(StringBuilder sb, MainLineRewardActivityJumpResultLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_activity_type\":");
		WriteInteger(sb, v.i_activity_type);
		WriteName(sb, ref first, "\"i_quest_id\":");
		WriteInteger(sb, v.i_quest_id);
		WriteName(sb, ref first, "\"i_trigger\":");
		WriteInteger(sb, v.i_trigger);
		WriteName(sb, ref first, "\"i_result\":");
		WriteInteger(sb, v.i_result);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MatchThreeLevelEnterLogData(StringBuilder sb, MatchThreeLevelEnterLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_activity_type\":");
		WriteInteger(sb, v.i_activity_type);
		WriteName(sb, ref first, "\"i_level_id\":");
		WriteInteger(sb, v.i_level_id);
		WriteName(sb, ref first, "\"i_inst_diff\":");
		WriteInteger(sb, v.i_inst_diff);
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		WriteName(sb, ref first, "\"i_role_id\":");
		WriteInteger(sb, v.i_role_id);
		WriteName(sb, ref first, "\"i_i_first_pass\":");
		WriteInteger(sb, v.i_i_first_pass);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MatchThreeLevelSettleLogData(StringBuilder sb, MatchThreeLevelSettleLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_activity_type\":");
		WriteInteger(sb, v.i_activity_type);
		WriteName(sb, ref first, "\"i_level_id\":");
		WriteInteger(sb, v.i_level_id);
		WriteName(sb, ref first, "\"i_inst_diff\":");
		WriteInteger(sb, v.i_inst_diff);
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		WriteName(sb, ref first, "\"i_role_id\":");
		WriteInteger(sb, v.i_role_id);
		WriteName(sb, ref first, "\"i_result\":");
		WriteInteger(sb, v.i_result);
		WriteName(sb, ref first, "\"i_reason\":");
		WriteInteger(sb, v.i_reason);
		WriteName(sb, ref first, "\"i_score\":");
		WriteInteger(sb, v.i_score);
		WriteName(sb, ref first, "\"i_score_limit\":");
		WriteInteger(sb, v.i_score_limit);
		WriteName(sb, ref first, "\"i_round\":");
		WriteInteger(sb, v.i_round);
		WriteName(sb, ref first, "\"i_count\":");
		WriteInteger(sb, v.i_count);
		WriteName(sb, ref first, "\"i_first_pass\":");
		WriteInteger(sb, v.i_first_pass);
		WriteName(sb, ref first, "\"i_cost_time\":");
		WriteInteger(sb, v.i_cost_time);
		string s_tag = v.s_tag;
		if (s_tag != null)
		{
			WriteName(sb, ref first, "\"s_tag\":");
			WriteString(sb, s_tag);
		}
		List<MatchThreeTargetDetailData> o_target_detail = v.o_target_detail;
		if (o_target_detail != null)
		{
			WriteName(sb, ref first, "\"o_target_detail\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_MatchThreeTargetDetailData_3E_(sb, o_target_detail);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MatchThreeTargetDetailData(StringBuilder sb, MatchThreeTargetDetailData v)
	{
		sb.Append('{');
		bool first = true;
		WriteName(sb, ref first, "\"i_big_skill\":");
		WriteInteger(sb, v.i_big_skill);
		WriteName(sb, ref first, "\"i_small_skill\":");
		WriteInteger(sb, v.i_small_skill);
		WriteName(sb, ref first, "\"i_gen_bomb\":");
		WriteInteger(sb, v.i_gen_bomb);
		WriteName(sb, ref first, "\"i_gen_cross\":");
		WriteInteger(sb, v.i_gen_cross);
		WriteName(sb, ref first, "\"i_gen_ulti\":");
		WriteInteger(sb, v.i_gen_ulti);
		WriteName(sb, ref first, "\"i_del_bomb\":");
		WriteInteger(sb, v.i_del_bomb);
		WriteName(sb, ref first, "\"i_del_cross\":");
		WriteInteger(sb, v.i_del_cross);
		WriteName(sb, ref first, "\"i_del_ulti\":");
		WriteInteger(sb, v.i_del_ulti);
		WriteName(sb, ref first, "\"i_max_score\":");
		WriteInteger(sb, v.i_max_score);
		WriteName(sb, ref first, "\"i_gen_round\":");
		WriteInteger(sb, v.i_gen_round);
		WriteName(sb, ref first, "\"i_del_glass\":");
		WriteInteger(sb, v.i_del_glass);
		WriteName(sb, ref first, "\"i_del_bott\":");
		WriteInteger(sb, v.i_del_bott);
		List<int> o_round_count = v.o_round_count;
		if (o_round_count != null)
		{
			WriteName(sb, ref first, "\"o_round_count\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_int_3E_(sb, o_round_count);
		}
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MechaChangeLogData(StringBuilder sb, MechaChangeLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_model_id\":");
		WriteInteger(sb, v.i_model_id);
		WriteName(sb, ref first, "\"f_pos_x\":");
		WriteSingle(sb, v.f_pos_x);
		WriteName(sb, ref first, "\"f_pos_y\":");
		WriteSingle(sb, v.f_pos_y);
		WriteName(sb, ref first, "\"f_pos_z\":");
		WriteSingle(sb, v.f_pos_z);
		WriteName(sb, ref first, "\"i_operation_type\":");
		WriteInteger(sb, v.i_operation_type);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MechaHoverLogData(StringBuilder sb, MechaHoverLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_model_id\":");
		WriteInteger(sb, v.i_model_id);
		WriteName(sb, ref first, "\"f_pos_x\":");
		WriteSingle(sb, v.f_pos_x);
		WriteName(sb, ref first, "\"f_pos_y\":");
		WriteSingle(sb, v.f_pos_y);
		WriteName(sb, ref first, "\"f_pos_z\":");
		WriteSingle(sb, v.f_pos_z);
		WriteName(sb, ref first, "\"i_operation_type\":");
		WriteInteger(sb, v.i_operation_type);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MechaMusicPlayLogEvent(StringBuilder sb, MechaMusicPlayLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_item_id\":");
		WriteInteger(sb, v.i_item_id);
		WriteName(sb, ref first, "\"i_album_id\":");
		WriteInteger(sb, v.i_album_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MechaSceneChangeLogEvent(StringBuilder sb, MechaSceneChangeLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_skin_id\":");
		WriteInteger(sb, v.i_skin_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MechaScoreFinishLogData(StringBuilder sb, MechaScoreFinishLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_config_id\":");
		WriteInteger(sb, v.i_config_id);
		WriteName(sb, ref first, "\"i_result_type\":");
		WriteInteger(sb, v.i_result_type);
		WriteName(sb, ref first, "\"i_score\":");
		WriteInteger(sb, v.i_score);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MechaUseTrickSkillLogData(StringBuilder sb, MechaUseTrickSkillLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_model_id\":");
		WriteInteger(sb, v.i_model_id);
		WriteName(sb, ref first, "\"i_skill_id\":");
		WriteInteger(sb, v.i_skill_id);
		WriteName(sb, ref first, "\"f_pos_x\":");
		WriteSingle(sb, v.f_pos_x);
		WriteName(sb, ref first, "\"f_pos_y\":");
		WriteSingle(sb, v.f_pos_y);
		WriteName(sb, ref first, "\"f_pos_z\":");
		WriteSingle(sb, v.f_pos_z);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MessageDecodeData(StringBuilder sb, MessageDecodeData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_kcp_conv\":");
		WriteInteger(sb, v.i_kcp_conv);
		WriteName(sb, ref first, "\"i_seq_no\":");
		WriteInteger(sb, v.i_seq_no);
		WriteName(sb, ref first, "\"i_message_id\":");
		WriteInteger(sb, v.i_message_id);
		WriteName(sb, ref first, "\"i_crc\":");
		WriteInteger(sb, v.i_crc);
		WriteName(sb, ref first, "\"i_error_code\":");
		WriteInteger(sb, v.i_error_code);
		string s_channel_id = v.s_channel_id;
		if (s_channel_id != null)
		{
			WriteName(sb, ref first, "\"s_channel_id\":");
			WriteString(sb, s_channel_id);
		}
		string s_client_ip = v.s_client_ip;
		if (s_client_ip != null)
		{
			WriteName(sb, ref first, "\"s_client_ip\":");
			WriteString(sb, s_client_ip);
		}
		string s_before_hexdump = v.s_before_hexdump;
		if (s_before_hexdump != null)
		{
			WriteName(sb, ref first, "\"s_before_hexdump\":");
			WriteString(sb, s_before_hexdump);
		}
		string s_after_hexdump = v.s_after_hexdump;
		if (s_after_hexdump != null)
		{
			WriteName(sb, ref first, "\"s_after_hexdump\":");
			WriteString(sb, s_after_hexdump);
		}
		WriteMembers_global_3A__3A_CommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MobileResCleanUpFinishLogEvent(StringBuilder sb, MobileResCleanUpFinishLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		string unique_id = v.unique_id;
		if (unique_id != null)
		{
			WriteName(sb, ref first, "\"unique_id\":");
			WriteString(sb, unique_id);
		}
		string player_id = v.player_id;
		if (player_id != null)
		{
			WriteName(sb, ref first, "\"player_id\":");
			WriteString(sb, player_id);
		}
		WriteMembers_global_3A__3A_CommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MobileResCleanUpLogEvent(StringBuilder sb, MobileResCleanUpLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_required_space\":");
		WriteInteger(sb, v.i_required_space);
		List<MobileResCleanUpLogEventContentData> o_content = v.o_content;
		if (o_content != null)
		{
			WriteName(sb, ref first, "\"o_content\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_MobileResCleanUpLogEventContentData_3E_(sb, o_content);
		}
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		string unique_id = v.unique_id;
		if (unique_id != null)
		{
			WriteName(sb, ref first, "\"unique_id\":");
			WriteString(sb, unique_id);
		}
		string player_id = v.player_id;
		if (player_id != null)
		{
			WriteName(sb, ref first, "\"player_id\":");
			WriteString(sb, player_id);
		}
		WriteMembers_global_3A__3A_CommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MobileResCleanUpLogEventContentData(StringBuilder sb, MobileResCleanUpLogEventContentData v)
	{
		sb.Append('{');
		bool first = true;
		WriteName(sb, ref first, "\"Id\":");
		WriteInteger(sb, v.Id);
		WriteName(sb, ref first, "\"Type\":");
		WriteInteger(sb, v.Type);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MonsterInfoLogData(StringBuilder sb, MonsterInfoLogData v)
	{
		sb.Append('{');
		bool first = true;
		WriteName(sb, ref first, "\"pbdata_id\":");
		WriteInteger(sb, v.pbdata_id);
		WriteName(sb, ref first, "\"config_type\":");
		WriteInteger(sb, v.config_type);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MonsterSkillReportLog(StringBuilder sb, MonsterSkillReportLog v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string s_battle_id = v.s_battle_id;
		if (s_battle_id != null)
		{
			WriteName(sb, ref first, "\"s_battle_id\":");
			WriteString(sb, s_battle_id);
		}
		WriteName(sb, ref first, "\"i_monster_id\":");
		WriteInteger(sb, v.i_monster_id);
		WriteName(sb, ref first, "\"i_monster_level\":");
		WriteInteger(sb, v.i_monster_level);
		string s_pb_model_config_id = v.s_pb_model_config_id;
		if (s_pb_model_config_id != null)
		{
			WriteName(sb, ref first, "\"s_pb_model_config_id\":");
			WriteString(sb, s_pb_model_config_id);
		}
		string s_reports = v.s_reports;
		if (s_reports != null)
		{
			WriteName(sb, ref first, "\"s_reports\":");
			WriteString(sb, s_reports);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MonsterStateRecord(StringBuilder sb, MonsterStateRecord v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string s_battle_id = v.s_battle_id;
		if (s_battle_id != null)
		{
			WriteName(sb, ref first, "\"s_battle_id\":");
			WriteString(sb, s_battle_id);
		}
		WriteName(sb, ref first, "\"i_monster_id\":");
		WriteInteger(sb, v.i_monster_id);
		WriteName(sb, ref first, "\"i_monster_level\":");
		WriteInteger(sb, v.i_monster_level);
		WriteName(sb, ref first, "\"i_kill_role_times\":");
		WriteInteger(sb, v.i_kill_role_times);
		WriteName(sb, ref first, "\"l_acc_damage\":");
		WriteInteger(sb, v.l_acc_damage);
		WriteName(sb, ref first, "\"l_acc_shield_damage\":");
		WriteInteger(sb, v.l_acc_shield_damage);
		WriteName(sb, ref first, "\"l_acc_heal_other\":");
		WriteInteger(sb, v.l_acc_heal_other);
		WriteName(sb, ref first, "\"l_acc_heal_self\":");
		WriteInteger(sb, v.l_acc_heal_self);
		WriteName(sb, ref first, "\"i_monster_result\":");
		WriteInteger(sb, v.i_monster_result);
		WriteName(sb, ref first, "\"f_pos_x\":");
		WriteSingle(sb, v.f_pos_x);
		WriteName(sb, ref first, "\"f_pos_y\":");
		WriteSingle(sb, v.f_pos_y);
		WriteName(sb, ref first, "\"f_pos_z\":");
		WriteSingle(sb, v.f_pos_z);
		WriteName(sb, ref first, "\"InitTime\":");
		WriteDouble(sb, v.InitTime);
		WriteName(sb, ref first, "\"i_acc_time\":");
		WriteInteger(sb, v.i_acc_time);
		WriteName(sb, ref first, "\"i_counter_attack_times\":");
		WriteInteger(sb, v.i_counter_attack_times);
		WriteName(sb, ref first, "\"i_monster_score\":");
		WriteInteger(sb, v.i_monster_score);
		WriteName(sb, ref first, "\"l_acc_hardness\":");
		WriteInteger(sb, v.l_acc_hardness);
		WriteName(sb, ref first, "\"l_acc_rage\":");
		WriteSingle(sb, v.l_acc_rage);
		WriteName(sb, ref first, "\"l_acc_rage_normal\":");
		WriteInteger(sb, v.l_acc_rage_normal);
		WriteName(sb, ref first, "\"l_acc_rage_counter\":");
		WriteSingle(sb, v.l_acc_rage_counter);
		WriteName(sb, ref first, "\"l_acc_rage_vision\":");
		WriteInteger(sb, v.l_acc_rage_vision);
		WriteName(sb, ref first, "\"l_acc_rage_other\":");
		WriteInteger(sb, v.l_acc_rage_other);
		string s_pb_model_config_id = v.s_pb_model_config_id;
		if (s_pb_model_config_id != null)
		{
			WriteName(sb, ref first, "\"s_pb_model_config_id\":");
			WriteString(sb, s_pb_model_config_id);
		}
		WriteName(sb, ref first, "\"i_paralysis_times\":");
		WriteInteger(sb, v.i_paralysis_times);
		WriteName(sb, ref first, "\"i_bullet_rebound_times\":");
		WriteInteger(sb, v.i_bullet_rebound_times);
		WriteName(sb, ref first, "\"l_acc_be_damaged\":");
		WriteInteger(sb, v.l_acc_be_damaged);
		WriteName(sb, ref first, "\"l_acc_part_destroy\":");
		WriteInteger(sb, v.l_acc_part_destroy);
		WriteName(sb, ref first, "\"l_acc_weakness\":");
		WriteInteger(sb, v.l_acc_weakness);
		WriteName(sb, ref first, "\"i_from_quest\":");
		WriteInteger(sb, v.i_from_quest);
		WriteName(sb, ref first, "\"i_from_play\":");
		WriteInteger(sb, v.i_from_play);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MoonChasingSource(StringBuilder sb, MoonChasingSource v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_open_way\":");
		WriteInteger(sb, v.i_open_way);
		WriteName(sb, ref first, "\"i_inst_id\":");
		WriteInteger(sb, v.i_inst_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MotorDriftLogEvent(StringBuilder sb, MotorDriftLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_drift_distance\":");
		WriteSingle(sb, v.i_drift_distance);
		WriteName(sb, ref first, "\"i_drift_time\":");
		WriteSingle(sb, v.i_drift_time);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MotorFirstSightLogEvent(StringBuilder sb, MotorFirstSightLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_view_switching\":");
		WriteSingle(sb, v.i_view_switching);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MotorSkillLogEvent(StringBuilder sb, MotorSkillLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string i_skill_id = v.i_skill_id;
		if (i_skill_id != null)
		{
			WriteName(sb, ref first, "\"i_skill_id\":");
			WriteString(sb, i_skill_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MotorSummonGetOnLogEvent(StringBuilder sb, MotorSummonGetOnLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"pos_x\":");
		WriteSingle(sb, v.pos_x);
		WriteName(sb, ref first, "\"pos_y\":");
		WriteSingle(sb, v.pos_y);
		WriteName(sb, ref first, "\"pos_z\":");
		WriteSingle(sb, v.pos_z);
		WriteName(sb, ref first, "\"operation_type\":");
		WriteInteger(sb, v.operation_type);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_MotorcycleMusicPlayLogEvent(StringBuilder sb, MotorcycleMusicPlayLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_item_id\":");
		WriteInteger(sb, v.i_item_id);
		WriteName(sb, ref first, "\"i_album_id\":");
		WriteInteger(sb, v.i_album_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_NewPlayerAdventureJumpLogEvent(StringBuilder sb, NewPlayerAdventureJumpLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_roleid_id\":");
		WriteInteger(sb, v.i_roleid_id);
		WriteName(sb, ref first, "\"i_inst_type\":");
		WriteInteger(sb, v.i_inst_type);
		WriteName(sb, ref first, "\"i_inst_id\":");
		WriteInteger(sb, v.i_inst_id);
		WriteName(sb, ref first, "\"i_time_left\":");
		WriteInteger(sb, v.i_time_left);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_NewPlayerSupportEntranceClickLogEvent(StringBuilder sb, NewPlayerSupportEntranceClickLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_entrance_id\":");
		WriteInteger(sb, v.i_entrance_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_NewTowerClickMedalEvent(StringBuilder sb, NewTowerClickMedalEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_season_id\":");
		WriteInteger(sb, v.i_season_id);
		WriteName(sb, ref first, "\"i_item_id\":");
		WriteInteger(sb, v.i_item_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_NewTowerClickMedalSkipEvent(StringBuilder sb, NewTowerClickMedalSkipEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_season_id\":");
		WriteInteger(sb, v.i_season_id);
		WriteName(sb, ref first, "\"i_item_id\":");
		WriteInteger(sb, v.i_item_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_NewTowerEnterMedalEvent(StringBuilder sb, NewTowerEnterMedalEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_season_id\":");
		WriteInteger(sb, v.i_season_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_NewTowerMedalShareEvent(StringBuilder sb, NewTowerMedalShareEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_season_id\":");
		WriteInteger(sb, v.i_season_id);
		string s_item_id = v.s_item_id;
		if (s_item_id != null)
		{
			WriteName(sb, ref first, "\"s_item_id\":");
			WriteString(sb, s_item_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_NewTowerRewardPreviewEvent(StringBuilder sb, NewTowerRewardPreviewEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_goods_id\":");
		WriteInteger(sb, v.i_goods_id);
		WriteName(sb, ref first, "\"i_item_id\":");
		WriteInteger(sb, v.i_item_id);
		WriteName(sb, ref first, "\"i_skin_id\":");
		WriteInteger(sb, v.i_skin_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_NextVersionContentLogEvent(StringBuilder sb, NextVersionContentLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_second_tab\":");
		WriteInteger(sb, v.i_second_tab);
		WriteName(sb, ref first, "\"i_third_tab\":");
		WriteInteger(sb, v.i_third_tab);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_NoticeClickLogEvent(StringBuilder sb, NoticeClickLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_OnBattlePassOperationLogEvent(StringBuilder sb, OnBattlePassOperationLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_operation_type\":");
		WriteInteger(sb, v.i_operation_type);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_OnClickActivityCategorytab(StringBuilder sb, OnClickActivityCategorytab v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		List<ActivityLogReportInfo> o_content = v.o_content;
		if (o_content != null)
		{
			WriteName(sb, ref first, "\"o_content\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_ActivityLogReportInfo_3E_(sb, o_content);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_OnClickAddCurrencyLogEvent(StringBuilder sb, OnClickAddCurrencyLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_OnClickBattlePassTabViewLogEvent(StringBuilder sb, OnClickBattlePassTabViewLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_tabIndex\":");
		WriteInteger(sb, v.i_tabIndex);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_OnClickFunctionItemLogEvent(StringBuilder sb, OnClickFunctionItemLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_OnClickFunctionViewButtonLogEvent(StringBuilder sb, OnClickFunctionViewButtonLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_OnClickGachaOperationLogEvent(StringBuilder sb, OnClickGachaOperationLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_gacha_id\":");
		WriteInteger(sb, v.i_gacha_id);
		WriteName(sb, ref first, "\"i_operation_type\":");
		WriteInteger(sb, v.i_operation_type);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_OnClickGachaScrollLogEvent(StringBuilder sb, OnClickGachaScrollLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_gacha_id\":");
		WriteInteger(sb, v.i_gacha_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_OnClickGachaTryRoleLogEvent(StringBuilder sb, OnClickGachaTryRoleLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_gacha_id\":");
		WriteInteger(sb, v.i_gacha_id);
		WriteName(sb, ref first, "\"i_role_id\":");
		WriteInteger(sb, v.i_role_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_OnClickPayShopItemLogEvent(StringBuilder sb, OnClickPayShopItemLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		WriteName(sb, ref first, "\"i_shop_id\":");
		WriteInteger(sb, v.i_shop_id);
		WriteName(sb, ref first, "\"i_tab_id\":");
		WriteInteger(sb, v.i_tab_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_OnClickPayShopTabLogEvent(StringBuilder sb, OnClickPayShopTabLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_shop_id\":");
		WriteInteger(sb, v.i_shop_id);
		WriteName(sb, ref first, "\"i_tab_id\":");
		WriteInteger(sb, v.i_tab_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_OnClickRechargeItemLogEvent(StringBuilder sb, OnClickRechargeItemLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		WriteName(sb, ref first, "\"i_shop_id\":");
		WriteInteger(sb, v.i_shop_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_OnClickRecommendMechaSkinButtonLogEvent(StringBuilder sb, OnClickRecommendMechaSkinButtonLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_operation_type\":");
		WriteInteger(sb, v.i_operation_type);
		WriteName(sb, ref first, "\"i_item_id\":");
		WriteInteger(sb, v.i_item_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_OnClickRecommendSkinButtonLogEvent(StringBuilder sb, OnClickRecommendSkinButtonLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_operation_type\":");
		WriteInteger(sb, v.i_operation_type);
		WriteName(sb, ref first, "\"i_item_id\":");
		WriteInteger(sb, v.i_item_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_OnClickShortMessageLogEvent(StringBuilder sb, OnClickShortMessageLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteName(sb, ref first, "\"i_role_id\":");
		WriteInteger(sb, v.i_role_id);
		WriteName(sb, ref first, "\"l_received_time\":");
		WriteInteger(sb, v.l_received_time);
		WriteName(sb, ref first, "\"i_config_id\":");
		WriteInteger(sb, v.i_config_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_OnConfirmGachaSelectionLogEvent(StringBuilder sb, OnConfirmGachaSelectionLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteName(sb, ref first, "\"i_roleid_id\":");
		WriteInteger(sb, v.i_roleid_id);
		WriteName(sb, ref first, "\"i_time_left\":");
		WriteInteger(sb, v.i_time_left);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_OnJumpInShortMessageLogEvent(StringBuilder sb, OnJumpInShortMessageLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteName(sb, ref first, "\"i_role_id\":");
		WriteInteger(sb, v.i_role_id);
		WriteName(sb, ref first, "\"l_received_time\":");
		WriteInteger(sb, v.l_received_time);
		WriteName(sb, ref first, "\"i_trigger_type\":");
		WriteInteger(sb, v.i_trigger_type);
		WriteName(sb, ref first, "\"i_config_id\":");
		WriteInteger(sb, v.i_config_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_OnOpenGiftPackageDetailsViewLogEvent(StringBuilder sb, OnOpenGiftPackageDetailsViewLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		WriteName(sb, ref first, "\"i_shop_id\":");
		WriteInteger(sb, v.i_shop_id);
		WriteName(sb, ref first, "\"i_tab_id\":");
		WriteInteger(sb, v.i_tab_id);
		WriteName(sb, ref first, "\"i_buy_through_third_party\":");
		WriteInteger(sb, v.i_buy_through_third_party);
		WriteName(sb, ref first, "\"i_position_id\":");
		WriteInteger(sb, v.i_position_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_OnOpenPhoneViewLogEvent(StringBuilder sb, OnOpenPhoneViewLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_open_way\":");
		WriteInteger(sb, v.i_open_way);
		WriteName(sb, ref first, "\"i_reason\":");
		WriteInteger(sb, v.i_reason);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_OnSelectShortMessageLogEvent(StringBuilder sb, OnSelectShortMessageLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteName(sb, ref first, "\"i_reason\":");
		WriteInteger(sb, v.i_reason);
		WriteName(sb, ref first, "\"l_received_time\":");
		WriteInteger(sb, v.l_received_time);
		WriteName(sb, ref first, "\"i_role_id\":");
		WriteInteger(sb, v.i_role_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ParallelDownloadConfirmBoxOperation(StringBuilder sb, ParallelDownloadConfirmBoxOperation v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_PeriodicActivityRedAppearReport(StringBuilder sb, PeriodicActivityRedAppearReport v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_round\":");
		WriteInteger(sb, v.i_round);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_PeriodicActivityRedClearReport(StringBuilder sb, PeriodicActivityRedClearReport v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_round\":");
		WriteInteger(sb, v.i_round);
		WriteName(sb, ref first, "\"i_result\":");
		WriteInteger(sb, v.i_result);
		WriteName(sb, ref first, "\"i_way\":");
		WriteInteger(sb, v.i_way);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_PeriodicActivityRewardAppearReport(StringBuilder sb, PeriodicActivityRewardAppearReport v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_round\":");
		WriteInteger(sb, v.i_round);
		WriteName(sb, ref first, "\"i_step_id\":");
		WriteInteger(sb, v.i_step_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_PeriodicActivityRewardClearReport(StringBuilder sb, PeriodicActivityRewardClearReport v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_round\":");
		WriteInteger(sb, v.i_round);
		WriteName(sb, ref first, "\"i_step_id\":");
		WriteInteger(sb, v.i_step_id);
		WriteName(sb, ref first, "\"i_way\":");
		WriteInteger(sb, v.i_way);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_PhantomArenaDeckUpdateEvent(StringBuilder sb, PhantomArenaDeckUpdateEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_deck_order\":");
		WriteInteger(sb, v.i_deck_order);
		string s_deck_name = v.s_deck_name;
		if (s_deck_name != null)
		{
			WriteName(sb, ref first, "\"s_deck_name\":");
			WriteString(sb, s_deck_name);
		}
		WriteName(sb, ref first, "\"i_operation\":");
		WriteInteger(sb, v.i_operation);
		PhantomArenaReportCardInfo[] o_deck_info = v.o_deck_info;
		if (o_deck_info != null)
		{
			WriteName(sb, ref first, "\"o_deck_info\":");
			WriteList_global_3A__3A_CSharpScript_2E_Game_2E_Module_2E_PhantomArena_2E_PhantomArenaReportCardInfo_5B__5D_(sb, o_deck_info);
		}
		string o_build_click = v.o_build_click;
		if (o_build_click != null)
		{
			WriteName(sb, ref first, "\"o_build_click\":");
			WriteString(sb, o_build_click);
		}
		WriteName(sb, ref first, "\"i_build_id\":");
		WriteInteger(sb, v.i_build_id);
		WriteName(sb, ref first, "\"i_deck_status\":");
		WriteInteger(sb, v.i_deck_status);
		WriteName(sb, ref first, "\"i_special_effect\":");
		WriteInteger(sb, v.i_special_effect);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_PhantomDiscardLockPlanReport(StringBuilder sb, PhantomDiscardLockPlanReport v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_suit_id\":");
		WriteInteger(sb, v.i_suit_id);
		WriteName(sb, ref first, "\"i_success\":");
		WriteInteger(sb, v.i_success);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteName(sb, ref first, "\"i_if_finish\":");
		WriteInteger(sb, v.i_if_finish);
		List<PhantomDiscardPlanPlanLogData> o_setting_plan = v.o_setting_plan;
		if (o_setting_plan != null)
		{
			WriteName(sb, ref first, "\"o_setting_plan\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_PhantomDiscardPlanPlanLogData_3E_(sb, o_setting_plan);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_PhantomDiscardPlanAutoDiscardFiveReport(StringBuilder sb, PhantomDiscardPlanAutoDiscardFiveReport v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_PhantomDiscardPlanPlanLogData(StringBuilder sb, PhantomDiscardPlanPlanLogData v)
	{
		sb.Append('{');
		bool first = true;
		WriteName(sb, ref first, "\"i_cost\":");
		WriteInteger(sb, v.i_cost);
		List<int> s_setting = v.s_setting;
		if (s_setting != null)
		{
			WriteName(sb, ref first, "\"s_setting\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_int_3E_(sb, s_setting);
		}
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_PhantomDiscardPlanRecycleReport(StringBuilder sb, PhantomDiscardPlanRecycleReport v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteName(sb, ref first, "\"i_operation\":");
		WriteInteger(sb, v.i_operation);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_PhantomDiscardPlanShareReport(StringBuilder sb, PhantomDiscardPlanShareReport v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		string s_my_code = v.s_my_code;
		if (s_my_code != null)
		{
			WriteName(sb, ref first, "\"s_my_code\":");
			WriteString(sb, s_my_code);
		}
		string s_others_code = v.s_others_code;
		if (s_others_code != null)
		{
			WriteName(sb, ref first, "\"s_others_code\":");
			WriteString(sb, s_others_code);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_PhantomDiscardPlanSmartDiscardConfirmReport(StringBuilder sb, PhantomDiscardPlanSmartDiscardConfirmReport v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_PhantomDiscardPlanSmartDiscardReport(StringBuilder sb, PhantomDiscardPlanSmartDiscardReport v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_PhonographPlayLogEvent(StringBuilder sb, PhonographPlayLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_item_id\":");
		WriteInteger(sb, v.i_item_id);
		WriteName(sb, ref first, "\"i_album_id\":");
		WriteInteger(sb, v.i_album_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_PhotographTakePhotoLogData(StringBuilder sb, PhotographTakePhotoLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_area_id\":");
		WriteInteger(sb, v.i_area_id);
		WriteName(sb, ref first, "\"i_father_area_id\":");
		WriteInteger(sb, v.i_father_area_id);
		WriteName(sb, ref first, "\"f_pos_x\":");
		WriteSingle(sb, v.f_pos_x);
		WriteName(sb, ref first, "\"f_pos_y\":");
		WriteSingle(sb, v.f_pos_y);
		WriteName(sb, ref first, "\"f_pos_z\":");
		WriteSingle(sb, v.f_pos_z);
		WriteName(sb, ref first, "\"i_role_id\":");
		WriteInteger(sb, v.i_role_id);
		WriteName(sb, ref first, "\"i_mode\":");
		WriteInteger(sb, v.i_mode);
		WriteName(sb, ref first, "\"i_rotate\":");
		WriteInteger(sb, v.i_rotate);
		WriteName(sb, ref first, "\"i_zoom\":");
		WriteInteger(sb, v.i_zoom);
		WriteName(sb, ref first, "\"f_radius\":");
		WriteSingle(sb, v.f_radius);
		WriteName(sb, ref first, "\"f_focus_distance\":");
		WriteSingle(sb, v.f_focus_distance);
		WriteName(sb, ref first, "\"i_line\":");
		WriteInteger(sb, v.i_line);
		WriteName(sb, ref first, "\"i_hide\":");
		WriteInteger(sb, v.i_hide);
		WriteName(sb, ref first, "\"i_face\":");
		WriteInteger(sb, v.i_face);
		WriteName(sb, ref first, "\"i_camera\":");
		WriteInteger(sb, v.i_camera);
		WriteName(sb, ref first, "\"i_action\":");
		WriteInteger(sb, v.i_action);
		WriteName(sb, ref first, "\"i_expression\":");
		WriteInteger(sb, v.i_expression);
		WriteName(sb, ref first, "\"i_filter\":");
		WriteInteger(sb, v.i_filter);
		WriteName(sb, ref first, "\"i_filter_intensity\":");
		WriteInteger(sb, v.i_filter_intensity);
		WriteName(sb, ref first, "\"i_light\":");
		WriteInteger(sb, v.i_light);
		WriteName(sb, ref first, "\"i_light_direction\":");
		WriteInteger(sb, v.i_light_direction);
		string s_time = v.s_time;
		if (s_time != null)
		{
			WriteName(sb, ref first, "\"s_time\":");
			WriteString(sb, s_time);
		}
		WriteName(sb, ref first, "\"i_weather\":");
		WriteInteger(sb, v.i_weather);
		WriteName(sb, ref first, "\"i_wind\":");
		WriteInteger(sb, v.i_wind);
		WriteName(sb, ref first, "\"i_wind_intensity\":");
		WriteInteger(sb, v.i_wind_intensity);
		WriteName(sb, ref first, "\"i_vibe\":");
		WriteInteger(sb, v.i_vibe);
		WriteName(sb, ref first, "\"i_frame\":");
		WriteInteger(sb, v.i_frame);
		WriteName(sb, ref first, "\"i_watermark\":");
		WriteInteger(sb, v.i_watermark);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_PhotographerLogData(StringBuilder sb, PhotographerLogData v)
	{
		sb.Append('{');
		bool first = true;
		WriteName(sb, ref first, "\"i_area_id\":");
		WriteInteger(sb, v.i_area_id);
		WriteName(sb, ref first, "\"i_father_area_id\":");
		WriteInteger(sb, v.i_father_area_id);
		WriteName(sb, ref first, "\"f_pos_x\":");
		WriteSingle(sb, v.f_pos_x);
		WriteName(sb, ref first, "\"f_pos_y\":");
		WriteSingle(sb, v.f_pos_y);
		WriteName(sb, ref first, "\"f_pos_z\":");
		WriteSingle(sb, v.f_pos_z);
		WriteName(sb, ref first, "\"i_motion\":");
		WriteInteger(sb, v.i_motion);
		WriteName(sb, ref first, "\"i_expression\":");
		WriteInteger(sb, v.i_expression);
		WriteName(sb, ref first, "\"i_role_id\":");
		WriteInteger(sb, v.i_role_id);
		WriteName(sb, ref first, "\"i_shot_option\":");
		WriteInteger(sb, v.i_shot_option);
		WriteName(sb, ref first, "\"i_self_option\":");
		WriteInteger(sb, v.i_self_option);
		WriteName(sb, ref first, "\"i_info_option\":");
		WriteInteger(sb, v.i_info_option);
		WriteName(sb, ref first, "\"i_dof_option\":");
		WriteInteger(sb, v.i_dof_option);
		WriteName(sb, ref first, "\"i_filter_id\":");
		WriteInteger(sb, v.i_filter_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_PlayFlowLogData(StringBuilder sb, PlayFlowLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_bubble_type\":");
		WriteInteger(sb, v.i_bubble_type);
		string s_flow_file = v.s_flow_file;
		if (s_flow_file != null)
		{
			WriteName(sb, ref first, "\"s_flow_file\":");
			WriteString(sb, s_flow_file);
		}
		WriteName(sb, ref first, "\"i_flow_id\":");
		WriteInteger(sb, v.i_flow_id);
		WriteName(sb, ref first, "\"i_flow_status_id\":");
		WriteInteger(sb, v.i_flow_status_id);
		WriteName(sb, ref first, "\"i_config_id\":");
		WriteInteger(sb, v.i_config_id);
		WriteName(sb, ref first, "\"i_area_id\":");
		WriteInteger(sb, v.i_area_id);
		WriteName(sb, ref first, "\"i_father_area_id\":");
		WriteInteger(sb, v.i_father_area_id);
		WriteName(sb, ref first, "\"f_pos_x\":");
		WriteSingle(sb, v.f_pos_x);
		WriteName(sb, ref first, "\"f_pos_y\":");
		WriteSingle(sb, v.f_pos_y);
		WriteName(sb, ref first, "\"f_pos_z\":");
		WriteSingle(sb, v.f_pos_z);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_PlayerCommonLogData(StringBuilder sb, PlayerCommonLogData v)
	{
		sb.Append('{');
		bool first = true;
		string player_id = v.player_id;
		if (player_id != null)
		{
			WriteName(sb, ref first, "\"player_id\":");
			WriteString(sb, player_id);
		}
		string unique_id = v.unique_id;
		if (unique_id != null)
		{
			WriteName(sb, ref first, "\"unique_id\":");
			WriteString(sb, unique_id);
		}
		string world_level = v.world_level;
		if (world_level != null)
		{
			WriteName(sb, ref first, "\"world_level\":");
			WriteString(sb, world_level);
		}
		string player_level = v.player_level;
		if (player_level != null)
		{
			WriteName(sb, ref first, "\"player_level\":");
			WriteString(sb, player_level);
		}
		string region = v.region;
		if (region != null)
		{
			WriteName(sb, ref first, "\"region\":");
			WriteString(sb, region);
		}
		string client_platform = v.client_platform;
		if (client_platform != null)
		{
			WriteName(sb, ref first, "\"client_platform\":");
			WriteString(sb, client_platform);
		}
		string net_status = v.net_status;
		if (net_status != null)
		{
			WriteName(sb, ref first, "\"net_status\":");
			WriteString(sb, net_status);
		}
		string device_id = v.device_id;
		if (device_id != null)
		{
			WriteName(sb, ref first, "\"device_id\":");
			WriteString(sb, device_id);
		}
		string world_own_id = v.world_own_id;
		if (world_own_id != null)
		{
			WriteName(sb, ref first, "\"world_own_id\":");
			WriteString(sb, world_own_id);
		}
		WriteMembers_global_3A__3A_CommonLogData(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_PlayerCommonLogData1(StringBuilder sb, PlayerCommonLogData1 v)
	{
		sb.Append('{');
		bool first = true;
		string i_inst_id = v.i_inst_id;
		if (i_inst_id != null)
		{
			WriteName(sb, ref first, "\"i_inst_id\":");
			WriteString(sb, i_inst_id);
		}
		string i_cost_time = v.i_cost_time;
		if (i_cost_time != null)
		{
			WriteName(sb, ref first, "\"i_cost_time\":");
			WriteString(sb, i_cost_time);
		}
		string s_device_type = v.s_device_type;
		if (s_device_type != null)
		{
			WriteName(sb, ref first, "\"s_device_type\":");
			WriteString(sb, s_device_type);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_PreDownloadDownloadModeSuccessRecord(StringBuilder sb, PreDownloadDownloadModeSuccessRecord v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_download_mode\":");
		WriteInteger(sb, v.i_download_mode);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_PreDownloadDownloadModeSwitchRecord(StringBuilder sb, PreDownloadDownloadModeSwitchRecord v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_download_mode\":");
		WriteInteger(sb, v.i_download_mode);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_PreDownloadDownloadNoSpaceBeforeStartRecord(StringBuilder sb, PreDownloadDownloadNoSpaceBeforeStartRecord v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_required_space\":");
		WriteInteger(sb, v.i_required_space);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_PreDownloadEntranceRecord(StringBuilder sb, PreDownloadEntranceRecord v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_entrance_id\":");
		WriteInteger(sb, v.i_entrance_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_PreDownloadPauseRecord(StringBuilder sb, PreDownloadPauseRecord v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_pause_reason\":");
		WriteInteger(sb, v.i_pause_reason);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_QuestDiscoverLogData(StringBuilder sb, QuestDiscoverLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_quest_id\":");
		WriteInteger(sb, v.i_quest_id);
		WriteName(sb, ref first, "\"i_quest_type\":");
		WriteInteger(sb, v.i_quest_type);
		WriteName(sb, ref first, "\"i_icon_distance\":");
		WriteInteger(sb, v.i_icon_distance);
		WriteName(sb, ref first, "\"i_area_id\":");
		WriteInteger(sb, v.i_area_id);
		WriteName(sb, ref first, "\"i_father_area_id\":");
		WriteInteger(sb, v.i_father_area_id);
		WriteName(sb, ref first, "\"f_pos_x\":");
		WriteSingle(sb, v.f_pos_x);
		WriteName(sb, ref first, "\"f_pos_y\":");
		WriteSingle(sb, v.f_pos_y);
		WriteName(sb, ref first, "\"f_pos_z\":");
		WriteSingle(sb, v.f_pos_z);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_QuestTreeClickAcceptableLogEvent(StringBuilder sb, QuestTreeClickAcceptableLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_chapter_id\":");
		WriteInteger(sb, v.i_chapter_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_QuestTreeClickLogEvent(StringBuilder sb, QuestTreeClickLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_chapter_id\":");
		WriteInteger(sb, v.i_chapter_id);
		WriteName(sb, ref first, "\"i_quest_id\":");
		WriteInteger(sb, v.i_quest_id);
		WriteName(sb, ref first, "\"i_quest_status\":");
		WriteInteger(sb, v.i_quest_status);
		WriteName(sb, ref first, "\"i_quest_type\":");
		WriteInteger(sb, v.i_quest_type);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_QuestTreeEnterLogEvent(StringBuilder sb, QuestTreeEnterLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_QuestTreeJumpLogEvent(StringBuilder sb, QuestTreeJumpLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_chapter_id\":");
		WriteInteger(sb, v.i_chapter_id);
		WriteName(sb, ref first, "\"i_quest_id\":");
		WriteInteger(sb, v.i_quest_id);
		WriteName(sb, ref first, "\"i_quest_status\":");
		WriteInteger(sb, v.i_quest_status);
		WriteName(sb, ref first, "\"i_quest_type\":");
		WriteInteger(sb, v.i_quest_type);
		WriteName(sb, ref first, "\"i_motion\":");
		WriteInteger(sb, v.i_motion);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_QuestViewEnterLogEvent(StringBuilder sb, QuestViewEnterLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ReactionLogRecord(StringBuilder sb, ReactionLogRecord v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string s_battle_id = v.s_battle_id;
		if (s_battle_id != null)
		{
			WriteName(sb, ref first, "\"s_battle_id\":");
			WriteString(sb, s_battle_id);
		}
		string s_reports = v.s_reports;
		if (s_reports != null)
		{
			WriteName(sb, ref first, "\"s_reports\":");
			WriteString(sb, s_reports);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_RecallDownLoadDialogLogEvent(StringBuilder sb, RecallDownLoadDialogLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_recall_id\":");
		WriteInteger(sb, v.i_recall_id);
		WriteName(sb, ref first, "\"b_if_storage_alert\":");
		WriteBool(sb, v.b_if_storage_alert);
		WriteName(sb, ref first, "\"i_required_space\":");
		WriteInteger(sb, v.i_required_space);
		WriteName(sb, ref first, "\"i_remaining_space\":");
		WriteInteger(sb, v.i_remaining_space);
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		WriteMembers_global_3A__3A_CommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_RecallQuestClickLogEvent(StringBuilder sb, RecallQuestClickLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_recall_id\":");
		WriteInteger(sb, v.i_recall_id);
		WriteName(sb, ref first, "\"i_result\":");
		WriteInteger(sb, v.i_result);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ReconvProcessLink(StringBuilder sb, ReconvProcessLink v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		string s_player_id = v.s_player_id;
		if (s_player_id != null)
		{
			WriteName(sb, ref first, "\"s_player_id\":");
			WriteString(sb, s_player_id);
		}
		string s_user_id = v.s_user_id;
		if (s_user_id != null)
		{
			WriteName(sb, ref first, "\"s_user_id\":");
			WriteString(sb, s_user_id);
		}
		string s_user_name = v.s_user_name;
		if (s_user_name != null)
		{
			WriteName(sb, ref first, "\"s_user_name\":");
			WriteString(sb, s_user_name);
		}
		string s_reconv_step = v.s_reconv_step;
		if (s_reconv_step != null)
		{
			WriteName(sb, ref first, "\"s_reconv_step\":");
			WriteString(sb, s_reconv_step);
		}
		string s_app_version = v.s_app_version;
		if (s_app_version != null)
		{
			WriteName(sb, ref first, "\"s_app_version\":");
			WriteString(sb, s_app_version);
		}
		string s_launcher_version = v.s_launcher_version;
		if (s_launcher_version != null)
		{
			WriteName(sb, ref first, "\"s_launcher_version\":");
			WriteString(sb, s_launcher_version);
		}
		string s_resource_version = v.s_resource_version;
		if (s_resource_version != null)
		{
			WriteName(sb, ref first, "\"s_resource_version\":");
			WriteString(sb, s_resource_version);
		}
		string s_client_version = v.s_client_version;
		if (s_client_version != null)
		{
			WriteName(sb, ref first, "\"s_client_version\":");
			WriteString(sb, s_client_version);
		}
		WriteName(sb, ref first, "\"i_error_code\":");
		WriteInteger(sb, v.i_error_code);
		WriteMembers_global_3A__3A_CommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_RedNameMonsterBtnClickLogData(StringBuilder sb, RedNameMonsterBtnClickLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_btn_id\":");
		WriteInteger(sb, v.i_btn_id);
		WriteName(sb, ref first, "\"i_mark_id\":");
		WriteInteger(sb, v.i_mark_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_RedNameMonsterEnterBattleLogData(StringBuilder sb, RedNameMonsterEnterBattleLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_monster_id\":");
		WriteInteger(sb, v.i_monster_id);
		List<int> o_team_character = v.o_team_character;
		if (o_team_character != null)
		{
			WriteName(sb, ref first, "\"o_team_character\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_int_3E_(sb, o_team_character);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_RoleDevLogEvent(StringBuilder sb, RoleDevLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_role_id\":");
		WriteInteger(sb, v.i_role_id);
		WriteName(sb, ref first, "\"i_role_type\":");
		WriteInteger(sb, v.i_role_type);
		WriteName(sb, ref first, "\"i_main_page\":");
		WriteInteger(sb, v.i_main_page);
		WriteName(sb, ref first, "\"i_sub_page\":");
		WriteInteger(sb, v.i_sub_page);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteName(sb, ref first, "\"i_status\":");
		WriteInteger(sb, v.i_status);
		WriteName(sb, ref first, "\"i_core\":");
		WriteInteger(sb, v.i_core);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_RoleDevelopSkillRecommendClickLogEvent(StringBuilder sb, RoleDevelopSkillRecommendClickLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_role_id\":");
		WriteInteger(sb, v.i_role_id);
		WriteName(sb, ref first, "\"i_operation\":");
		WriteInteger(sb, v.i_operation);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_RoleLangCustomSettingEvent(StringBuilder sb, RoleLangCustomSettingEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_language\":");
		WriteInteger(sb, v.i_language);
		WriteName(sb, ref first, "\"i_cover\":");
		WriteInteger(sb, v.i_cover);
		WriteName(sb, ref first, "\"i_way\":");
		WriteInteger(sb, v.i_way);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_RoleSkillInputLogEvent(StringBuilder sb, RoleSkillInputLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_RoleSkillReportLog(StringBuilder sb, RoleSkillReportLog v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string s_battle_id = v.s_battle_id;
		if (s_battle_id != null)
		{
			WriteName(sb, ref first, "\"s_battle_id\":");
			WriteString(sb, s_battle_id);
		}
		WriteName(sb, ref first, "\"i_role_id\":");
		WriteInteger(sb, v.i_role_id);
		WriteName(sb, ref first, "\"i_role_level\":");
		WriteInteger(sb, v.i_role_level);
		WriteName(sb, ref first, "\"i_role_quality\":");
		WriteInteger(sb, v.i_role_quality);
		string s_reports = v.s_reports;
		if (s_reports != null)
		{
			WriteName(sb, ref first, "\"s_reports\":");
			WriteString(sb, s_reports);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_RoleSkillTreeLogEvent(StringBuilder sb, RoleSkillTreeLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_RoleSpineButtonClickLogEvent(StringBuilder sb, RoleSpineButtonClickLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_role_id\":");
		WriteInteger(sb, v.i_role_id);
		WriteName(sb, ref first, "\"i_skin_id\":");
		WriteInteger(sb, v.i_skin_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_RoleStateRecord(StringBuilder sb, RoleStateRecord v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string s_battle_id = v.s_battle_id;
		if (s_battle_id != null)
		{
			WriteName(sb, ref first, "\"s_battle_id\":");
			WriteString(sb, s_battle_id);
		}
		WriteName(sb, ref first, "\"i_role_id\":");
		WriteInteger(sb, v.i_role_id);
		WriteName(sb, ref first, "\"i_role_type\":");
		WriteInteger(sb, v.i_role_type);
		WriteName(sb, ref first, "\"i_role_level\":");
		WriteInteger(sb, v.i_role_level);
		WriteName(sb, ref first, "\"i_role_quality\":");
		WriteInteger(sb, v.i_role_quality);
		WriteName(sb, ref first, "\"i_role_reson\":");
		WriteInteger(sb, v.i_role_reson);
		WriteName(sb, ref first, "\"i_vision_skill_id\":");
		WriteInteger(sb, v.i_vision_skill_id);
		WriteName(sb, ref first, "\"i_vision_skill_level\":");
		WriteInteger(sb, v.i_vision_skill_level);
		WriteName(sb, ref first, "\"i_weapon_id\":");
		WriteInteger(sb, v.i_weapon_id);
		WriteName(sb, ref first, "\"i_weapon_type\":");
		WriteInteger(sb, v.i_weapon_type);
		WriteName(sb, ref first, "\"i_weapon_quality\":");
		WriteInteger(sb, v.i_weapon_quality);
		WriteName(sb, ref first, "\"i_weapon_level\":");
		WriteInteger(sb, v.i_weapon_level);
		WriteName(sb, ref first, "\"i_hp_max\":");
		WriteDouble(sb, v.i_hp_max);
		WriteName(sb, ref first, "\"i_begin_hp\":");
		WriteDouble(sb, v.i_begin_hp);
		WriteName(sb, ref first, "\"i_end_hp\":");
		WriteDouble(sb, v.i_end_hp);
		WriteName(sb, ref first, "\"i_death_times\":");
		WriteInteger(sb, v.i_death_times);
		WriteName(sb, ref first, "\"i_revive_times\":");
		WriteInteger(sb, v.i_revive_times);
		WriteName(sb, ref first, "\"l_acc_damage\":");
		WriteInteger(sb, v.l_acc_damage);
		WriteName(sb, ref first, "\"l_acc_shield_damage\":");
		WriteInteger(sb, v.l_acc_shield_damage);
		WriteName(sb, ref first, "\"TotalGetDamage\":");
		WriteInteger(sb, v.TotalGetDamage);
		WriteName(sb, ref first, "\"TotalGetDamageTimes\":");
		WriteInteger(sb, v.TotalGetDamageTimes);
		WriteName(sb, ref first, "\"l_acc_heal_self\":");
		WriteInteger(sb, v.l_acc_heal_self);
		WriteName(sb, ref first, "\"l_acc_heal_other\":");
		WriteInteger(sb, v.l_acc_heal_other);
		WriteName(sb, ref first, "\"l_acc_item_heal\":");
		WriteInteger(sb, v.l_acc_item_heal);
		WriteName(sb, ref first, "\"i_acc_dodge_times\":");
		WriteInteger(sb, v.i_acc_dodge_times);
		WriteName(sb, ref first, "\"i_dodge_succ_times\":");
		WriteInteger(sb, v.i_dodge_succ_times);
		WriteName(sb, ref first, "\"i_enter_times\":");
		WriteInteger(sb, v.i_enter_times);
		WriteName(sb, ref first, "\"i_leave_times\":");
		WriteInteger(sb, v.i_leave_times);
		WriteName(sb, ref first, "\"LastGoToBattleTimePoint\":");
		WriteDouble(sb, v.LastGoToBattleTimePoint);
		WriteName(sb, ref first, "\"i_acc_time\":");
		WriteDouble(sb, v.i_acc_time);
		WriteName(sb, ref first, "\"i_use_item_count\":");
		WriteInteger(sb, v.i_use_item_count);
		WriteName(sb, ref first, "\"i_counter_attack_times\":");
		WriteInteger(sb, v.i_counter_attack_times);
		WriteName(sb, ref first, "\"i_bullet_rebound_times\":");
		WriteInteger(sb, v.i_bullet_rebound_times);
		WriteName(sb, ref first, "\"i_full_element_times\":");
		WriteInteger(sb, v.i_full_element_times);
		WriteName(sb, ref first, "\"l_acc_element\":");
		WriteSingle(sb, v.l_acc_element);
		WriteName(sb, ref first, "\"i_full_energy_times\":");
		WriteInteger(sb, v.i_full_energy_times);
		WriteName(sb, ref first, "\"l_acc_energy\":");
		WriteSingle(sb, v.l_acc_energy);
		WriteName(sb, ref first, "\"i_team_position\":");
		WriteInteger(sb, v.i_team_position);
		WriteName(sb, ref first, "\"i_enter_battle_score\":");
		WriteInteger(sb, v.i_enter_battle_score);
		Dictionary<string, int> s_role_skill = v.s_role_skill;
		if (s_role_skill != null)
		{
			WriteName(sb, ref first, "\"s_role_skill\":");
			WriteDict_global_3A__3A_System_2E_Collections_2E_Generic_2E_Dictionary_3C_string_2C__20_int_3E_(sb, s_role_skill);
		}
		List<List<int>> s_phantom_battle_data = v.s_phantom_battle_data;
		if (s_phantom_battle_data != null)
		{
			WriteName(sb, ref first, "\"s_phantom_battle_data\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_int_3E__3E_(sb, s_phantom_battle_data);
		}
		List<int> s_phantom_fetter_list = v.s_phantom_fetter_list;
		if (s_phantom_fetter_list != null)
		{
			WriteName(sb, ref first, "\"s_phantom_fetter_list\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_int_3E_(sb, s_phantom_fetter_list);
		}
		WriteName(sb, ref first, "\"i_main_page\":");
		WriteInteger(sb, v.i_main_page);
		WriteName(sb, ref first, "\"i_sub_page\":");
		WriteInteger(sb, v.i_sub_page);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_SdkPayGetServerBillEvent(StringBuilder sb, SdkPayGetServerBillEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string s_sdk_pay_order = v.s_sdk_pay_order;
		if (s_sdk_pay_order != null)
		{
			WriteName(sb, ref first, "\"s_sdk_pay_order\":");
			WriteString(sb, s_sdk_pay_order);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_SdkStartReview(StringBuilder sb, SdkStartReview v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string s_channel = v.s_channel;
		if (s_channel != null)
		{
			WriteName(sb, ref first, "\"s_channel\":");
			WriteString(sb, s_channel);
		}
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_SettingMenuLogData(StringBuilder sb, SettingMenuLogData v)
	{
		sb.Append('{');
		bool first = true;
		WriteMembers_global_3A__3A_PlayerCommonLogData(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_SettingMenuLogEvent(StringBuilder sb, SettingMenuLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_image_quality\":");
		WriteInteger(sb, v.i_image_quality);
		WriteName(sb, ref first, "\"i_display_mode\":");
		WriteInteger(sb, v.i_display_mode);
		string s_resolution = v.s_resolution;
		if (s_resolution != null)
		{
			WriteName(sb, ref first, "\"s_resolution\":");
			WriteString(sb, s_resolution);
		}
		WriteName(sb, ref first, "\"i_brightness\":");
		WriteInteger(sb, v.i_brightness);
		WriteName(sb, ref first, "\"i_highest_fps\":");
		WriteInteger(sb, v.i_highest_fps);
		WriteName(sb, ref first, "\"i_shadow_quality\":");
		WriteInteger(sb, v.i_shadow_quality);
		WriteName(sb, ref first, "\"i_niagara_quality\":");
		WriteInteger(sb, v.i_niagara_quality);
		WriteName(sb, ref first, "\"i_fsr\":");
		WriteInteger(sb, v.i_fsr);
		WriteName(sb, ref first, "\"i_image_detail\":");
		WriteInteger(sb, v.i_image_detail);
		WriteName(sb, ref first, "\"i_scene_ao\":");
		WriteInteger(sb, v.i_scene_ao);
		WriteName(sb, ref first, "\"i_volume_Fog\":");
		WriteInteger(sb, v.i_volume_Fog);
		WriteName(sb, ref first, "\"i_volume_light\":");
		WriteInteger(sb, v.i_volume_light);
		WriteName(sb, ref first, "\"i_motion_blur\":");
		WriteInteger(sb, v.i_motion_blur);
		WriteName(sb, ref first, "\"i_anti_aliasing\":");
		WriteInteger(sb, v.i_anti_aliasing);
		WriteName(sb, ref first, "\"i_pcv_sync\":");
		WriteInteger(sb, v.i_pcv_sync);
		WriteName(sb, ref first, "\"i_horizontal_view_sensitivity\":");
		WriteInteger(sb, v.i_horizontal_view_sensitivity);
		WriteName(sb, ref first, "\"i_vertical_view_sensitivity\":");
		WriteInteger(sb, v.i_vertical_view_sensitivity);
		WriteName(sb, ref first, "\"i_aim_horizontal_view_sensitivity\":");
		WriteInteger(sb, v.i_aim_horizontal_view_sensitivity);
		WriteName(sb, ref first, "\"i_aim_vertical_view_sensitivity\":");
		WriteInteger(sb, v.i_aim_vertical_view_sensitivity);
		WriteName(sb, ref first, "\"f_camera_shake_strength\":");
		WriteSingle(sb, v.f_camera_shake_strength);
		WriteName(sb, ref first, "\"i_common_spring_arm_length\":");
		WriteInteger(sb, v.i_common_spring_arm_length);
		WriteName(sb, ref first, "\"i_fight_spring_arm_length\":");
		WriteInteger(sb, v.i_fight_spring_arm_length);
		WriteName(sb, ref first, "\"i_reset_focus_enable\":");
		WriteInteger(sb, v.i_reset_focus_enable);
		WriteName(sb, ref first, "\"i_side_step_camera_enable\":");
		WriteInteger(sb, v.i_side_step_camera_enable);
		WriteName(sb, ref first, "\"i_soft_lock_camera_enable\":");
		WriteInteger(sb, v.i_soft_lock_camera_enable);
		WriteName(sb, ref first, "\"i_joystick_shake_strength\":");
		WriteInteger(sb, v.i_joystick_shake_strength);
		WriteName(sb, ref first, "\"i_joystick_shake_type\":");
		WriteInteger(sb, v.i_joystick_shake_type);
		WriteName(sb, ref first, "\"f_walk_or_run_rate\":");
		WriteSingle(sb, v.f_walk_or_run_rate);
		WriteName(sb, ref first, "\"i_advice_setting\":");
		WriteInteger(sb, v.i_advice_setting);
		WriteName(sb, ref first, "\"i_enemy_id\":");
		WriteInteger(sb, v.i_enemy_id);
		string i_filter_list = v.i_filter_list;
		if (i_filter_list != null)
		{
			WriteName(sb, ref first, "\"i_filter_list\":");
			WriteString(sb, i_filter_list);
		}
		WriteName(sb, ref first, "\"i_image_mode\":");
		WriteInteger(sb, v.i_image_mode);
		WriteName(sb, ref first, "\"eyeprotect_mode\":");
		WriteInteger(sb, v.eyeprotect_mode);
		string eyeprotect_list = v.eyeprotect_list;
		if (eyeprotect_list != null)
		{
			WriteName(sb, ref first, "\"eyeprotect_list\":");
			WriteString(sb, eyeprotect_list);
		}
		WriteName(sb, ref first, "\"i_crowd_density\":");
		WriteInteger(sb, v.i_crowd_density);
		WriteName(sb, ref first, "\"i_hit_material_effects\":");
		WriteInteger(sb, v.i_hit_material_effects);
		WriteName(sb, ref first, "\"i_auto_adjust\":");
		WriteInteger(sb, v.i_auto_adjust);
		WriteName(sb, ref first, "\"i_damage_numbers\":");
		WriteInteger(sb, v.i_damage_numbers);
		WriteName(sb, ref first, "\"i_fluttering_animation\":");
		WriteInteger(sb, v.i_fluttering_animation);
		WriteName(sb, ref first, "\"i_cinematic_quality\":");
		WriteInteger(sb, v.i_cinematic_quality);
		WriteName(sb, ref first, "\"i_teammate_effects\":");
		WriteInteger(sb, v.i_teammate_effects);
		WriteName(sb, ref first, "\"i_injury_effects\":");
		WriteInteger(sb, v.i_injury_effects);
		WriteName(sb, ref first, "\"i_environment_interaction\":");
		WriteInteger(sb, v.i_environment_interaction);
		WriteName(sb, ref first, "\"i_foliage_blur\":");
		WriteInteger(sb, v.i_foliage_blur);
		WriteName(sb, ref first, "\"i_auto_exposure\":");
		WriteInteger(sb, v.i_auto_exposure);
		WriteName(sb, ref first, "\"i_hdr\":");
		WriteInteger(sb, v.i_hdr);
		WriteName(sb, ref first, "\"i_ui_Brightness\":");
		WriteInteger(sb, v.i_ui_Brightness);
		WriteName(sb, ref first, "\"i_peak_Brightness\":");
		WriteInteger(sb, v.i_peak_Brightness);
		WriteName(sb, ref first, "\"i_recommend_config\":");
		WriteInteger(sb, v.i_recommend_config);
		WriteName(sb, ref first, "\"anisotropic_sampling\":");
		WriteInteger(sb, v.anisotropic_sampling);
		WriteName(sb, ref first, "\"render_distance\":");
		WriteInteger(sb, v.render_distance);
		WriteName(sb, ref first, "\"dlss\":");
		WriteInteger(sb, v.dlss);
		WriteName(sb, ref first, "\"fsr\":");
		WriteInteger(sb, v.fsr);
		WriteName(sb, ref first, "\"xess\":");
		WriteInteger(sb, v.xess);
		WriteName(sb, ref first, "\"super_resolution\":");
		WriteInteger(sb, v.super_resolution);
		WriteName(sb, ref first, "\"ray_tracing\":");
		WriteInteger(sb, v.ray_tracing);
		WriteName(sb, ref first, "\"rt_reflection\":");
		WriteInteger(sb, v.rt_reflection);
		WriteName(sb, ref first, "\"rt_global_illumination\":");
		WriteInteger(sb, v.rt_global_illumination);
		WriteName(sb, ref first, "\"rt_shadow\":");
		WriteInteger(sb, v.rt_shadow);
		WriteName(sb, ref first, "\"vulkan\":");
		WriteInteger(sb, v.vulkan);
		WriteName(sb, ref first, "\"pc_frame_interpolation\":");
		WriteInteger(sb, v.pc_frame_interpolation);
		WriteName(sb, ref first, "\"mob_frame_interpolation\":");
		WriteInteger(sb, v.mob_frame_interpolation);
		WriteName(sb, ref first, "\"self_dev_interpolation\":");
		WriteInteger(sb, v.self_dev_interpolation);
		WriteName(sb, ref first, "\"game_language\":");
		WriteInteger(sb, v.game_language);
		WriteName(sb, ref first, "\"game_voice\":");
		WriteInteger(sb, v.game_voice);
		WriteName(sb, ref first, "\"i_asset_grade\":");
		WriteInteger(sb, v.i_asset_grade);
		WriteName(sb, ref first, "\"f_wp_loadingRangeScale\":");
		WriteSingle(sb, v.f_wp_loadingRangeScale);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ShareEvent(StringBuilder sb, ShareEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_share_channel\":");
		WriteInteger(sb, v.i_share_channel);
		WriteName(sb, ref first, "\"i_share_result\":");
		WriteInteger(sb, v.i_share_result);
		WriteName(sb, ref first, "\"i_share_scene\":");
		WriteInteger(sb, v.i_share_scene);
		WriteName(sb, ref first, "\"i_extra_choose\":");
		WriteInteger(sb, v.i_extra_choose);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_SheriffQuestLogEvent(StringBuilder sb, SheriffQuestLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_area_id\":");
		WriteInteger(sb, v.i_area_id);
		WriteName(sb, ref first, "\"i_quest_id\":");
		WriteInteger(sb, v.i_quest_id);
		WriteName(sb, ref first, "\"i_quest_status\":");
		WriteInteger(sb, v.i_quest_status);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_SheriffReasoningCompleteEvent(StringBuilder sb, SheriffReasoningCompleteEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_quest_id\":");
		WriteInteger(sb, v.i_quest_id);
		WriteName(sb, ref first, "\"i_question_id\":");
		WriteInteger(sb, v.i_question_id);
		WriteName(sb, ref first, "\"i_result_id\":");
		WriteInteger(sb, v.i_result_id);
		List<int> o_clue_id = v.o_clue_id;
		if (o_clue_id != null)
		{
			WriteName(sb, ref first, "\"o_clue_id\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_int_3E_(sb, o_clue_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_ShipTowerSwitch(StringBuilder sb, ShipTowerSwitch v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_inst_id\":");
		WriteInteger(sb, v.i_inst_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_SolarSchoolAttrInfoLogData(StringBuilder sb, SolarSchoolAttrInfoLogData v)
	{
		sb.Append('{');
		bool first = true;
		WriteName(sb, ref first, "\"i_heat\":");
		WriteInteger(sb, v.i_heat);
		WriteName(sb, ref first, "\"i_know_score\":");
		WriteInteger(sb, v.i_know_score);
		WriteName(sb, ref first, "\"i_know_level\":");
		WriteInteger(sb, v.i_know_level);
		WriteName(sb, ref first, "\"i_wise_score\":");
		WriteInteger(sb, v.i_wise_score);
		WriteName(sb, ref first, "\"i_wise_level\":");
		WriteInteger(sb, v.i_wise_level);
		WriteName(sb, ref first, "\"i_art_score\":");
		WriteInteger(sb, v.i_art_score);
		WriteName(sb, ref first, "\"i_art_level\":");
		WriteInteger(sb, v.i_art_level);
		WriteName(sb, ref first, "\"i_health_score\":");
		WriteInteger(sb, v.i_health_score);
		WriteName(sb, ref first, "\"i_health_level\":");
		WriteInteger(sb, v.i_health_level);
		WriteName(sb, ref first, "\"i_emo_score\":");
		WriteInteger(sb, v.i_emo_score);
		WriteName(sb, ref first, "\"i_emo_level\":");
		WriteInteger(sb, v.i_emo_level);
		WriteName(sb, ref first, "\"i_money\":");
		WriteInteger(sb, v.i_money);
		WriteName(sb, ref first, "\"i_level_a\":");
		WriteInteger(sb, v.i_level_a);
		WriteName(sb, ref first, "\"i_level_b\":");
		WriteInteger(sb, v.i_level_b);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_SolarSchoolExamResultLogData(StringBuilder sb, SolarSchoolExamResultLogData v)
	{
		sb.Append('{');
		bool first = true;
		WriteName(sb, ref first, "\"i_exam_id\":");
		WriteInteger(sb, v.i_exam_id);
		WriteName(sb, ref first, "\"i_score\":");
		WriteInteger(sb, v.i_score);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_SolarSchoolFavorLevelUpLogData(StringBuilder sb, SolarSchoolFavorLevelUpLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_type\":");
		WriteInteger(sb, v.i_activity_type);
		WriteName(sb, ref first, "\"i_role_id\":");
		WriteInteger(sb, v.i_role_id);
		WriteName(sb, ref first, "\"i_new_level\":");
		WriteInteger(sb, v.i_new_level);
		WriteMembers_global_3A__3A_SolarSchoolLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_SolarSchoolImportantAttrSelectLogData(StringBuilder sb, SolarSchoolImportantAttrSelectLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_type\":");
		WriteInteger(sb, v.i_activity_type);
		List<int> o_option_ids = v.o_option_ids;
		if (o_option_ids != null)
		{
			WriteName(sb, ref first, "\"o_option_ids\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_int_3E_(sb, o_option_ids);
		}
		WriteMembers_global_3A__3A_SolarSchoolLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_SolarSchoolInfluenceJoinLogData(StringBuilder sb, SolarSchoolInfluenceJoinLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_type\":");
		WriteInteger(sb, v.i_activity_type);
		WriteName(sb, ref first, "\"i_status\":");
		WriteInteger(sb, v.i_status);
		WriteMembers_global_3A__3A_SolarSchoolLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_SolarSchoolItemGetLogData(StringBuilder sb, SolarSchoolItemGetLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_type\":");
		WriteInteger(sb, v.i_activity_type);
		WriteName(sb, ref first, "\"i_item_id\":");
		WriteInteger(sb, v.i_item_id);
		WriteName(sb, ref first, "\"i_count\":");
		WriteInteger(sb, v.i_count);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteMembers_global_3A__3A_SolarSchoolLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_SolarSchoolQuestLogData(StringBuilder sb, SolarSchoolQuestLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_quest_id\":");
		WriteInteger(sb, v.i_quest_id);
		WriteName(sb, ref first, "\"i_result\":");
		WriteInteger(sb, v.i_result);
		WriteMembers_global_3A__3A_SolarSchoolLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_SolarSchoolQuestNodeLogData(StringBuilder sb, SolarSchoolQuestNodeLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_node_id\":");
		WriteInteger(sb, v.i_node_id);
		WriteMembers_global_3A__3A_SolarSchoolLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_SolarSchoolSkipClickLogData(StringBuilder sb, SolarSchoolSkipClickLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_flow_id\":");
		WriteInteger(sb, v.i_flow_id);
		WriteMembers_global_3A__3A_SolarSchoolLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_SolarSchoolStageSettleLogData(StringBuilder sb, SolarSchoolStageSettleLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_type\":");
		WriteInteger(sb, v.i_activity_type);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		string s_tag = v.s_tag;
		if (s_tag != null)
		{
			WriteName(sb, ref first, "\"s_tag\":");
			WriteString(sb, s_tag);
		}
		string s_roles = v.s_roles;
		if (s_roles != null)
		{
			WriteName(sb, ref first, "\"s_roles\":");
			WriteString(sb, s_roles);
		}
		SolarSchoolAttrInfoLogData o_attr_info = v.o_attr_info;
		if (o_attr_info != null)
		{
			WriteName(sb, ref first, "\"o_attr_info\":");
			Write_global_3A__3A_SolarSchoolAttrInfoLogData(sb, o_attr_info);
		}
		WriteName(sb, ref first, "\"i_count\":");
		WriteInteger(sb, v.i_count);
		List<SolarSchoolExamResultLogData> o_exam_result = v.o_exam_result;
		if (o_exam_result != null)
		{
			WriteName(sb, ref first, "\"o_exam_result\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_global_3A__3A_SolarSchoolExamResultLogData_3E_(sb, o_exam_result);
		}
		WriteMembers_global_3A__3A_SolarSchoolLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_SplashScreenLogEvent(StringBuilder sb, SplashScreenLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_id\":");
		WriteInteger(sb, v.i_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_StartSdkPayEvent(StringBuilder sb, StartSdkPayEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string s_sdk_pay_order = v.s_sdk_pay_order;
		if (s_sdk_pay_order != null)
		{
			WriteName(sb, ref first, "\"s_sdk_pay_order\":");
			WriteString(sb, s_sdk_pay_order);
		}
		string s_sdk_callback_url = v.s_sdk_callback_url;
		if (s_sdk_callback_url != null)
		{
			WriteName(sb, ref first, "\"s_sdk_callback_url\":");
			WriteString(sb, s_sdk_callback_url);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_SubPackageClearSpaceFinishLogEvent(StringBuilder sb, SubPackageClearSpaceFinishLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_task_id\":");
		WriteInteger(sb, v.i_task_id);
		WriteName(sb, ref first, "\"i_required_space\":");
		WriteInteger(sb, v.i_required_space);
		WriteName(sb, ref first, "\"i_remaining_space\":");
		WriteInteger(sb, v.i_remaining_space);
		WriteName(sb, ref first, "\"b_if_storage_alert\":");
		WriteBool(sb, v.b_if_storage_alert);
		WriteMembers_global_3A__3A_CommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_SubPackageClearSpaceLogEvent(StringBuilder sb, SubPackageClearSpaceLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_task_id\":");
		WriteInteger(sb, v.i_task_id);
		WriteName(sb, ref first, "\"b_if_storage_alert\":");
		WriteBool(sb, v.b_if_storage_alert);
		WriteName(sb, ref first, "\"i_required_space\":");
		WriteInteger(sb, v.i_required_space);
		WriteMembers_global_3A__3A_CommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_SubPackageDownLoadLogEvent(StringBuilder sb, SubPackageDownLoadLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string s_suit_name = v.s_suit_name;
		if (s_suit_name != null)
		{
			WriteName(sb, ref first, "\"s_suit_name\":");
			WriteString(sb, s_suit_name);
		}
		WriteName(sb, ref first, "\"b_if_storage_alert\":");
		WriteBool(sb, v.b_if_storage_alert);
		WriteName(sb, ref first, "\"i_peak_speed\":");
		WriteInteger(sb, v.i_peak_speed);
		WriteName(sb, ref first, "\"i_download_time\":");
		WriteInteger(sb, v.i_download_time);
		WriteName(sb, ref first, "\"i_download_status\":");
		WriteInteger(sb, v.i_download_status);
		WriteName(sb, ref first, "\"i_resource_type\":");
		WriteInteger(sb, v.i_resource_type);
		WriteName(sb, ref first, "\"i_resource_size\":");
		WriteInteger(sb, v.i_resource_size);
		WriteName(sb, ref first, "\"i_state\":");
		WriteInteger(sb, v.i_state);
		WriteName(sb, ref first, "\"i_role_id\":");
		WriteInteger(sb, v.i_role_id);
		WriteMembers_global_3A__3A_CommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_SubPackageKeySubPackageLogEvent(StringBuilder sb, SubPackageKeySubPackageLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_download_time\":");
		WriteInteger(sb, v.i_download_time);
		WriteName(sb, ref first, "\"i_download_status\":");
		WriteInteger(sb, v.i_download_status);
		List<int> o_phantoms = v.o_phantoms;
		if (o_phantoms != null)
		{
			WriteName(sb, ref first, "\"o_phantoms\":");
			WriteList_global_3A__3A_System_2E_Collections_2E_Generic_2E_List_3C_int_3E_(sb, o_phantoms);
		}
		WriteMembers_global_3A__3A_CommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_SubPackageOutOfSpaceLogEvent(StringBuilder sb, SubPackageOutOfSpaceLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string s_suit_name = v.s_suit_name;
		if (s_suit_name != null)
		{
			WriteName(sb, ref first, "\"s_suit_name\":");
			WriteString(sb, s_suit_name);
		}
		WriteName(sb, ref first, "\"i_resource_type\":");
		WriteInteger(sb, v.i_resource_type);
		WriteName(sb, ref first, "\"b_if_storage_alert\":");
		WriteBool(sb, v.b_if_storage_alert);
		WriteName(sb, ref first, "\"i_required_space\":");
		WriteInteger(sb, v.i_required_space);
		WriteName(sb, ref first, "\"i_remaining_space\":");
		WriteInteger(sb, v.i_remaining_space);
		WriteName(sb, ref first, "\"i_role_id\":");
		WriteInteger(sb, v.i_role_id);
		WriteMembers_global_3A__3A_CommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_SuccessSdkPayEvent(StringBuilder sb, SuccessSdkPayEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string s_sdk_pay_order = v.s_sdk_pay_order;
		if (s_sdk_pay_order != null)
		{
			WriteName(sb, ref first, "\"s_sdk_pay_order\":");
			WriteString(sb, s_sdk_pay_order);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_Team3DSwitchLogData(StringBuilder sb, Team3DSwitchLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteName(sb, ref first, "\"i_formation_id\":");
		WriteInteger(sb, v.i_formation_id);
		WriteName(sb, ref first, "\"i_cost_time\":");
		WriteInteger(sb, v.i_cost_time);
		WriteName(sb, ref first, "\"i_use_time\":");
		WriteInteger(sb, v.i_use_time);
		string s_roles = v.s_roles;
		if (s_roles != null)
		{
			WriteName(sb, ref first, "\"s_roles\":");
			WriteString(sb, s_roles);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_TetrisGameFinishLogEvent(StringBuilder sb, TetrisGameFinishLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_config_id\":");
		WriteInteger(sb, v.i_config_id);
		WriteName(sb, ref first, "\"i_result_type\":");
		WriteInteger(sb, v.i_result_type);
		WriteName(sb, ref first, "\"i_score\":");
		WriteInteger(sb, v.i_score);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_TetrisGameTriggerLogEvent(StringBuilder sb, TetrisGameTriggerLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_config_id\":");
		WriteInteger(sb, v.i_config_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_TetrisResultLogEvent(StringBuilder sb, TetrisResultLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_inst_id\":");
		WriteInteger(sb, v.i_inst_id);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteName(sb, ref first, "\"i_first_pass\":");
		WriteInteger(sb, v.i_first_pass);
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		WriteName(sb, ref first, "\"i_if_back\":");
		WriteInteger(sb, v.i_if_back);
		WriteName(sb, ref first, "\"i_inst_diff\":");
		WriteInteger(sb, v.i_inst_diff);
		WriteName(sb, ref first, "\"i_result\":");
		WriteInteger(sb, v.i_result);
		WriteName(sb, ref first, "\"i_display_mode\":");
		WriteInteger(sb, v.i_display_mode);
		WriteName(sb, ref first, "\"i_get_score\":");
		WriteInteger(sb, v.i_get_score);
		WriteName(sb, ref first, "\"i_combo_max\":");
		WriteInteger(sb, v.i_combo_max);
		string o_reward_items_new = v.o_reward_items_new;
		if (o_reward_items_new != null)
		{
			WriteName(sb, ref first, "\"o_reward_items_new\":");
			WriteString(sb, o_reward_items_new);
		}
		WriteName(sb, ref first, "\"i_round\":");
		WriteInteger(sb, v.i_round);
		WriteName(sb, ref first, "\"i_count\":");
		WriteInteger(sb, v.i_count);
		WriteName(sb, ref first, "\"i_cost_time\":");
		WriteInteger(sb, v.i_cost_time);
		string i_first_tab = v.i_first_tab;
		if (i_first_tab != null)
		{
			WriteName(sb, ref first, "\"i_first_tab\":");
			WriteString(sb, i_first_tab);
		}
		string i_second_tab = v.i_second_tab;
		if (i_second_tab != null)
		{
			WriteName(sb, ref first, "\"i_second_tab\":");
			WriteString(sb, i_second_tab);
		}
		string o_line_end = v.o_line_end1;
		if (o_line_end != null)
		{
			WriteName(sb, ref first, "\"o_line_end1\":");
			WriteString(sb, o_line_end);
		}
		string o_line_end2 = v.o_line_end2;
		if (o_line_end2 != null)
		{
			WriteName(sb, ref first, "\"o_line_end2\":");
			WriteString(sb, o_line_end2);
		}
		string o_line_end3 = v.o_line_end3;
		if (o_line_end3 != null)
		{
			WriteName(sb, ref first, "\"o_line_end3\":");
			WriteString(sb, o_line_end3);
		}
		string o_line_end4 = v.o_line_end4;
		if (o_line_end4 != null)
		{
			WriteName(sb, ref first, "\"o_line_end4\":");
			WriteString(sb, o_line_end4);
		}
		string o_line_end5 = v.o_line_end5;
		if (o_line_end5 != null)
		{
			WriteName(sb, ref first, "\"o_line_end5\":");
			WriteString(sb, o_line_end5);
		}
		string o_line_end6 = v.o_line_end6;
		if (o_line_end6 != null)
		{
			WriteName(sb, ref first, "\"o_line_end6\":");
			WriteString(sb, o_line_end6);
		}
		string o_line_end7 = v.o_line_end7;
		if (o_line_end7 != null)
		{
			WriteName(sb, ref first, "\"o_line_end7\":");
			WriteString(sb, o_line_end7);
		}
		string o_line_end8 = v.o_line_end8;
		if (o_line_end8 != null)
		{
			WriteName(sb, ref first, "\"o_line_end8\":");
			WriteString(sb, o_line_end8);
		}
		WriteName(sb, ref first, "\"i_rotate_count1\":");
		WriteInteger(sb, v.i_rotate_count1);
		WriteName(sb, ref first, "\"i_rotate_count2\":");
		WriteInteger(sb, v.i_rotate_count2);
		WriteName(sb, ref first, "\"i_rotate_count3\":");
		WriteInteger(sb, v.i_rotate_count3);
		WriteName(sb, ref first, "\"i_rotate_count4\":");
		WriteInteger(sb, v.i_rotate_count4);
		WriteName(sb, ref first, "\"i_explosion_count\":");
		WriteInteger(sb, v.i_explosion_count);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_TetrisRoundLogEvent(StringBuilder sb, TetrisRoundLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_inst_id\":");
		WriteInteger(sb, v.i_inst_id);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteName(sb, ref first, "\"i_first_pass\":");
		WriteInteger(sb, v.i_first_pass);
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		WriteName(sb, ref first, "\"i_if_back\":");
		WriteInteger(sb, v.i_if_back);
		WriteName(sb, ref first, "\"i_inst_diff\":");
		WriteInteger(sb, v.i_inst_diff);
		WriteName(sb, ref first, "\"i_round\":");
		WriteInteger(sb, v.i_round);
		WriteName(sb, ref first, "\"i_result\":");
		WriteInteger(sb, v.i_result);
		WriteName(sb, ref first, "\"i_display_mode\":");
		WriteInteger(sb, v.i_display_mode);
		WriteName(sb, ref first, "\"i_get_score\":");
		WriteInteger(sb, v.i_get_score);
		WriteName(sb, ref first, "\"if_con_combo\":");
		WriteInteger(sb, v.if_con_combo);
		WriteName(sb, ref first, "\"i_combo_max\":");
		WriteInteger(sb, v.i_combo_max);
		string o_reward_items_new = v.o_reward_items_new;
		if (o_reward_items_new != null)
		{
			WriteName(sb, ref first, "\"o_reward_items_new\":");
			WriteString(sb, o_reward_items_new);
		}
		string i_first_tab = v.i_first_tab;
		if (i_first_tab != null)
		{
			WriteName(sb, ref first, "\"i_first_tab\":");
			WriteString(sb, i_first_tab);
		}
		WriteName(sb, ref first, "\"i_count\":");
		WriteInteger(sb, v.i_count);
		WriteName(sb, ref first, "\"i_cost_time\":");
		WriteInteger(sb, v.i_cost_time);
		string o_line_start = v.o_line_start1;
		if (o_line_start != null)
		{
			WriteName(sb, ref first, "\"o_line_start1\":");
			WriteString(sb, o_line_start);
		}
		string o_line_start2 = v.o_line_start2;
		if (o_line_start2 != null)
		{
			WriteName(sb, ref first, "\"o_line_start2\":");
			WriteString(sb, o_line_start2);
		}
		string o_line_start3 = v.o_line_start3;
		if (o_line_start3 != null)
		{
			WriteName(sb, ref first, "\"o_line_start3\":");
			WriteString(sb, o_line_start3);
		}
		string o_line_start4 = v.o_line_start4;
		if (o_line_start4 != null)
		{
			WriteName(sb, ref first, "\"o_line_start4\":");
			WriteString(sb, o_line_start4);
		}
		string o_line_start5 = v.o_line_start5;
		if (o_line_start5 != null)
		{
			WriteName(sb, ref first, "\"o_line_start5\":");
			WriteString(sb, o_line_start5);
		}
		string o_line_start6 = v.o_line_start6;
		if (o_line_start6 != null)
		{
			WriteName(sb, ref first, "\"o_line_start6\":");
			WriteString(sb, o_line_start6);
		}
		string o_line_start7 = v.o_line_start7;
		if (o_line_start7 != null)
		{
			WriteName(sb, ref first, "\"o_line_start7\":");
			WriteString(sb, o_line_start7);
		}
		string o_line_start8 = v.o_line_start8;
		if (o_line_start8 != null)
		{
			WriteName(sb, ref first, "\"o_line_start8\":");
			WriteString(sb, o_line_start8);
		}
		string o_line_end = v.o_line_end1;
		if (o_line_end != null)
		{
			WriteName(sb, ref first, "\"o_line_end1\":");
			WriteString(sb, o_line_end);
		}
		string o_line_end2 = v.o_line_end2;
		if (o_line_end2 != null)
		{
			WriteName(sb, ref first, "\"o_line_end2\":");
			WriteString(sb, o_line_end2);
		}
		string o_line_end3 = v.o_line_end3;
		if (o_line_end3 != null)
		{
			WriteName(sb, ref first, "\"o_line_end3\":");
			WriteString(sb, o_line_end3);
		}
		string o_line_end4 = v.o_line_end4;
		if (o_line_end4 != null)
		{
			WriteName(sb, ref first, "\"o_line_end4\":");
			WriteString(sb, o_line_end4);
		}
		string o_line_end5 = v.o_line_end5;
		if (o_line_end5 != null)
		{
			WriteName(sb, ref first, "\"o_line_end5\":");
			WriteString(sb, o_line_end5);
		}
		string o_line_end6 = v.o_line_end6;
		if (o_line_end6 != null)
		{
			WriteName(sb, ref first, "\"o_line_end6\":");
			WriteString(sb, o_line_end6);
		}
		string o_line_end7 = v.o_line_end7;
		if (o_line_end7 != null)
		{
			WriteName(sb, ref first, "\"o_line_end7\":");
			WriteString(sb, o_line_end7);
		}
		string o_line_end8 = v.o_line_end8;
		if (o_line_end8 != null)
		{
			WriteName(sb, ref first, "\"o_line_end8\":");
			WriteString(sb, o_line_end8);
		}
		WriteName(sb, ref first, "\"i_rotate_count1\":");
		WriteInteger(sb, v.i_rotate_count1);
		WriteName(sb, ref first, "\"i_rotate_count2\":");
		WriteInteger(sb, v.i_rotate_count2);
		WriteName(sb, ref first, "\"i_rotate_count3\":");
		WriteInteger(sb, v.i_rotate_count3);
		WriteName(sb, ref first, "\"i_rotate_count4\":");
		WriteInteger(sb, v.i_rotate_count4);
		WriteName(sb, ref first, "\"i_explosion_count\":");
		WriteInteger(sb, v.i_explosion_count);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_TetrisStartLogEvent(StringBuilder sb, TetrisStartLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_inst_id\":");
		WriteInteger(sb, v.i_inst_id);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteName(sb, ref first, "\"i_first_pass\":");
		WriteInteger(sb, v.i_first_pass);
		string s_trace_id = v.s_trace_id;
		if (s_trace_id != null)
		{
			WriteName(sb, ref first, "\"s_trace_id\":");
			WriteString(sb, s_trace_id);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_TotalTopUpVideoOpenLogData(StringBuilder sb, TotalTopUpVideoOpenLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_reward_id\":");
		WriteInteger(sb, v.i_reward_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_TriggerBuffDamageRecord(StringBuilder sb, TriggerBuffDamageRecord v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		string i_area_id = v.i_area_id;
		if (i_area_id != null)
		{
			WriteName(sb, ref first, "\"i_area_id\":");
			WriteString(sb, i_area_id);
		}
		string s_buff_id = v.s_buff_id;
		if (s_buff_id != null)
		{
			WriteName(sb, ref first, "\"s_buff_id\":");
			WriteString(sb, s_buff_id);
		}
		string f_time = v.f_time;
		if (f_time != null)
		{
			WriteName(sb, ref first, "\"f_time\":");
			WriteString(sb, f_time);
		}
		string f_player_pos_x = v.f_player_pos_x;
		if (f_player_pos_x != null)
		{
			WriteName(sb, ref first, "\"f_player_pos_x\":");
			WriteString(sb, f_player_pos_x);
		}
		string f_player_pos_y = v.f_player_pos_y;
		if (f_player_pos_y != null)
		{
			WriteName(sb, ref first, "\"f_player_pos_y\":");
			WriteString(sb, f_player_pos_y);
		}
		string f_player_pos_z = v.f_player_pos_z;
		if (f_player_pos_z != null)
		{
			WriteName(sb, ref first, "\"f_player_pos_z\":");
			WriteString(sb, f_player_pos_z);
		}
		string i_damage = v.i_damage;
		if (i_damage != null)
		{
			WriteName(sb, ref first, "\"i_damage\":");
			WriteString(sb, i_damage);
		}
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_UiInteractChatLogEvent(StringBuilder sb, UiInteractChatLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_old_count\":");
		WriteInteger(sb, v.i_old_count);
		WriteName(sb, ref first, "\"i_new_count\":");
		WriteInteger(sb, v.i_new_count);
		WriteName(sb, ref first, "\"i_inst_id\":");
		WriteInteger(sb, v.i_inst_id);
		WriteName(sb, ref first, "\"i_cost_time\":");
		WriteDouble(sb, v.i_cost_time);
		WriteName(sb, ref first, "\"i_skill_id\":");
		WriteInteger(sb, v.i_skill_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_UiInteractRouletteLogEvent(StringBuilder sb, UiInteractRouletteLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_old_count\":");
		WriteInteger(sb, v.i_old_count);
		WriteName(sb, ref first, "\"i_new_count\":");
		WriteInteger(sb, v.i_new_count);
		WriteName(sb, ref first, "\"i_inst_id\":");
		WriteInteger(sb, v.i_inst_id);
		WriteName(sb, ref first, "\"i_cost_time\":");
		WriteDouble(sb, v.i_cost_time);
		WriteName(sb, ref first, "\"i_skill_id\":");
		WriteInteger(sb, v.i_skill_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_UiInteractSpaceKeyLogEvent(StringBuilder sb, UiInteractSpaceKeyLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteName(sb, ref first, "\"i_status\":");
		WriteInteger(sb, v.i_status);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_WeeklyChallengeEndTimeRefreshLogEvent(StringBuilder sb, WeeklyChallengeEndTimeRefreshLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_season_id\":");
		WriteInteger(sb, v.i_season_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_WeeklyChallengeGoToClickLogData(StringBuilder sb, WeeklyChallengeGoToClickLogData v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_activity_id\":");
		WriteInteger(sb, v.i_activity_id);
		WriteName(sb, ref first, "\"i_activity_type\":");
		WriteInteger(sb, v.i_activity_type);
		WriteName(sb, ref first, "\"i_unlock\":");
		WriteInteger(sb, v.i_unlock);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_WeeklyChallengeRedClearLogEvent(StringBuilder sb, WeeklyChallengeRedClearLogEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_season_id\":");
		WriteInteger(sb, v.i_season_id);
		WriteName(sb, ref first, "\"i_type\":");
		WriteInteger(sb, v.i_type);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_WuWaGoGameplayEnterEvent(StringBuilder sb, WuWaGoGameplayEnterEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_level_play_id\":");
		WriteInteger(sb, v.i_level_play_id);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}

	private static void Write_global_3A__3A_WuWaGoGameplayFinishEvent(StringBuilder sb, WuWaGoGameplayFinishEvent v)
	{
		sb.Append('{');
		bool first = true;
		string event_id = v.event_id;
		if (event_id != null)
		{
			WriteName(sb, ref first, "\"event_id\":");
			WriteString(sb, event_id);
		}
		WriteName(sb, ref first, "\"i_level_play_id\":");
		WriteInteger(sb, v.i_level_play_id);
		WriteName(sb, ref first, "\"i_result_type\":");
		WriteInteger(sb, v.i_result_type);
		WriteName(sb, ref first, "\"savepoint_count\":");
		WriteInteger(sb, v.savepoint_count);
		WriteName(sb, ref first, "\"back_count\":");
		WriteInteger(sb, v.back_count);
		WriteName(sb, ref first, "\"reset_count\":");
		WriteInteger(sb, v.reset_count);
		WriteName(sb, ref first, "\"tip_count\":");
		WriteInteger(sb, v.tip_count);
		WriteMembers_global_3A__3A_PlayerCommonLogData_W_event_5F_id(sb, v, ref first);
		sb.Append('}');
	}
}
