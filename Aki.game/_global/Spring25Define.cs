using System;
using System.Collections.Generic;

public class Spring25Define : IStaticVariableResetter
{
	public const int SANHUA_SKIN_ITEM_ID = 81011102;

	public const int PROGRESS_BLINK_WAITING_TIME = 1000;

	public const string PROGRESS_TEXT_ID_IN_SUBVIEW = "Springsystem_1";

	public const string REWARD_TITLE_TEXT_ID_IN_SUBVIEW = "Springsystem_2";

	public const string BUTTON_TEXT_ID_IN_SUBVIEW = "Springsystem_3";

	public const string NO_LETTER_TIPS_TEXT_ID = "SpringMessage_1";

	public const string REMAIN_CHANCE_NOT_ENOUGH = "SpringMessage_2";

	public const string BUTTON_TEXT_ID_IN_DIALOG = "Springsystem_4";

	public const string FUNCTION_AND_NUMBER_TEXT_ID = "Springsystem_5";

	public const string ALL_CHARACTER_INVITED = "Springsystem_6";

	public const int START_MALE_CHAT_CONFIG_ID = 99;

	public const int START_FEMALE_CHAT_CONFIG_ID = 100;

	public static Dictionary<string, int>? Spring25DialogIndex;

	static Spring25Define()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Spring25DialogIndex = new Dictionary<string, int>
		{
			{ "Bubble01", 0 },
			{ "Bubble02", 1 },
			{ "Bubble03", 2 },
			{ "Bubble04", 3 },
			{ "Bubble05", 4 },
			{ "Bubble06", 5 },
			{ "Bubble07", 6 },
			{ "Bubble08", 7 }
		};
	}

	public static void ResetStaticDefaultValue()
	{
		Spring25DialogIndex = null;
	}
}
