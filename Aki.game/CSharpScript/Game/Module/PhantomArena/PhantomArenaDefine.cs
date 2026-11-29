using System.Collections.Generic;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.PhantomArena;

public class PhantomArenaDefine
{
	public enum EPhantomBattleSettleReason
	{
		CommonSettle,
		RoundSettle,
		LimitSettle
	}

	public const int CARD_COUNT_PER_PAGE = 8;

	public const string CARD_ALL_ELEMENT_TAB_ICON_PATH = "/Game/Aki/UI/UIResources/Common/Image/IconElementRound/T_IconElementAll.T_IconElementAll";

	public const string CARD_ALL_ELEMENT_TAB_COLOR = "FFFFFFFF";

	public const string CARD_SLOT_FRAME_NORMAL_ICON_PATH = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity24/SoundRemnantArena/Outside/SP_IconOutsideTeamListNor.SP_IconOutsideTeamListNor";

	public const string CARD_SLOT_FRAME_GOLD_ICON_PATH = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity24/SoundRemnantArena/Outside/SP_IconOutsideTeamListGold.SP_IconOutsideTeamListGold";

	public const string CARD_COST_TEXT_ID = "PhantomBattle_1001";

	public const string CARD_ATTACK_TEXT_ID = "PhantomBattle_1002";

	public const string CARD_LIFE_TEXT_ID = "PhantomBattle_1003";

	public const string CARD_CRIT_RATE_TEXT_ID = "PhantomBattle_1004";

	public const string CARD_CRIT_DAMAGE_TEXT_ID = "PhantomBattle_1005";

	public const string POINTS_NAME_TEXT = "PhantomBattle_1106";

	public const string ACTIVITY_SUBVIEW_TEXT_UNLOCK = "PhantomBattle_1103";

	public const int GYM_MAX_LEVEL = 7;

	public const int GYM_UNLOCK_CHECKED_CACHE_KEY = 2;

	public const int GYM_RED_DOT_CHECKED_CACHE_KEY = 3;

	[StaticVariableRuleIgnore]
	public static readonly string[] positionGymLevel = new string[7] { "left", "left", "middle", "middle", "right", "right", "right" };

	public const int REPEAT_GYM_MAX_DIFFICULTY = 2;

	public const float GYM_INERTIA_TWEEN_TIME = 0.618f;

	public const int GYM_BG_OFFSET_MAX = 330;

	public const int GYM_GYM_OFFSET_MIDDLE = -700;

	public const string ENTRANCE_TASK_TEXT_ID = "PhantomBattle_1093";

	public const string ENTRANCE_SHOP_TEXT_ID = "PhantomBattle_1094";

	public const string ENTRANCE_CARD_TEXT_ID = "PhantomBattle_1095";

	public const string ENTRANCE_ROLE_TEXT_ID = "PhantomBattle_1096";

	public const string ENTRANCE_COLLECTION_TEXT_ID = "PhantomBattle_1097";

	public const string ENTRANCE_MAINSHOP_ID = "PhantomBattle_1098";

	public const string ENTRANCE_LEVEL_COUNT_ID = "PhantomBattle_1025";

	public const string ENTRANCE_SHOP_COUNT_ID = "PhantomBattle_1100";

	public const string BVB_SPEEDUP_TIPS = "PhantomBattle_1107";

	public const string ENTRANCE_GYM_LOCK_TEXT_ID = "PhantomBattleGym_Locked";

	public const string ENTRANCE_NPC_LOCK_TEXT_ID = "PhantomBattleNpc_Locked";

	public const string ENTRANCE_MASTER_INFO_EXP_TEXT_ID = "TowerDefence_LV";

	public const string COLLECT_BADGE_GROUP_TITLE = "PrefabTextItem_3661046131_Text";

	public const string COLLECT_ELEMENT_PHYSICAL_NAME = "PhantomBattle_1123";

	public const int HELP_ID_ENTRANCE = 334;

	public const int HELP_ID_SHOP = 335;

	public const int HELP_ID_COLLECT = 338;

	public const int HELP_ID_COLLECT_NEW = 477;

	public const int HELP_ID_LEVEL = 341;

	public const int INSTANCE_SUCCESS = 3029;

	public const int INSTANCE_FAIL = 3030;

	public const string TEXT_RESULT_LEVEL_SKILL_DESC = "Text_ResultLevelSkillDesc_Text";

	public const string GYM_BG_LEFT_COLOR = "GymTabViewTextureBgLeftColor";

	public const string GYM_BG_LEFT_GRAY = "GymTabViewTextureBgLeftGray";

	public const string GYM_BG_LEFT_WHITE = "GymTabViewTextureBgLeftWhite";

	public const string GYM_BG_MIDDLE_COLOR = "GymTabViewTextureBgMiddleColor";

