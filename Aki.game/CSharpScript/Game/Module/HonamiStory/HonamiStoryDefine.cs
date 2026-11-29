using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.HonamiStory;

public class HonamiStoryDefine : Singleton
{
	public const int HONAMI_GRID_ITEM_WIDTH = 86;

	public const int HONAMI_GRID_ITEM_HEIGHT = 86;

	public const int HONAMI_GRID_ITEM_WIDTH_MOBILE = 134;

	public const int HONAMI_GRID_ITEM_HEIGHT_MOBILE = 134;

	public const int HONAMI_GRID_ITEM_HORIZONTAL_INTERVAL = 2;

	public const int HONAMI_GRID_ITEM_VERTICAL_INTERVAL = 2;

	public const int HONAMI_GRID_ITEM_HORIZONTAL_INTERVAL_MOBILE = 2;

	public const int HONAMI_GRID_ITEM_VERTICAL_INTERVAL_MOBILE = 2;

	public const int HONAMI_ROLE_TEAM_COUNT = 3;

	public const int HONAMI_ROLE_SLOT_OFFSET = 100;

	public const int HONAMI_ROLE_SLOT_MAX = 6;

	public const int HONAMI_DUNGEON_DEFAULT_AREA_ID = 1;

	public const int HONAMI_ROLE_VIRTUAL_SCORE = 100;

	public const string HONAMI_EMPTY_GRID_BG = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity28/HonamiStory/HonamiStoryBackpack/SP_GridEmpty.SP_GridEmpty";

	public const string HONAMI_MASCOT_EMPTY_PATH = "/Game/Aki/UI/UIResources/UiActivity/Image/Activity28/HonamiStory/HonamiStoryHead/T_HonamiStoryHeadBEmpty.T_HonamiStoryHeadBEmpty";

	public const string HONAMI_MASCOT_EMPTY_BIG_PATH = "/Game/Aki/UI/UIResources/UiActivity/Image/Activity28/HonamiStory/HonamiStoryHead/T_HonamiStoryHeadAEmpty.T_HonamiStoryHeadAEmpty";

	public const int HONAMI_DUNGEON_ENTRANCE_ID = 1521;

	public const float HONAMI_ENABLE_ALPHA = 1f;

	public const float HONAMI_DISABLE_ALPHA = 0.4f;

	public const int HONAMI_BAKCPACK_CLICK_CD = 300;

	public const int HONAMI_DUNGEON_ID = 8760;

	public const int HONAMI_MAIN_QUEST_ID = 880000044;

	public const int HONAMI_MAX_SHOW_REVENUE = 99999999;

	public const string RICHTXT_QUEST = "<color=#b3dffa>{0}</color>";

	public readonly Dictionary<EHonamiStoryItemType, string> honamiItemTypeMap = new Dictionary<EHonamiStoryItemType, string>
	{
		{
			EHonamiStoryItemType.Plugin,
			"HonamiStory_ItemType_Plugin"
		},
		{
			EHonamiStoryItemType.Normal,
			"HonamiStory_ItemType_Normal"
		}
	};

	public readonly Dictionary<EHonamiStoryBackpackType, EHonamiStoryBackpack> HonamiBackpackTypeMap = new Dictionary<EHonamiStoryBackpackType, EHonamiStoryBackpack>
	{
		{
			EHonamiStoryBackpackType.Inventory,
			EHonamiStoryBackpack.Inventory
		},
		{
			EHonamiStoryBackpackType.Backpack,
			EHonamiStoryBackpack.Backpack
		},
		{
			EHonamiStoryBackpackType.PickUpBox,
			EHonamiStoryBackpack.PickUpBox
		},
		{
			EHonamiStoryBackpackType.Player,
			EHonamiStoryBackpack.Player
		}
	};

	public readonly Dictionary<EHonamiStoryCollectState, string> collectStateToScoreRewardMap = new Dictionary<EHonamiStoryCollectState, string>
	{
		{
			EHonamiStoryCollectState.Unfinished,
			"SP_HonamiStoryScoreReward_Unfinished"
		},
		{
			EHonamiStoryCollectState.Finished,
			"SP_HonamiStoryScoreReward_Finished"
		},
		{
			EHonamiStoryCollectState.GotReward,
			"SP_HonamiStoryScoreReward_GotReward"
		}
	};

	public readonly Dictionary<EHonamiStoryCollectState, string> honamiCollectStateMap = new Dictionary<EHonamiStoryCollectState, string>
	{
		{
			EHonamiStoryCollectState.Unfinished,
			"HonamiStory_Collect_Unfinished"
		},
		{
			EHonamiStoryCollectState.Finished,
			"HonamiStory_Collect_Finished"
		},
		{
			EHonamiStoryCollectState.GotReward,
			"HonamiStory_Collect_GotReward"
		}
	};

	public readonly Dictionary<EHonamiStoryWeaponType, string> honamiWeaponTypeMap = new Dictionary<EHonamiStoryWeaponType, string>
	{
		{
			EHonamiStoryWeaponType.Attack,
			"HonamiStory_Weapon_Type_1"
		},
		{
			EHonamiStoryWeaponType.Explore,
			"HonamiStory_Weapon_Type_2"
		},
		{
			EHonamiStoryWeaponType.Support,
			"HonamiStory_Weapon_Type_3"
		}
	};

	public const int HONAMI_HELP_MAIN = 431;

	public const int HONAMI_HELP_BACKPACK = 434;

	public const int HONAMI_HELP_WEAPONSELECT = 436;

	public const int HONAMI_HELP_READYGO = 437;

	public const int HONAMI_HELP_TALENT = 439;

	public const int HONAMI_HELP_WANTED = 440;

	public const int HONAMI_HELP_SHOP = 441;

	public const int HONAMI_HELP_COLLECT = 442;

	private static HonamiStoryDefine? _instance;

	public static HonamiStoryDefine Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new HonamiStoryDefine();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		HonamiStoryDefine? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static HonamiStoryDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
