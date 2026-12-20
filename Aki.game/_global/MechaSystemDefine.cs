using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;

public class MechaSystemDefine : IStaticVariableResetter
{
	public const int DEFAULT_SCENE_ID = 10001;

	public const int STORAGE_KEY_SCENE = 1;

	public const int DEFAULT_MECHA_CONFIG_ID = 90700009;

	public const int TRIAL_MECHA_ID_MAX = 10000000;

	public const string MECHA_MODEL_CASE = "RoleCase";

	public const string DEFAULT_CAMERA_BLEND_NAME = "1001";

	public const string DIY_PRESET_CAMERA_BLEND_NAME = "1001008";

	public const string PART_CONFLICT_TIPS_ID = "MechaDiy_PartConflictTips";

	public const string DIY_EMPTY_UNOWNED_ID = "MechaDiy_EmptyUnowned";

	public const string DIY_EMPTY_UNSUPPORTED_ID = "MechaDiy_EmptyUnsupported";

	public const string DIY_EMPTY_NO_DYE_ID = "MechaDiy_EmptyNoDyeColor";

	public const string DIY_EMPTY_NO_CHROMA_ID = "MechaDiy_EmptyNoChroma";

	public const string PAINT_FUNC_DYE_NAME_ID = "MechaDiy_PaintFuncDye";

	public const string PAINT_FUNC_CHROMA_NAME_ID = "MechaDiy_PaintFuncChroma";

	public const string PAINT_CHROMA_RESET_NAME_ID = "MechaDiy_PaintChromaReset";

	public const string PAINT_FILTER_ALL_NAME_ID = "MechaDiy_PaintFilterAll";

	public const string PAINT_FILTER_ALL_ICON = "MechaPaintFilterAllIconPath";

	public const string DIY_CAPTION_ICON = "MechaDiyIconPath";

	public const string PART_PAINT_UNSUPPORTED_TIPS_ID = "MechaDiy_PaintUnsupportedTips";

	public const string DYE_CONFLICT_ZONE_TIPS_ID = "MechaDiy_DyeConflictZoneTips";

	public const string DYE_UNUSABLE_TIPS_ID = "MechaDiy_DyeUnusableTips";

	public const string DYE_MULTI_UNUSABLE_TIPS_ID = "MechaDiy_DyeMultiUnusableTips";

	public const string PAINT_MULTI_CAMERA_TIPS_ID = "MechaDiy_PaintMultiCameraTips";

	public const string DIY_FORBID_TIPS_ID = "MechaDiy_ForbidTips";

	public const string DIY_PRESET_ITEM_RESOURCE_ID = "UiItem_MechaDIYPreset";

	public const string DIY_CUSTOM_TAB_NAME_ID = "Mecha_DIYTemplate_Tab_Player_Name";

	public const string DIY_RECOMMEND_TAB_NAME_ID = "Mecha_DIYTemplate_Tab_Recommended_Name";

	public const string DIY_RECOMMEND_SCALE_CURVE_RESOURCE_ID = "Curve_MechaCard_Scale";

	public const string DIY_RECOMMEND_ALPHA_CURVE_RESOURCE_ID = "Curve_MechaCard_Alpha";

	public const string CURRENT_ASSEMBLY_NAME_ID = "Mecha_DIYTemplate_ListItem_CurrentLoadout_Name";

	public const string DEFAULT_PRESET_NAME_ID_PREFIX = "Mecha_DIYTemplate_ListItem_Custom_Name";

	public const string COUNT_PRESET_NAME_ID_PREFIX = "Mecha_DIYTemplate_List_Count_Name";

	public const string SAVE_BUTTON_TEXT_ID = "Mecha_DIYTemplate_Btn_Save_Name";

	public const string APPLY_BUTTON_TEXT_ID = "Mecha_DIYTemplate_Btn_Confirm_Name";

	public const string NOT_APPLICABLE_BUTTON_TEXT_ID = "Mecha_DIYTemplate_Btn_CannotApply_Name";

	public const string NOT_SAVABLE_BUTTON_TEXT_ID = "Mecha_DIYTemplate_Btn_CannotSave_Name";

	public const string PRESET_TIPS_TEXT_1_ID = "Mecha_DIYTemplate_Tips_Reason_Text_1";

	public const string PRESET_TIPS_TEXT_2_ID = "Mecha_DIYTemplate_Tips_Reason_Text_2";

	public const string PRESET_TIPS_TEXT_3_ID = "Mecha_DIYTemplate_Tips_Reason_Text_3";

	public const string PRESET_NAMING_LENGTH_ID = "MechaPresetNameMaxLen";

	public const string PRESET_NAMING_TITLE_TEXT_ID = "Mecha_NamingPopup_Title";

	public const string PRESET_NAMING_CANCEL_TEXT_ID = "Mecha_NamingPopup_Btn_Cancel_Name";

