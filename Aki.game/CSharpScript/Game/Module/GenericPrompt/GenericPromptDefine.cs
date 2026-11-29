using System.Collections.Generic;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.GenericPrompt;

public class GenericPromptDefine
{
	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyDictionary<int, EUiViewName> genericPromptView = new Dictionary<int, EUiViewName>
	{
		[0] = EUiViewName.EventConditionFloatTips,
		[1] = EUiViewName.DungeonClearanceFloatTips,
		[2] = EUiViewName.DungeonAutoExitFloatTips,
		[3] = EUiViewName.ChallengeSuccessFloatTips,
		[4] = EUiViewName.ChallengeFailedFloatTips,
		[5] = EUiViewName.ChallengeAchieveFloatTips,
		[6] = EUiViewName.AdditionalTasksFloatTips,
		[7] = EUiViewName.DelegateCompletionFloatTips,
		[8] = EUiViewName.CountDownFloatTips,
		[9] = EUiViewName.GenericPromptView,
		[10] = EUiViewName.ChapterStartFloatTips,
		[11] = EUiViewName.ChapterEndFloatTips,
		[12] = EUiViewName.DailyTaskEndTips,
		[13] = EUiViewName.PrepareCountdownFloatTips,
		[14] = EUiViewName.ComboTeachingFloatTips,
		[15] = EUiViewName.RoguelikeRoomFloatTips,
		[16] = EUiViewName.FlowChapterStartTips,
		[17] = EUiViewName.FlowChapterEndTips,
		[18] = EUiViewName.RemainStarWarningTips,
		[19] = EUiViewName.TowerDefenseWaveTipView,
		[20] = EUiViewName.RogueSilentAreaFloatTips,
		[21] = EUiViewName.MowingRiskBuffTipView,
		[22] = EUiViewName.WhiteCatWarningTips,
		[23] = EUiViewName.BlackCatWarningTips,
		[24] = EUiViewName.ChapterBattleDeclarationTipsRed,
		[25] = EUiViewName.ChapterBattleDeclarationTipsWhite,
		[27] = EUiViewName.TeamTeleportFloatTips,
		[26] = EUiViewName.ChapterA,
		[28] = EUiViewName.DangoAbyssActivityOpen,
		[29] = EUiViewName.DangoAbyssNpcTips,
		[30] = EUiViewName.RogueResOpenTips,
		[31] = EUiViewName.MoralePrompt,
		[32] = EUiViewName.NightmareLordFloatTips,
		[33] = EUiViewName.NightmareSpawnPointFloatTips,
		[34] = EUiViewName.PhantomArenaActivityOpen,
		[35] = EUiViewName.PlotChapterA,
		[36] = EUiViewName.FightPhotoEventTipView,
		[37] = EUiViewName.VisionSettlementFloatTips,
		[38] = EUiViewName.FlagChallengePrompt,
		[39] = EUiViewName.ChallengeWantedAchieveFloatTips,
		[40] = EUiViewName.TowerDefenseStrengthenTipsView,
		[41] = EUiViewName.PsTipView
	};
}
