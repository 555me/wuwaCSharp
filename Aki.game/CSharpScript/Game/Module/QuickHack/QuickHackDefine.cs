using System.Collections.Generic;
using CSharpScript.Game.Module.BattleUi;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackDefine
{
	public const string QUICK_HACK_SKILL_ENABLE_BG = "QuickHackSkillEnableBg";

	public const string QUICK_HACK_SKILL_ENABLE_HOLD_BG = "QuickHackSkillEnableHoldBg";

	public const string QUICK_HACK_SKILL_DISABLE_BG = "QuickHackSkillDisableBg";

	public const string QUICK_HACK_SKILL_DISABLE_HOLD_BG = "QuickHackSkillDisableHoldBg";

	public const string QUICK_HACK_SKILL_ENABLE_ICON_BG = "QuickHackSkillEnableIconBg";

	public const string QUICK_HACK_SKILL_DISABLE_ICON_BG = "QuickHackSkillDisableIconBg";

	public const string QUICK_HACK_SKILL_ENABLE_RAM_ICON = "QuickHackSkillEnableRamIcon";

	public const string QUICK_HACK_SKILL_DISABLE_RAM_ICON = "QuickHackSkillDisableRamIcon";

	public const string QUICK_HACK_SKILL_ENABLE_TAG_BG = "QuickHackSkillEnableTagBg";

	public const string QUICK_HACK_SKILL_DISABLE_TAG_BG = "QuickHackSkillDisableTagBg";

	public const string QUICK_HACK_MARKS_ITEM = "QuickHackMarksItem";

	public const string QUICK_HACK_RAM_TITLE_TEXT = "QuickHack_Desc_1";

	public const string QUICK_HACK_DURATION_LIMIT_TEXT = "QuickHack_Desc_2";

	public const string QUICK_HACK_CONDITION_FAIL_TEXT = "QuickHack_Prohibit_1";

	public const string QUICK_HACK_TARGET_NOT_MATCH_TEXT = "QuickHack_Prohibit_2";

	public const string QUICK_HACK_RAM_NOT_ENOUGH_TEXT = "QuickHack_Prohibit_3";

	public const string QUICK_HACK_USAGE_COUNT_NOT_ENOUGH_TEXT = "QuickHack_Prohibit_4";

	public const string QUICK_HACK_MONSTER_NOT_MATCH_TEXT = "QuickHack_Prohibit_5";

	public const string QUICK_HACK_TARGET_HAS_BEEN_HACK_TEXT = "QuickHack_Prohibit_6";

	public const string QUICK_HACK_SKILL_ENABLE_STATE_TEXT = "Skill_10001511_HackSkill101";

	public const string QUICK_HACK_SKILL_DISABLE_STATE_TEXT = "Skill_10001511_HackSkill102";

	public const string QUICK_HACK_SKILL_DURATION_TEXT = "QuickHack_SkillMessage_1";

	public const string QUICK_HACK_SKILL_UPLOAD_TEXT = "QuickHack_SkillMessage_2";

	public const string QUICK_HACK_NO_TARGET_TEXT = "QuickHack_Desc_12";

	[StaticVariableRuleIgnore]
	public static readonly List<int> quickHackSkillItemOffsets = new List<int> { 0, -10, -30, -40, -20, 20, 50 };

	public const string QUICK_HACK_AUTO_USE_SKILL_LONG_PRESS = "QuickHackAutoUseSkillLongPressTime";

	public const string QUICK_HACK_TRY_EXIT_LONG_PRESS = "QuickHackTryExitLongPressTime";

	public const string QUICK_HACK_FORCE_EXIT_LONG_PRESS = "QuickHackForceExitLongPressTime";

	public const int QUICK_HACK_PER_RAM_WIDTH = 28;

	public const string QUICK_HACK_RAM_SELECTED_CURVE = "/Game/Aki/UI/UIResources/UiLevel/Curve/CyberSynergy/Curve_BarPawY.Curve_BarPawY";

	public const int QUICK_HACK_RAM_SELECTED_MAX_FRAME = 34;

	public const int QUICK_HACK_RAM_SELECTED_FRAME_PER_SECOND = 60;

	public const int QUICK_HACK_RAM_SELECTED_Y_MIN = 0;

	public const int QUICK_HACK_RAM_SELECTED_Y_MAX = 6;

	[StaticVariableRuleIgnore]
	public static readonly List<EBattleUiChild> battleViewExcludeChildren = new List<EBattleUiChild>
	{
		EBattleUiChild.HeadState,
		EBattleUiChild.BossState,
		EBattleUiChild.DamageView
	};

	[StaticVariableRuleIgnore]
	public static readonly List<EBattleUiChild> commonBattleViewExcludeChildren = new List<EBattleUiChild>
	{
		EBattleUiChild.HeadState,
		EBattleUiChild.BossState,
		EBattleUiChild.DamageView
	};

	public const string QUICK_HACK_SKILL_ENABLE_CLICK_COLOR = "#55DAFFFF";

	public const string QUICK_HACK_SKILL_DISABLE_CLICK_COLOR = "#FF5753FF";

	public const string QUICK_HACK_POST_PROCESS_EFFECT_PATH = "/Game/Aki/Effect/DataAsset/FilterDA/DA_PostProcess_Filter_Green.DA_PostProcess_Filter_Green";

	public const float QUICK_HACK_SCREEN_TARGET_EXTEND = 0.1f;

	public const string QUICK_HACK_AUDIO_COMMON_MARKS_LOOP = "play_ui_focus_mode_scanning_loop";

	public const string QUICK_HACK_AUDIO_COMMON_MARKS_FINISH = "play_ui_focus_mode_scanning_qh_done";

	public const string QUICK_HACK_AUDIO_COMMON_SELECT_SKILL = "play_ui_focus_mode_scanning_choice";

	public const string QUICK_HACK_AUDIO_BATTLE_MARKS_LOOP = "play_role_lucy_bat_burst01_qh_loop";

	public const string QUICK_HACK_AUDIO_BATTLE_MARKS_FINISH = "play_role_lucy_bat_burst01_qh_done";

	public const string QUICK_HACK_AUDIO_BATTLE_SELECT_SKILL = "play_role_lucy_bat_burst01_qh_select";

	public const string QUICK_HACK_AUDIO_BATTLE_USE_SKILL = "play_role_lucy_bat_burst01_qh_scanning";

	public const string QUICK_HACK_MARK_RED_COLOR = "#FF4F4BFF";

	public const string QUICK_HACK_MARK_BLUE_COLOR = "#6CF4F8FF";

	public const int QUICK_HACK_MONSTER_MARK_UPLOAD_TIME = 200;

	public const string QUICK_HACK_MARK_BACKGROUND_BLUE = "QuickHackMarkBackgroundBlue";

	public const string QUICK_HACK_MARK_PROGRESS_BLUE = "QuickHackMarkProgressBlue";

	public const string QUICK_HACK_MARK_BACKGROUND_RED = "QuickHackMarkBackgroundRed";

	public const string QUICK_HACK_MARK_PROGRESS_RED = "QuickHackMarkProgressRed";
}
