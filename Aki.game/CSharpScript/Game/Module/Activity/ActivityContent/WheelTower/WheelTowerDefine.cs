using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public static class WheelTowerDefine
{
	public const int LEVEL_BOSS_NUM = 4;

	public const int TEMPLATE_ROLE_LEVEL = 90;

	public const int WHEEL_TOWER_VERSION_32 = 32;

	public const int ASSISTANCE_BURN_ROLE_COUNT = 3;

	public const string TEXT_ASSISTANCE_ENERGY_NOT_FULL = "NewTower_SPBUFFRoleNofull";

	public const string TEXT_ASSISTANCE_ROLE_IN_TEAM = "NewTower_SPBUFFRoleInteam";

	public const string TEXT_ROLE_USED_BY_SP = "NewTower_RoleUsedbySP";

	public const string TEXT_ASSISTANCE_ROLE_USED = "NewTower_SPBUFFRoleUsed";

	public const string TEXT_ASSISTANCE_ACTIVE_NUM = "NewTower_SPBUFF_Times";

	public const string TEXT_ASSISTANCE_ACTIVE_NUM_USED = "NewTower_SPBUFF_TimesUsed";

	public const string TEXT_ASSISTANCE_NO_ACTIVE_NUM = "NewTower_NoSPBUFFtimes";

	public const string ASSISTANCE_BURN_FLAME_RESOURCE_ID = "UiItem_ItemHotEntry";

	public const string TEXT_BUFF_TAB_NORMAL = "NewTower_NomalBUFF";

	public const string TEXT_BUFF_TAB_SPECIAL = "NewTower_SPBUFF";

	public const int BUFF_TYPE_NORMAL = 0;

	public const int BUFF_TYPE_SPECIAL = 1;

	public const float WHEEL_TOWER_RESULT_SCORE_TWEEN_DURATION = 0.4f;

	public const int WHEEL_TOWER_REPEAT_WAVE_ROUND = 3;

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EScoreLevel, string> LevelItemMappingTable = new Dictionary<EScoreLevel, string>
	{
		{
			EScoreLevel.B,
			"UiItem_ScoreB"
		},
		{
			EScoreLevel.A,
			"UiItem_ScoreA"
		},
		{
			EScoreLevel.S,
			"UiItem_ScoreS"
		},
		{
			EScoreLevel.SS,
			"UiItem_ScoreSS"
		},
		{
			EScoreLevel.SSS,
			"UiItem_ScoreSSS"
		},
		{
			EScoreLevel.KingRed,
			"UiItem_ScoreKingRed"
		},
		{
			EScoreLevel.King,
			"UiItem_ScoreKingColor"
		}
	};

	public const int XINYUEHU_SILVER_MEDAL_ID = 52;

	public const int XINYUEHU_GOLD_MEDAL_ID = 53;

	public static bool IsXinyuehuMedal(int medalId)
	{
		if (medalId != 52)
		{
			return medalId == 53;
		}
		return true;
	}
}
