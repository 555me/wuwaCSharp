using System.Collections.Generic;

namespace CSharpScript.Game.Module.Kurotato;

public static class KurotatoDefine
{
	public const int KUTOTATO_COMBO_LEVEL_CONFIG_LENGTH = 4;

	public const float NOT_FINISH_ALPHA = 1f;

	public const float FINISH_ALPHA = 0.5f;

	public const int KUROTATO_LEVEL_SELECT_HELPID = 573;

	public const int KUROTATO_ROLE_SELECT_HELPID = 574;

	public const int KUROTATO_HAND_BOOK_HELPID = 575;

	public const int KUROTATO_ENDLESS_LEVEL_SELECT_HELPID = 614;

	public const int KUROTATO_ARCHIVE_HELPID = 630;

	public const string KUROTATO_COLOR_UP = "#31dea7";

	public const string KUROTATO_COLOR_DOWN = "#f53864";

	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyDictionary<EKurotatoCardType, string> KurotatoHandBookTabName = new Dictionary<EKurotatoCardType, string>
	{
		{
			EKurotatoCardType.None,
			""
		},
		{
			EKurotatoCardType.Weapon,
			"Kurotato_HandBook_Weapon_Tab"
		},
		{
			EKurotatoCardType.Item,
			"Kurotato_HandBook_Item_Tab"
		}
	};

	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyDictionary<EKurotatoLevelDifficulty, string> KurotatoLevelDifficultyToText = new Dictionary<EKurotatoLevelDifficulty, string>
	{
		{
			EKurotatoLevelDifficulty.TeachEasy,
			"Kurotato_LevelTab_TeachEasy"
		},
		{
			EKurotatoLevelDifficulty.TeachDifficulty,
			"Kurotato_LevelTab_TeachDifficulty"
		},
		{
			EKurotatoLevelDifficulty.Interest,
			"Kurotato_LevelTab_Interest"
		},
		{
			EKurotatoLevelDifficulty.Endless,
			"Kurotato_LevelTab_Endless"
		}
	};
}
