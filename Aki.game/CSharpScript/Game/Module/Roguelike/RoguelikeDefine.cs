using System;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeDefine : IStaticVariableResetter
{
	public static EElementType[]? sortElementArray;

	public const int ROGUELIKE_FORMATION_COUNT = 3;

	public const int ROGUELIKE_FORMATION_MAIN_INDEX = 0;

	public const int OUTSIDE_CURRENCY_ID = 80100001;

	public const int INSIDE_CURRENCY_ID = 80100000;

	public const int COLLECT_SCORE_ID = 80100002;

	public const int SKILL_POINT_ID = 80100003;

	public const int ROGUE_DETECTION_TAB_ID = 18;

	public const int ROGUELIKE_HELP_ID = 76;

	public const int DEFAULT_ROGUELIKE_ENTRY_RATE = 10000;

	public const string PHANTOM_SELECT_ITEM = "UiItem_PhantomSelectItem_Prefab";

	public const string ROLE_SELECT_ITEM = "UiItem_RoleSelectItem_Prefab";

	public const string COMMON_SELECT_ITEM = "UiItem_CommonSelectItem_Prefab";

	public const string ROGUELIKEVIEW_1_TEXT = "RoguelikeView_1_Text";

	public const string ROGUELIKEVIEW_2_TEXT = "RoguelikeView_2_Text";

	public const string ROGUELIKEVIEW_3_TEXT = "RoguelikeView_3_Text";

	public const string ROGUELIKEVIEW_4_TEXT = "RoguelikeView_4_Text";

	public const string ROGUELIKEVIEW_5_TEXT = "RoguelikeView_5_Text";

	public const string ROGUELIKEVIEW_6_TEXT = "RoguelikeView_6_Text";

	public const string ROGUELIKEVIEW_7_TEXT = "RoguelikeView_7_Text";

	public const string ROGUELIKEVIEW_8_TEXT = "RoguelikeView_8_Text";

	public const string ROGUELIKEVIEW_9_TEXT = "RoguelikeView_9_Text";

	public const string ROGUELIKEVIEW_10_TEXT = "RoguelikeView_10_Text";

	public const string ROGUELIKEVIEW_11_TEXT = "RoguelikeView_11_Text";

	public const string ROGUELIKEVIEW_12_TEXT = "RoguelikeView_12_Text";

	public const string ROGUELIKEVIEW_13_TEXT = "RoguelikeView_13_Text";

	public const string ROGUELIKEVIEW_14_TEXT = "RoguelikeView_14_Text";

	public const string ROGUELIKEVIEW_15_TEXT = "RoguelikeView_15_Text";

	public const string ROGUELIKEVIEW_16_TEXT = "RoguelikeView_16_Text";

	public const string ROGUELIKEVIEW_17_TEXT = "RoguelikeView_17_Text";

	public const string ROGUELIKEVIEW_18_TEXT = "RoguelikeView_18_Text";

	public const string ROGUELIKEVIEW_19_TEXT = "RoguelikeView_19_Text";

	public const string ROGUELIKEVIEW_20_TEXT = "RoguelikeView_20_Text";

	public const string ROGUELIKEVIEW_21_TEXT = "RoguelikeView_21_Text";

	public const string ROGUELIKEVIEW_22_TEXT = "RoguelikeView_22_Text";

	public const string ROGUELIKEVIEW_23_TEXT = "RoguelikeView_23_Text";

	public const string ROGUELIKEVIEW_24_TEXT = "RoguelikeView_24_Text";

	public const string ROGUELIKEVIEW_25_TEXT = "RoguelikeView_25_Text";

	public const string COMPLETE = "Complete";

	public const string ROGUELIKEVIEW_NOTFINIST_TEXT = "RoguelikeView_NotFinish_Text";

	public const string ROGUELIKEVIEW_PREVIEW_TEXT = "RoguelikeView_Preview_Text";

	public const string ROGUELIKEVIEW_FINIST_TEXT = "RoguelikeView_Finish_Text";

	public const string T_ROGUELIKETOTALELEMENT = "T_RoguelikeTotalElement";

	public const float ROGUELIKE_SPECIAL_ITEM_UNLOCK_ALPHA = 1f;

	public const float ROGUELIKE_SPECIAL_ITEM_LOCK_ALPHA = 0.6f;

	static RoguelikeDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		sortElementArray = new EElementType[4]
		{
			EElementType.Element1,
			EElementType.Element2,
			EElementType.Element3,
			EElementType.Element4
		};
	}

	public static void ResetStaticDefaultValue()
	{
		sortElementArray = null;
	}
}