	public const string PRESET_NAMING_CONFIRM_TEXT_ID = "Mecha_NamingPopup_Btn_Confirm_Name";

	public const string PRESET_NAMING_DEFAULT_NAME_TEXT_ID = "Mecha_NamingPopup_Input_Default_Name";

	public const string PRESET_NAMING_EMPTY_PLACEHOLDER_TEXT_ID = "Mecha_NamingPopup_Input_Empty_Placeholder";

	public const string PRESET_NAMING_EMPTY_TIPS_TEXT_ID = "Mecha_NamingPopup_ErrorBar_Empty_Tips";

	public const string PRESET_NAMING_TOO_LONG_TIPS_TEXT_ID = "Mecha_NamingPopup_ErrorBar_TooLong_Tips";

	public const string PRESET_NAMING_FORBIDDEN_WORD_TIPS_TEXT_ID = "Mecha_NamingPopup_ErrorBar_ForbiddenWord_Tips";

	public const string DIY_CUSTOM_PRESET_MAX_COUNT_CONFIG_KEY = "MechaCustomPresetMax";

	public const string DIY_SAVE_NO_CHANGE_TIPS_ID = "MechaDiy_SaveNoChangeTips";

	public const string DIY_SAVE_SUCCESS_TIPS_ID = "MechaDiy_SaveSuccessTips";

	public const string PRESET_SAVE_MAX_TIPS_ID = "MechaDiy_PresetSaveMaxTips";

	public const string SCENE_USE_TEXT_ID = "MotorUILevel_useButton";

	public const string SCENE_IN_USE_TEXT_ID = "MotorUILevel_Onuse";

	public const int MIN_MECHA_LEVEL = 1;

	public const int MIN_SKILL_LEVEL = 1;

	public const int PART_TYPE_COUNT = 5;

	public const float ENTRANCE_LINE_BEND_OFFSET_X = 50f;

	public const float ENTRANCE_CORNER_LINE_START_LENGTH = 10f;

	public const float ENTRANCE_CORNER_LINE_END_LENGTH = 10f;

	public const int DYE_ZONE_COUNT = 4;

	public const int PROP_RATIO_PER = 10000;

	public const float PROP_MUL_RATIO = 0.0001f;

	public const int FREE_STUNT_WHEEL_SLOT_COUNT = 4;

	public const int ATTRIBUTE_AND_LEVEL_HELP_ID = 718;

	public const int SKILL_HELP_ID = 719;

	public const int STUNT_HELP_ID = 720;

	public const int EXP_HELP_ID = 721;

	public const int PART_SELECT_HELP_ID = 727;

	public const int PART_PAINT_HELP_ID = 728;

	public const int DIY_HELP_ID = 729;

	public const int DIY_PRESET_HELP_ID = 789;

	public static Dictionary<EUiTabViewName, int>? TabHelpIdMap;

	public static Dictionary<EMechaSystemMode, MechaSystemUiParams>? MechaSystemModeUiParam;

	static MechaSystemDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		MechaSystemModeUiParam = new Dictionary<EMechaSystemMode, MechaSystemUiParams>
		{
			{
				EMechaSystemMode.Normal,
				new MechaSystemUiParams
				{
					DiyEntrance = true,
					SwitchVehicle = true,
					SwitchScene = true,
					PresetEntrance = true,
					EquipEntrance = true,
					LevelUpEntrance = true,
					SkillUpgradeEntrance = true,
					SkillRecommend = true,
					SkillInputTeachJump = true
				}
			},
			{
				EMechaSystemMode.Trial,
				new MechaSystemUiParams
				{
					DiyEntrance = false,
					SwitchVehicle = false,
					Tabs = new HashSet<EUiTabViewName>
					{
						EUiTabViewName.MechaAttributeTabView,
						EUiTabViewName.MechaSkillTabView
					},
					SwitchScene = false,
					PresetEntrance = false,
					EquipEntrance = false,
					LevelUpEntrance = false,
					SkillUpgradeEntrance = false,
					SkillRecommend = false,
					SkillInputTeachJump = false
				}
			},
			{
				EMechaSystemMode.Preview,
				new MechaSystemUiParams
				{
					DiyEntrance = false,
					SwitchVehicle = false,
					SwitchScene = false,
					PresetEntrance = false,
					EquipEntrance = false,
					LevelUpEntrance = false,
					SkillUpgradeEntrance = false,
					SkillRecommend = false,
					SkillInputTeachJump = false
				}
			}
		};
		TabHelpIdMap = new Dictionary<EUiTabViewName, int>
		{
			{
				EUiTabViewName.MechaAttributeTabView,
				718
			},
			{
				EUiTabViewName.MechaSkillTabView,
				719
			},
			{
				EUiTabViewName.MechaStuntTabView,
				720
			},
			{
				EUiTabViewName.MechaDiyTabView,
				729
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		MechaSystemModeUiParam = null;
		TabHelpIdMap = null;
	}
}
