using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Inventory;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenceDefine : IStaticVariableResetter
{
	public enum EActivityType
	{
		Defense = 1,
		Attack
	}

	public enum ETabType
	{
		Single,
		Online
	}

	public const int DEFAULT_ID = 0;

	public const int NIL_PHANTOM_ID = -1;

	public const int INSTANCE_SUCCESS = 3018;

	public const int INSTANCE_FAIL = 3017;

	public const string EXIT_POPUP_TITLE = "TowerDefence_ExitTitle";

	public const string EXIT_POPUP_CONTENT = "TowerDefence_ExitContent";

	public const string EXIT_POPUP_TIPS_SINGLE = "TowerDefence_ExitTipsSingle";

	public const string EXIT_POPUP_TIPS_MULTI = "TowerDefence_ExitTipsMulti";

	public const string SETTLE_TEXT_EXIT_BTN = "Text_ButtonTextExit_Text";

	public const string SETTLE_TEXT_RESTART_BTN = "Text_ChallengeAgain_Text";

	public const string SETTLE_TEXT_TITLE_WIN = "Text_ChallengeSuccess_Text";

	public const string SETTLE_TEXT_TITLE_LOSE = "TowerDefenceSettlement01";

	public const string SETTLE_TEXT_HIGHEST_TIME = "TowerDefenceBestTime";

	public const string SETTLE_TEXT_HIGHEST_SCORE = "TowerDefence_GPint";

	public const string SETTLE_TEXT_RECORD_TITLE_CHALLENGE = "PrefabTextItem_3771425333_Text";

	public const string SETTLE_TEXT_RECORD_TITLE_CHALLENGE_LOSE = "TowerDefencelose";

	public const string SETTLE_TEXT_RECORD_TITLE_NORMAL = "PrefabTextItem_1350027209_Text";

	public const string LEVEL_TEXT_DIFFICULTY_NORMAL = "TowerDefence_DifficultyNormal";

	public const string LEVEL_TEXT_DIFFICULTY_HARD = "TowerDefence_DifficultyHard";

	public const string LEVEL_TEXT_SUB_LEVEL_LOCKED = "TowerDefence_SubLevelLocked";

	public const string LEVEL_TEXT_SUB_LEVEL_UNPASSED = "TowerDefence_SubLevelUnpassed";

	public const string LEVEL_TEXT_SUB_LEVEL_PASSED = "TowerDefence_SubLevelPassed";

	public const string LEVEL_TEXT_LEVEL_LOCKED_TIP = "TowerDefence_LevelLocked";

	public const string LEVEL_TEXT_PRE_NORMAL_UNPASSED = "OnlineGymnasium_LevelRst";

	public const string LEVEL_TEXT_BOSS_RUSH_LOCKED = "TowerDefence_Lcok_TipsText";

	public const string LEVEL_TEXT_COUNT_DOWN_WRAP = "ActivityMowing_UnlockCondition";

	public const string IN_BATTLE_SKILL_TITLE_BG_CURRENT = "T_LordGymTitleBgB";

	public const string IN_BATTLE_SKILL_TITLE_BG_NORMAL = "T_LordGymTitleBgA";

	public static HashSet<int> entranceSet;

	public static Dictionary<ETabType, string> tabText;

	public static Dictionary<InventoryDefine.EQuality, string> inBattleQualitySpriteKey;

	static TowerDefenceDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		entranceSet = new HashSet<int> { 8170, 8180, 8610 };
		tabText = new Dictionary<ETabType, string>
		{
			{
				ETabType.Single,
				"OnlineGymnasium_SingleListName"
			},
			{
				ETabType.Online,
				"OnlineGymnasium_OnlineListName"
			}
		};
		inBattleQualitySpriteKey = new Dictionary<InventoryDefine.EQuality, string>
		{
			{
				InventoryDefine.EQuality.White,
				"SP_VisionlQualityA"
			},
			{
				InventoryDefine.EQuality.Green,
				"SP_VisionlQualityB"
			},
			{
				InventoryDefine.EQuality.Blue,
				"SP_VisionlQualityC"
			},
			{
				InventoryDefine.EQuality.Purple,
				"SP_VisionlQualityD"
			},
			{
				InventoryDefine.EQuality.Orange,
				"SP_VisionlQualityE"
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		entranceSet = null;
		tabText = null;
		inBattleQualitySpriteKey = null;
	}
}