	public const string GYM_BG_MIDDLE_GRAY = "GymTabViewTextureBgMiddleGray";

	public const string GYM_BG_MIDDLE_WHITE = "GymTabViewTextureBgMiddleWhite";

	public const string GYM_BG_RIGHT_COLOR = "GymTabViewTextureBgRightColor";

	public const string GYM_BG_RIGHT_GRAY = "GymTabViewTextureBgRightGray";

	public const int DECK_ID_NONE = -1;

	public const int DECK_ID_EMPTY_TEMP = -100;

	public const int SPECIAL_TASK_TABTYPE = 0;

	public const string MYSTERY_NPC_HEAD = "MysteryNpcHead";

	public const int HAND_PHANTOMARENA_INDEX = -1;

	public const int UNVALID_FIGHT_ID = -1;

	public const int COST_ONE = 1;

	public const int COST_THREE = 3;

	[StaticVariableRuleIgnore]
	public static Dictionary<ECardTabType, ECardElement[]> cardTabTypeToFilterElementList = new Dictionary<ECardTabType, ECardElement[]>
	{
		{
			ECardTabType.Ice,
			new ECardElement[2]
			{
				ECardElement.Ice,
				ECardElement.Physical
			}
		},
		{
			ECardTabType.Fire,
			new ECardElement[2]
			{
				ECardElement.Fire,
				ECardElement.Physical
			}
		},
		{
			ECardTabType.Thunder,
			new ECardElement[2]
			{
				ECardElement.Thunder,
				ECardElement.Physical
			}
		},
		{
			ECardTabType.Wind,
			new ECardElement[2]
			{
				ECardElement.Wind,
				ECardElement.Physical
			}
		},
		{
			ECardTabType.Light,
			new ECardElement[2]
			{
				ECardElement.Light,
				ECardElement.Physical
			}
		},
		{
			ECardTabType.Dark,
			new ECardElement[2]
			{
				ECardElement.Dark,
				ECardElement.Physical
			}
		}
	};

	[StaticVariableRuleIgnore]
	public static Dictionary<ECardTabType, ECardElement> cardTabTypeToElementConfigId = new Dictionary<ECardTabType, ECardElement>
	{
		{
			ECardTabType.Ice,
			ECardElement.Ice
		},
		{
			ECardTabType.Fire,
			ECardElement.Fire
		},
		{
			ECardTabType.Thunder,
			ECardElement.Thunder
		},
		{
			ECardTabType.Wind,
			ECardElement.Wind
		},
		{
			ECardTabType.Light,
			ECardElement.Light
		},
		{
			ECardTabType.Dark,
			ECardElement.Dark
		}
	};

	[StaticVariableRuleIgnore]
	public static Dictionary<ECardSlotSortType, TCardSlotSortFunc> cardSlotSortTypeToSortFunc = new Dictionary<ECardSlotSortType, TCardSlotSortFunc>
	{
		{
			ECardSlotSortType.Cost,
			(CardSlotSortInfo a, CardSlotSortInfo b) => b.Cost - a.Cost
		},
		{
			ECardSlotSortType.IceFirst,
			CreateElementSortFunc(ECardElement.Ice)
		},
		{
			ECardSlotSortType.FireFirst,
			CreateElementSortFunc(ECardElement.Fire)
		},
		{
			ECardSlotSortType.ThunderFirst,
			CreateElementSortFunc(ECardElement.Thunder)
		},
		{
			ECardSlotSortType.WindFirst,
			CreateElementSortFunc(ECardElement.Wind)
		},
		{
			ECardSlotSortType.LightFirst,
			CreateElementSortFunc(ECardElement.Light)
		},
		{
			ECardSlotSortType.DarkFirst,
			CreateElementSortFunc(ECardElement.Dark)
		}
	};

	[StaticVariableRuleIgnore]
	public static TCardSlotSortFunc cardSlotDefaultSortFunc = (CardSlotSortInfo a, CardSlotSortInfo b) =>
	{
		if (a.CardType != b.CardType)
		{
			if (a.CardType == ECardType.Field)
			{
				return -1;
			}
			if (b.CardType == ECardType.Field)
			{
				return 1;
			}
			return a.CardType - b.CardType;
		}
		if (a.Cost != b.Cost)
		{
			return b.Cost - a.Cost;
		}
		if (a.Element != b.Element)
		{
			if (a.Element == 0)
			{
				return 1;
			}
			if (b.Element == 0)
			{
				return -1;
			}
			return a.Element - b.Element;
		}
		return a.CardId - b.CardId;
	};

