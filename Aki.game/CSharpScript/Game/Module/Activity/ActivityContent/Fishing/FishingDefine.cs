using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingDefine : IStaticVariableResetter
{
	public static Dictionary<int, string>? fishingQualityColor;

	public static Dictionary<int, string>? fishingStateText;

	public static Dictionary<int, string>? fishingStateColorText;

	public static Dictionary<int, string>? fishingSelectStateColorText;

	public static Dictionary<int, string>? fishingQuestPoolColorText;

	public static Dictionary<int, string>? fishingEntrustTypeText;

	public static Dictionary<int, string>? fishingItemTypeText;

	public static Dictionary<int, string>? fishingItemTimeText;

	public static Dictionary<int, string>? fishingNodeTypeText;

	public static List<int>? fishingItemList;

	public static List<int>? fishingEffectList;

	public const int UNVALID_ITEM_BLOCK_ID = -1;

	public const int BACKPACK_ROW_COUNT = 7;

	public const int BACKPACK_COL_COUNT = 8;

	public const int INTERACT_ROW_COUNT = 3;

	public const int INTERACT_COL_COUNT = 6;

	public const string EMPTY_SPRITE = "SP_GridEmpty";

	public const string DISABLE_SPRITE = "SP_GridSellDisable";

	public const string PREVIEW_SPRITE = "SP_GridFinsh";

	public const string SINGLE_OCCUPANCY_SPRITE = "SP_GridReplace";

	public const string MULTI_OCCUPANCY_SPRITE = "SP_GridError";

	public const string PROHIBIT_SPRITE = "SP_GridError";

	public const string FINISH_SPRITE = "SP_GridQuality";

	public const string OUTLINE_SPRITE = "SP_GridFinsh";

	public const string PREVIEW_ERROR_SPRITE = "SP_GridError";

	public const string PREVIEW_OCCUPANCY_SPRITE = "SP_GridReplace";

	public const string PREVIEW_MATCH_SPRITE = "SP_GridFinsh";

	public const string MATCH_SPRITE = "SP_GridFinsh";

	public const int FISHING_CURRENCY_ITEMID = 27;

	public const int FISHING_ENTRUST_ITEMID = 28;

	public const int FISHING_TECH_SHOW_ITEM_ONE = 38;

	public const int FISHING_TECH_SHOW_ITEM_TWO = 37;

	public const int FISHING_TECH_SHOW_ITEM_THREE = 29;

	public const int FISHING_TECH_SHOW_ITEM_FOUR = 30;

	public const int FISHING_TECH_SHOW_ITEM_FIVE = 31;

	public const int FISHING_DELEGATE_CURRENCY_ITEMID = 8;

	public const int BOMB_ITEMID = 32;

	public const int BAIT_ITEMID = 33;

	public const string SILVER_CUP_ICON = "T_IconCupSilver";

	public const string GOLD_CUP_ICON = "T_IconCupGold";

	public const string TIPS_ICON = "T_TipsWorldNavigation";

	public const int SAILING_TIME_HELP_ID = 185;

	public const int SAILING_DURABILITY_HELP_ID = 186;

	public const int SAILING_REPUTATION_HELP_ID = 188;

	public const int SAILING_QUEST_HELP_ID = 191;

	public const int SAILING_DAY_TIME = 18000;

	public const int SAILING_NIGHT_TIME = 68400;

	public const int FISHING_TECH_FIRST_NODE_AREA = 0;

	public const int FISHING_TECH_BEHIND_NODE_AREA = 3;

	public const int FISHING_TECH_LAST_NODE_AREA = 4;

	public const int PHOEBE_ID = 1506;

	public const int PLAYER_TECH_TYPE = 4;

	public const int PHOEBE_TECH_TYPE = 5;

	public const string FISHING_FEMALE_TEXTURE = "T_NavigationRoleFemale";

	public const string FISHING_MALE_TEXTURE = "T_NavigationRoleMale";

	public const string FISHING_PHOEBE_TEXTURE = "T_NavigationRoleFeibi";

	public const string FISHING_FEMALE_ICON_SPRITE = "SP_RoleFemale";

	public const string FISHING_MALE_ICON_SPRITE = "SP_RoleMale";

	public const string FISHING_PHOEBE_ICON_SPRITE = "SP_RoleFeibi";

	public const int QUEST_ROW_COUNT = 3;

	public const int QUEST_COL_COUNT = 5;

	public const int FISHING_POINT_MARK_ID = 9;

	public const int FISHING_POINT_QUEST_MARK_ID = 20;

	public const int FISHING_QUICK_SAIL_POOL = 3;

	public const int FISHING_SIZE_TYPE = 3;

	public const int CAGE_LIST_HELPID = 193;

	public const int TRAWL_LIST_HELPID = 194;

	public const int TRAWL_TECH_TYPE = 12;

	public const int FISHING_CAGE_TECH = 6;

	public static readonly FName materialProgressName;

	public const string FISHING_FEMALE_TECH_AUDIO = "play_vo_nvzhu_sys_fishing_techupgrade0";

	public const string FISHING_MALE_TECH_AUDIO = "play_vo_nanzhu_sys_fishing_techupgrade0";

	public const string FISHING_PHOEBE_TECH_AUDIO = "play_vo_feibi_sys_fishing_techupgrade0";

	public const int FISHING_TECH_AUDIO_SIZE = 3;

	public const string FISHING_TECH_MATERIAL_NOT_ENOUGHT = "<color=#c25757>{0}</color>";

	public const string FISHING_TECH_MATERIAL_ENOUGHT = "<color=#81764c>{0}</color>";

	public const string FISHING_TECH_MATERIAL_WHITE_ENOUGHT = "<color=#ffffff>{0}</color>";

	public const string FISHING_SKILL_BOMB_NOT_ENOUGH = "Fishing_SkillTip1";

	public const string FISHING_SKILL_IN_CD = "Fishing_SkillTip2";

	public const string FISHING_SKILL_BAIT_NOT_ENOUGH = "Fishing_SkillTip3";

	public const string FISHING_SKILL_BAIT_SUCCESS = "Fishing_SkillTip4";

	public const string FISHING_SKILL_BOMB_SUCCESS = "Fishing_SkillTip5";

	public const string FISHING_SKILL_BAIT_LIMIT = "Fishing_SkillTip6";

	public const int FISHING_NORMAL_ENTRUST_POOL = 4;

	public const int FISHING_HIGHT_VALUE_ENTRUST_POOL = 2;

	public const string FISHING_GLODEN_TEXTURE = "/Game/Aki/UI/UIResources/UiActivity/Image/Navigation/T_IconCupGold.T_IconCupGold";

	public const string FISHING_SILVER_TEXTURE = "/Game/Aki/UI/UIResources/UiActivity/Image/Navigation/T_IconCupSilver.T_IconCupSilver";

	static FishingDefine()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		materialProgressName = new FName("Progress");
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		fishingQualityColor = new Dictionary<int, string>
		{
			{ 0, "FFFFFFFF" },
			{ 1, "ffffff00" },
			{ 2, "C788E9FF" },
			{ 3, "7BCDF5FF" },
			{ 4, "7BCDF5FF" }
		};
		fishingStateText = new Dictionary<int, string>
		{
			{ 1, "FishingReceiving" },
			{ 2, "FishingFinishing" },
			{ 0, "FishingReceiving" },
			{ 3, "FishingDoing" }
		};
		fishingStateColorText = new Dictionary<int, string>
		{
			{ 1, "#59B4D3" },
			{ 2, "#5CC35E" },
			{ 0, "#59B4D3" },
			{ 3, "#FFFFFF" }
		};
		fishingSelectStateColorText = new Dictionary<int, string>
		{
			{ 1, "#59B4D3" },
			{ 2, "#5CC35E" },
			{ 0, "#59B4D3" },
			{ 3, "#5B544A" }
		};
		fishingQuestPoolColorText = new Dictionary<int, string>
		{
			{ 1, "#A69B62" },
			{ 2, "#6EA079" },
			{ 3, "#A69B62" },
			{ 4, "#5F89A1" },
			{ 5, "#6EA079" }
		};
		fishingEntrustTypeText = new Dictionary<int, string>
		{
			{ 0, "FishingTagFishing" },
			{ 1, "FishingTagMaterial" },
			{ 2, "FishingTagDeliver" }
		};
		fishingItemTypeText = new Dictionary<int, string>
		{
			{ 3, "Fishing_FishingKing" },
			{ 4, "Fishing_FishingMaterial" },
			{ 1, "Fishing_FishingNormal" },
			{ 2, "Fishing_FishingVariation" }
		};
		fishingItemTimeText = new Dictionary<int, string>
		{
			{ 2, "Fishing_OnlyDay" },
			{ 3, "Fishing_OnlyNight" },
			{ 1, "Fishing_WholeDay" }
		};
		fishingNodeTypeText = new Dictionary<int, string>
		{
			{ 1, "Fishing_TechType1" },
			{ 2, "Fishing_TechType2" },
			{ 3, "Fishing_TechType3" }
		};
		List<int> collection = new List<int> { 71510101, 71510102, 71510103, 71510201, 71510202, 71510203 };
		fishingItemList = new List<int> { 38, 37, 29, 30, 31, 27 };
		fishingItemList.AddRange(collection);
		fishingEffectList = new List<int> { 880700303, 880700310, 880700305, 880700307 };
	}

	public static void ResetStaticDefaultValue()
	{
		fishingQualityColor = null;
		fishingStateText = null;
		fishingStateColorText = null;
		fishingSelectStateColorText = null;
		fishingQuestPoolColorText = null;
		fishingEntrustTypeText = null;
		fishingItemTypeText = null;
		fishingItemTimeText = null;
		fishingNodeTypeText = null;
		fishingItemList = null;
		fishingEffectList = null;
	}
}
