using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public static class WheelTowerDefine
{
	public const int LEVEL_BOSS_NUM = 4;

	public const int TEMPLATE_ROLE_LEVEL = 90;

	public const int WHEEL_TOWER_VERSION_32 = 32;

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
}