	[StaticVariableRuleIgnore]
	public static TDeckCardSlotSortFunc deckCardSlotDefaultSortFunc = (DeckCardSlotInfo a, DeckCardSlotInfo b) =>
	{
		if (a.CardType != b.CardType)
		{
			if (a.CardType == ECardType.Field)
			{
				return -1;
			}
			if (b.CardType == ECardType.Field)
			{
				return 1;
			}
			return a.CardType - b.CardType;
		}
		if (a.Cost != b.Cost)
		{
			return b.Cost - a.Cost;
		}
		if (a.Element != b.Element)
		{
			if (a.Element == 0)
			{
				return 1;
			}
			if (b.Element == 0)
			{
				return -1;
			}
			return a.Element - b.Element;
		}
		return a.CardId - b.CardId;
	};

	[StaticVariableRuleIgnore]
	public static TDeckBuilderCardItemDataSortFunc deckBuilderCardItemDataSortFunc = (CardInfoBase a, CardInfoBase b) =>
	{
		if (a.CardType != b.CardType)
		{
			if (a.CardType == ECardType.Field)
			{
				return -1;
			}
			if (b.CardType == ECardType.Field)
			{
				return 1;
			}
			return a.CardType - b.CardType;
		}
		if (a.Cost != b.Cost)
		{
			return b.Cost - a.Cost;
		}
		if (a.Element != b.Element)
		{
			if (a.Element == 0)
			{
				return 1;
			}
			if (b.Element == 0)
			{
				return -1;
			}
			return a.Element - b.Element;
		}
		return a.CardId - b.CardId;
	};

	[StaticVariableRuleIgnore]
	public static Dictionary<EAddCardResult, string> addCardFailedResultToTipTextId = new Dictionary<EAddCardResult, string>
	{
		{
			EAddCardResult.CoreSlotLocked,
			"PhantomBattle_1056"
		},
		{
			EAddCardResult.TotalCoreCardCountLimit,
			"PhantomBattle_1073"
		},
		{
			EAddCardResult.TotalNormalCardCountLimit,
			"PhantomBattle_1074"
		},
		{
			EAddCardResult.TotalFieldCardCountLimit,
			"PhantomBattle_1141"
		},
		{
			EAddCardResult.TotalItemCardCountLimit,
			"PhantomBattle_1142"
		},
		{
			EAddCardResult.ElementLimit,
			"PhantomBattle_1054"
		},
		{
			EAddCardResult.CoreCardSlotLimit,
			"PhantomBattle_1052"
		},
		{
			EAddCardResult.NormalCardSlotLimit,
			"PhantomBattle_1052"
		},
		{
			EAddCardResult.CardMaxLimitByCost3,
			"PhantomBattleGym_cost3_Limit"
		},
		{
			EAddCardResult.CardMaxLimitByCost1,
			"PhantomBattleGym_cost1_Limit"
		}
	};

	[StaticVariableRuleIgnore]
	public static Dictionary<EUiTabViewName, string[]> phantomArenaEntranceShopTabIconMap = new Dictionary<EUiTabViewName, string[]>
	{
		{
			EUiTabViewName.PhantomArenaEntranceTaskTabView,
			new string[2] { "SP_IconOutsideShop1Nor", "SP_IconOutsideShop1Sle" }
		},
		{
			EUiTabViewName.PhantomArenaEntranceShopTabView,
			new string[2] { "SP_IconOutsideShop2Nor", "SP_IconOutsideShop2Sle" }
		}
	};

	[StaticVariableRuleIgnore]
	public static Dictionary<int, string> difficultNumTextures = new Dictionary<int, string>
	{
		{ 1, "T_ComRomeText_01" },
		{ 2, "T_ComRomeText_02" },
		{ 3, "T_ComRomeText_03" },
		{ 4, "T_ComRomeText_04" },
		{ 5, "T_ComRomeText_05" },
		{ 6, "T_ComRomeText_06" },
		{ 7, "T_ComRomeText_07" },
		{ 8, "T_ComRomeText_08" },
		{ 9, "T_ComRomeText_09" },
		{ 10, "T_ComRomeText_10" },
		{ 11, "T_ComRomeText_11" },
		{ 12, "T_ComRomeText_12" }
	};

	[StaticVariableRuleIgnore]
	public static Dictionary<EPhantomBattleSettleReason, string> phantomBattleSettleReasonToTextId = new Dictionary<EPhantomBattleSettleReason, string>
	{
		{
			EPhantomBattleSettleReason.CommonSettle,
			"PhantomBattle_1145"
		},
		{
			EPhantomBattleSettleReason.RoundSettle,
			"PhantomBattle_1146"
		},
		{
			EPhantomBattleSettleReason.LimitSettle,
			"PhantomBattle_1147"
		}
	};

	private static TCardSlotSortFunc CreateElementSortFunc(ECardElement element)
	{
		return (CardSlotSortInfo a, CardSlotSortInfo b) =>
		{
			if (a.Element != b.Element)
			{
				if (a.Element == (int)element)
				{
					return -1;
				}
				if (b.Element == (int)element)
				{
					return 1;
				}
			}
			return 0;
		};
	}
}
