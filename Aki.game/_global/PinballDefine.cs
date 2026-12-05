using System;

public class PinballDefine : IStaticVariableResetter
{
	public const string WEAPON_CANNOT_EQUIP_ICON_PATH = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity33/CatapultStory/OutSide/SP_IconTitle02.SP_IconTitle02";

	public const int PINBALL_ACTIVITY_CACHE_KEY3_ROLE = 0;

	public const int PINBALL_ACTIVITY_CACHE_KEY2_ROLE_RED_DOT = 0;

	public const int PINBALL_ROLE_MULTIPLE_LEVEL_UP_TIMES = 10;

	public const int PINBALL_DEFAULT_TIPS_DURATION = 2000;

	public const int PINBALL_CURRENCY_ITEM_ID = 89500002;

	public const int PINBALL_FORMATION_MAX_SIZE = 3;

	public const string PINBALL_ITEMBASE_NUMBER_RESID = "SP_ComItemNum0";

	public const int PINBALL_MAIN_LEVEL_HELP = 555;

	public const int PINBALL_DAILY_LEVEL_HELP = 556;

	public const int PINBALL_TOWER_LEVEL_HELP = 557;

	public static string[]? pinballRankTopIconResourceKeys;

	static PinballDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		pinballRankTopIconResourceKeys = new string[4] { "", "T_RankListNo1", "T_RankListNo2", "T_RankListNo3" };
	}

	public static void ResetStaticDefaultValue()
	{
		pinballRankTopIconResourceKeys = null;
	}
}
