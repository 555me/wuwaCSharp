namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree;

public static class MatchThreeDefine
{
	public const int ENDLESS_CHAPTER = 8;

	public const int MATCH_THREE_LEVEL_CLICKED_KEY = 1;

	public const int MATCH_THREE_SELECTED_ROLE_KEY = 2;

	public const int MATCH_THREE_ROLE_UNLOCK_TIP_KEY = 3;

	public const int MATCH_THREE_ROLE_NEW_RED_DOT_KEY = 4;

	public const int MATCH_THREE_ROLE_SWITCH_BTN_RED_DOT_KEY = 5;

	public const int MATCH_THREE_GAMEPLAY_HELP_ID = 683;

	public const int BASIC_GUIDE_LEVEL_ID = 100011;

	public const int BOTTLE_GUIDE_LEVEL_ID = 100021;

	public const int ICE_GUIDE_LEVEL_ID = 100031;

	public const int HOURGLASS_GUIDE_LEVEL_ID = 100051;

	public const int BASIC_GUIDE_GROUP_ID = 20602;

	public const int BOTTLE_GUIDE_GROUP_ID = 20605;

	public const int ICE_GUIDE_GROUP_ID = 20607;

	public const int HOURGLASS_GUIDE_GROUP_ID = 20608;

	public const int SETTLE_REASON_NORMAL = 1;

	public const int SETTLE_REASON_QUIT = 2;

	public const string LOCK_TIME_TEXT_ID = "MatchThree_TimeCountdown";

	public const string LOCK_PRE_TEXT_ID = "MatchThree_FinishPrestage";

	public const string CHAPTER_DONE_TEXT_ID = "MatchThree_Completed";

	public const string CHAPTER_PROGRESS_TEXT_ID = "MatchThree_Ongoing";

	public const string ENDLESS_SCORE_TEXT_ID = "MatchThree_BestRecord";

	public const string ENDLESS_NO_SCORE_TEXT_ID = "MatchThree_NoRecord";

	public const string STAGE_GOAL_POINTS_TEXT_ID = "MatchThree_StageGoal_Points";

	public const string STAGE_GOAL_GEM_NUM_TEXT_ID = "MatchThree_StageGoal_GemNum";

	public const string STAGE_GOAL_ENDLESS_TEXT_ID = "MatchThree_StageGoal_Endless";

	public const string STAGE_GOAL_PIECE_HOURGLASS_TEXT_ID = "PieceName_2004";

	public const string STAGE_GOAL_PIECE_BOTTLE_TEXT_ID = "PieceName_2003";

	public const string DIFFICULTY_NORMAL_TEXT_ID = "Tetristext_06";

	public const string DIFFICULTY_HARD_TEXT_ID = "Tetristext_07";

	public const string LEVEL_DETAIL_TITLE_TEXT_ID = "MatchThree_LevelDetailTitle";

	public const string HARD_LOCK_TIPS_TEXT_ID = "Tetristext_14";

	public const string ENV_NO_EFFECT_TEXT_ID = "Weather_NoEffect";

	public const string ROLE_SELECT_CONFIRM_TEXT_ID = "RolePanel_Confirm";

	public const string ROLE_LOCK_BUTTON_TEXT_ID = "RolePanel_Locked";

	public const string ROLE_SKILL_ENERGY_TEXT_ID = "MatchThreeRoleRecharge";

	public const string ROLE_SPINE_IDLE_ANIM = "idle";

	public const string ROLE_SPINE_POSE_ANIM = "pose";

	public const string LEVEL_DETAIL_BG_NORMAL = "/Game/Aki/UI/UIResources/Common/Image/BgCgBig/Activity/Activity37/Match3Game/T_LevelDetailBg1.T_LevelDetailBg1";

	public const string LEVEL_DETAIL_BG_ENDLESS = "/Game/Aki/UI/UIResources/Common/Image/BgCgBig/Activity/Activity37/Match3Game/T_LevelDetailBg2.T_LevelDetailBg2";

	public const string LEVEL_DETAIL_INFO_TITLE_BG_NORMAL = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity37/Match3Game/LevelDetail/SP_InfoTitleBg1.SP_InfoTitleBg1";

	public const string LEVEL_DETAIL_INFO_TITLE_BG_ENDLESS = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity37/Match3Game/LevelDetail/SP_InfoTitleBg2.SP_InfoTitleBg2";

	public const string ROLE_SELECT_SWITCH_SEQUENCE = "Swtich";

	public static bool TryGetInitialGuideGroupId(int levelId, out int guideGroupId)
	{
		switch (levelId)
		{
		case 100011:
			guideGroupId = 20602;
			return true;
		case 100021:
			guideGroupId = 20605;
			return true;
		case 100031:
			guideGroupId = 20607;
			return true;
		case 100051:
			guideGroupId = 20608;
			return true;
		default:
			guideGroupId = 0;
			return false;
		}
	}
}
