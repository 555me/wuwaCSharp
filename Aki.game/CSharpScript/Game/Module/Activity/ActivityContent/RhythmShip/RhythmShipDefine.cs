using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip;

public class RhythmShipDefine : IStaticVariableResetter
{
	public const int RHYTHMSHIP_CAILBRATION_MOVE_TIME = 3000;

	public const int RHYTHMSHIP_RHYTHM_RANK_REQUEST_TIME = 1800;

	public const int RHYTHMSHIP_CAILBRATION_MAX_VALUE = 150;

	public const int RHYTHMSHIP_CAILBRATION_LONG_CLICK_CHANGE_TIME = 100;

	public const int RHYTHMSHIP_CAILBRATION_VIEW_MOVE_CIRCLE_MAX = 1000;

	public const int RHYTHMSHIP_CAILBRATION_STOP_CIRCLE_SHOW_TIME = 1000;

	public static Dictionary<int, string> rhythmShipLevelRatingBgTexture;

	public static Dictionary<int, string> rhythmShipLevelRatingSettlementTexture;

	public static Dictionary<int, string> rhythmShipDifficultyText;

	public static Dictionary<int, string> rhythmShipSettlementText;

	public static Dictionary<int, FColor> rhythmShipRankNiaLightColor;

	public const int RHYTHMSHIP_MAX_DIFFICUTY_STAR = 9;

	static RhythmShipDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		rhythmShipLevelRatingBgTexture = new Dictionary<int, string>
		{
			[1] = "T_RhythmShipEndLevelBg03",
			[2] = "T_RhythmShipEndLevelBg03",
			[3] = "T_RhythmShipEndLevelBg03",
			[4] = "T_RhythmShipEndLevelBg01",
			[5] = "T_RhythmShipEndLevelBg02",
			[0] = ""
		};
		rhythmShipLevelRatingSettlementTexture = new Dictionary<int, string>
		{
			[1] = "T_IconLevelSSS",
			[2] = "T_IconLevelSS",
			[3] = "T_IconLevelS",
			[4] = "T_IconLevelA",
			[5] = "T_IconLevelB",
			[0] = ""
		};
		rhythmShipDifficultyText = new Dictionary<int, string>
		{
			[1] = "RhythmShipLevelDifficultyEasy",
			[2] = "RhythmShipLevelDifficultyMiddle",
			[3] = "RhythmShipLevelDifficultyDifficulty"
		};
		rhythmShipSettlementText = new Dictionary<int, string>
		{
			[0] = "Miss",
			[1] = "OK",
			[2] = "Good",
			[3] = "Great",
			[4] = "Perfect"
		};
		rhythmShipRankNiaLightColor = new Dictionary<int, FColor>
		{
			[1] = FColor.FromHex("FFF59EFF"),
			[2] = FColor.FromHex("99E6FFFF"),
			[3] = FColor.FromHex("D3974EFF"),
			[0] = FColor.FromHex("FFFFFFFF")
		};
	}

	public static void ResetStaticDefaultValue()
	{
		rhythmShipLevelRatingBgTexture = null;
		rhythmShipLevelRatingSettlementTexture = null;
		rhythmShipDifficultyText = null;
		rhythmShipSettlementText = null;
		rhythmShipRankNiaLightColor = null;
	}
}
