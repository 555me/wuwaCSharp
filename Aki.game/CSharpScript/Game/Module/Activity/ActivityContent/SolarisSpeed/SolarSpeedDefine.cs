using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public class SolarSpeedDefine : IStaticVariableResetter
{
	public const int SOLAR_SPEED_INSTANCE_ENTRANCE_ID = 9000;

	public const int SOLAR_SPEED_BONUS_LEVEL_ID = 99;

	public const string SOLAR_SPEED_REWARD_TITLE_TEXT_ID = "LianjiPaoku_Reward_Title";

	public const string SOLAR_SPEED_REWARD_PROGRESS_TEXT_ID = "LianjiPaoku_Reward_Desc";

	public const string SOLAR_SPEED_REWARD_BUTTON_TEXT_ID = "LianjiPaoku_Button_Receive";

	public const string SOLAR_SPEED_CLOSE_BUTTON_TEXT_ID_IN_SETTLE = "LianjiPaoku_End_Leave";

	public const string SOLAR_SPEED_CONFIRM_BUTTON_TEXT_ID_IN_SETTLE = "LianjiPaoku_End_Again";

	public const string SOLAR_SPEED_CONFIRM_DESC_TEXT_ID_IN_SETTLE = "LianjiPaoku_End_BestScore";

	public const string SOLAR_SPEED_RANK_SCORE_TEXT_ID_IN_SETTLE = "LianjiPaoku_End_RankScore";

	public const string SOLAR_SPEED_GOLD_SCORE_TEXT_ID_IN_SETTLE = "LianjiPaoku_End_PickRank";

	public const string SOLAR_SPEED_DISTANCE_SCORE_TEXT_ID_IN_SETTLE = "LianjiPaoku_End_CompleteRank";

	public const string SOLAR_SPEED_RECORD_TEXT_ID_IN_SETTLE = "LianjiPaoku_End_HistoryRank";

	public const string SOLAR_SPEED_HIGHEST_RANK_TEXT_ID = "LianjiPaoku_Top_Rank";

	public const string SOLAR_SPEED_HIGHEST_SCORE_TEXT_ID = "LianjiPaoku_Top_Score";

	public const string SOLAR_SPEED_LAP_RECORD_TEXT_ID = "LianjiPaoku_Top_Time";

	public const string SOLAR_SPEED_LAP_RECORD_NO_RECORD_TEXT_ID = "LianjiPaoku_Top_Time_No_Time";

	public const string SOLAR_SPEED_UNLOCK_AFTER_DAYS = "LianjiPaokuReward_Level_UnLock";

	public const string SOLAR_SPEED_MOST_RECORD_TEXT_ID = "LianjiPaokuReward_Level_TopScore";

	public const string SOLAR_SPEED_NO_RECORD_TEXT_ID = "LianjiPaokuReward_Level_NoRecords";

	public const string SOLAR_SPEED_REWARD_TITLE_TEXT_ID_IN_SUBVIEW = "LianjiPaokuReward_9000_Preview";

	public const string SOLAR_SPEED_REWARD_PROGRESS_TEXT_ID_IN_SUBVIEW = "parkour_award_2_1";

	public const string SOLAR_SPEED_CONFIRM_BUTTON_TEXT_ID_IN_SUBVIEW = "PrefabTextItem_3950726357_Text";

	public const string SOLAR_SPEED_BONUS_REWARD_TEXT_ID_IN_REWARD = "LianjiPaoku_Bonus_Level_Title";

	public const string SOLAR_SPEED_CONFIRM_BUTTON_TEXT_ID_IN_RESULT = "PrefabTextItem_1234291298_Text";

	public const string SOLAR_SPEED_ADD_FRIEND_TIPS_TEXT_ID = "LianjiPaoku_Button_AddFr_Tip";

	public const string SOLAR_SPEED_REWARD_CANNOT_OPEN_TIPS_TEXT_ID = "LianjiPaoku_Reward_Cannot_Open_Tips";

	public const string SOLAR_SPEED_BONUS_LEVEL_ICON_PATH = "/Game/Aki/UI/UIResources/Common/Image/ComImg/T_ComRomeText_07.T_ComRomeText_07";

	public static IReadOnlyList<string>? rankBgPathMap;

	public static IReadOnlyList<string>? medalTexPathMap;

	public static IReadOnlyList<string>? medalColorHex;

	public static IReadOnlyList<string>? fxColorHex;

	public static IReadOnlyList<string>? playerIndexIconMap;

	public static IReadOnlyList<string>? playerIndexSelfIconMap;

	public static IReadOnlyList<string>? avatarPattern;

	public static IReadOnlyList<string>? linePattern;

	public static IReadOnlyList<string>? bgPattern;

	public static IReadOnlyList<int>? bonusRewardList;

	static SolarSpeedDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		rankBgPathMap = new List<string> { "/Game/Aki/UI/UIResources/UiTips/Image/GongduolaOnlineResult/T_ResultBgPlayer.T_ResultBgPlayer", "/Game/Aki/UI/UIResources/UiTips/Image/GongduolaOnlineResult/T_ResultBgOtherPlayer.T_ResultBgOtherPlayer", "/Game/Aki/UI/UIResources/UiTips/Image/GongduolaOnlineResult/T_ResultBgBronze.T_ResultBgBronze" };
		medalTexPathMap = new List<string> { "/Game/Aki/UI/UIResources/Common/Image/Com/T_IconMedalGold.T_IconMedalGold", "/Game/Aki/UI/UIResources/Common/Image/Com/T_IconMedalSilver.T_IconMedalSilver", "/Game/Aki/UI/UIResources/Common/Image/Com/T_IconMedalBronze.T_IconMedalBronze" };
		medalColorHex = new List<string> { "e1a846", "5488C2", "c89b76" };
		fxColorHex = new List<string> { "FFFFFF", "96C4FF", "B4A8E4" };
		playerIndexIconMap = new List<string> { "/Game/Aki/UI/UIResources/Common/Atlas/SP_Common1P.SP_Common1P", "/Game/Aki/UI/UIResources/Common/Atlas/SP_Common2P.SP_Common2P", "/Game/Aki/UI/UIResources/Common/Atlas/SP_Common3P.SP_Common3P" };
		playerIndexSelfIconMap = new List<string> { "/Game/Aki/UI/UIResources/Common/Atlas/SP_CommonSelf1P.SP_CommonSelf1P", "/Game/Aki/UI/UIResources/Common/Atlas/SP_CommonSelf2P.SP_CommonSelf2P", "/Game/Aki/UI/UIResources/Common/Atlas/SP_CommonSelf3P.SP_CommonSelf3P" };
		avatarPattern = new List<string> { "T_AvatarPatternGold", "T_AvatarPatternSilver", "T_AvatarPatternCopper" };
		linePattern = new List<string> { "T_DescLineGold", "T_DescLineSilver", "T_DescLineCopper" };
		bgPattern = new List<string> { "T_ResultBgPlayer", "T_ResultBgOtherPlayer", "T_ResultBgBronze" };
		bonusRewardList = new List<int> { 25, 26, 27, 28, 29, 30 };
	}

	public static void ResetStaticDefaultValue()
	{
		rankBgPathMap = null;
		medalTexPathMap = null;
		medalColorHex = null;
		fxColorHex = null;
		playerIndexIconMap = null;
		playerIndexSelfIconMap = null;
		avatarPattern = null;
		linePattern = null;
		bgPattern = null;
		bonusRewardList = null;
	}
}
