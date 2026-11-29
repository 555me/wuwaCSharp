using System;
using System.Collections.Generic;
using UnrealEngine;

public static class RhythmGameModelDefine
{
	[StaticVariableRuleIgnore]
	public static IReadOnlyDictionary<EKuroRhythmGameRating, string> RhythmGameHitResultTexture = new Dictionary<EKuroRhythmGameRating, string>
	{
		{
			(EKuroRhythmGameRating)0,
			"T_RhythmGamePerfect"
		},
		{
			(EKuroRhythmGameRating)1,
			"T_RhythmGameGreat"
		},
		{
			(EKuroRhythmGameRating)2,
			"T_RhythmGameGood"
		},
		{
			(EKuroRhythmGameRating)3,
			"T_RhythmGameBad"
		},
		{
			(EKuroRhythmGameRating)4,
			"T_RhythmGameMiss"
		},
		{
			(EKuroRhythmGameRating)5,
			""
		}
	};

	public const string RHYTHM_GAME_TUNNEL_LINE_HIT_EFFECT = "/Game/Aki/Effect/DataAsset/Niagara/Scene/3_2/3_2YinYou/DA_FX_Yinyou_Rectangle_Sparks_02.DA_FX_Yinyou_Rectangle_Sparks_02";

	[StaticVariableRuleIgnore]
	private static IReadOnlyDictionary<string, string> RhythmGameHitEffectPath = new Dictionary<string, string>
	{
		{ "IconBurstSparks01", "/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_Yinyou_Icon_Burst_Sparks_01.DA_Fx_Group_Yinyou_Icon_Burst_Sparks_01" },
		{ "IconBurstSparks02", "/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_Yinyou_Icon_Burst_Sparks_02.DA_Fx_Group_Yinyou_Icon_Burst_Sparks_02" },
		{ "IconBurstSparks03", "/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_Yinyou_Icon_Burst_Sparks_03.DA_Fx_Group_Yinyou_Icon_Burst_Sparks_03" },
		{ "IconCylind", "/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_Yinyou_Icon_Cylind.DA_Fx_Group_Yinyou_Icon_Cylind" },
		{ "IconCylindB", "/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_Yinyou_Icon_Cylind_B.DA_Fx_Group_Yinyou_Icon_Cylind_B" },
		{ "IconCylindW", "/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_Yinyou_Icon_Cylind_W.DA_Fx_Group_Yinyou_Icon_Cylind_W" },
		{ "RectangleSparks", "/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_Yinyou_Rectangle_Sparks_01.DA_Fx_Group_Yinyou_Rectangle_Sparks_01" },
		{ "ChuanYue", "/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_SYinyou_ChuanYue_02.DA_Fx_Group_SYinyou_ChuanYue_02" },
		{ "BurstSparksG", "/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_Yinyou_Burst_Sparks_G.DA_Fx_Group_Yinyou_Burst_Sparks_G" },
		{ "BurstSparksB", "/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_Yinyou_Burst_Sparks_B.DA_Fx_Group_Yinyou_Burst_Sparks_B" },
		{ "BurstSparksW", "/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_Yinyou_Burst_Sparks_W.DA_Fx_Group_Yinyou_Burst_Sparks_W" }
	};

	[StaticVariableRuleIgnore]
	private static IReadOnlyList<string> EffectGroupA = new _003C_003Ez__ReadOnlyArray<string>(new string[2]
	{
		RhythmGameHitEffectPath["IconBurstSparks02"],
		RhythmGameHitEffectPath["IconCylind"]
	});

	[StaticVariableRuleIgnore]
	private static IReadOnlyList<string> EffectGroupB = new _003C_003Ez__ReadOnlyArray<string>(new string[2]
	{
		RhythmGameHitEffectPath["IconBurstSparks01"],
		RhythmGameHitEffectPath["IconCylindB"]
	});

	[StaticVariableRuleIgnore]
	private static IReadOnlyList<string> EffectGroupC = new _003C_003Ez__ReadOnlyArray<string>(new string[2]
	{
		RhythmGameHitEffectPath["IconBurstSparks03"],
		RhythmGameHitEffectPath["IconCylindW"]
	});

	[StaticVariableRuleIgnore]
	private static IReadOnlyList<string> EffectGroupLine = new _003C_003Ez__ReadOnlySingleElementList<string>(RhythmGameHitEffectPath["RectangleSparks"]);

	[StaticVariableRuleIgnore]
	private static IReadOnlyList<string> EffectGroupHit = new _003C_003Ez__ReadOnlySingleElementList<string>(RhythmGameHitEffectPath["ChuanYue"]);

	[StaticVariableRuleIgnore]
	public static IReadOnlyDictionary<EKuroRhythmGameNoteType, IReadOnlyList<string>> RhythmGameHitResultEffect = new Dictionary<EKuroRhythmGameNoteType, IReadOnlyList<string>>
	{
		{
			(EKuroRhythmGameNoteType)0,
			Array.Empty<string>()
		},
		{
			(EKuroRhythmGameNoteType)1,
			EffectGroupA
		},
		{
			(EKuroRhythmGameNoteType)2,
			EffectGroupB
		},
		{
			(EKuroRhythmGameNoteType)3,
			EffectGroupC
		},
		{
			(EKuroRhythmGameNoteType)4,
			EffectGroupC
		},
		{
			(EKuroRhythmGameNoteType)5,
			EffectGroupC
		},
		{
			(EKuroRhythmGameNoteType)6,
			EffectGroupC
		},
		{
			(EKuroRhythmGameNoteType)7,
			Array.Empty<string>()
		},
		{
			(EKuroRhythmGameNoteType)8,
			Array.Empty<string>()
		},
		{
			(EKuroRhythmGameNoteType)9,
			EffectGroupLine
		},
		{
			(EKuroRhythmGameNoteType)10,
			EffectGroupLine
		},
		{
			(EKuroRhythmGameNoteType)11,
			EffectGroupHit
		},
		{
			(EKuroRhythmGameNoteType)12,
			Array.Empty<string>()
		},
		{
			(EKuroRhythmGameNoteType)13,
			Array.Empty<string>()
		}
	};

	[StaticVariableRuleIgnore]
	public static IReadOnlyDictionary<EKuroRhythmGameNoteType, string> RhythmGameHitResultExternalEffect = new Dictionary<EKuroRhythmGameNoteType, string>
	{
		{
			(EKuroRhythmGameNoteType)0,
			""
		},
		{
			(EKuroRhythmGameNoteType)1,
			RhythmGameHitEffectPath["BurstSparksG"]
		},
		{
			(EKuroRhythmGameNoteType)2,
			RhythmGameHitEffectPath["BurstSparksB"]
		},
		{
			(EKuroRhythmGameNoteType)3,
			RhythmGameHitEffectPath["BurstSparksW"]
		},
		{
			(EKuroRhythmGameNoteType)4,
			RhythmGameHitEffectPath["BurstSparksW"]
		},
		{
			(EKuroRhythmGameNoteType)5,
			RhythmGameHitEffectPath["BurstSparksW"]
		},
		{
			(EKuroRhythmGameNoteType)6,
			RhythmGameHitEffectPath["BurstSparksW"]
		},
		{
			(EKuroRhythmGameNoteType)7,
			""
		},
		{
			(EKuroRhythmGameNoteType)8,
			""
		},
		{
			(EKuroRhythmGameNoteType)9,
			""
		},
		{
			(EKuroRhythmGameNoteType)10,
			""
		},
		{
			(EKuroRhythmGameNoteType)11,
			""
		},
		{
			(EKuroRhythmGameNoteType)12,
			""
		},
		{
			(EKuroRhythmGameNoteType)13,
			""
		}
	};

	[StaticVariableRuleIgnore]
	public static IReadOnlyList<string> RhythmGameLockIconEffect = new _003C_003Ez__ReadOnlyArray<string>(new string[3] { "/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_Yinyou_Suoding_01.DA_Fx_Group_Yinyou_Suoding_01", "/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_Yinyou_Suoding_02.DA_Fx_Group_Yinyou_Suoding_02", "/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_Yinyou_Suoding_03.DA_Fx_Group_Yinyou_Suoding_03" });

	[StaticVariableRuleIgnore]
	public static IReadOnlyList<string> RhythmGameHighSpeedEffect = new _003C_003Ez__ReadOnlySingleElementList<string>("/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_Yinyou_LineScreen.DA_Fx_Group_Yinyou_LineScreen");

	[StaticVariableRuleIgnore]
	public static IReadOnlyList<string> RhythmGameFeverEffect = new _003C_003Ez__ReadOnlyArray<string>(new string[2] { "/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_Yinyou_Screen.DA_Fx_Group_Yinyou_Screen", "/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_SpeedLine.DA_Fx_Group_SpeedLine" });

	public const string RHYTHM_GAME_START_EFFECT = "/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_Start.DA_Fx_Group_Start";

	public const string RHYTHM_GAME_SPARKS_LINE_EFFECT = "/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_SparkLine.DA_Fx_Group_SparkLine";

	public const string RHYTHM_GAME_FIREWORKS_EFFECT = "/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_Sparks.DA_Fx_Group_Sparks";

	public const string RHYTHM_GAME_START_TRAIL_EFFECT = "/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_StartTrail.DA_Fx_Group_StartTrail";

	public const string RHYTHM_GAME_HIT_EVENT_NAME = "play_ui_rhythmship_gamenote_normal";

	public const string RHYTHM_GAME_LINE_EVENT_NAME = "play_ui_rhythmship_gamenote_line";

	public const string RHYTHM_GAME_LINE_HOLD_EVENT_NAME = "play_ui_rhythmship_gamenote_line_loop";

	public const string RHYTHM_GAME_LINE_HIT_EVENT_NAME = "play_ui_rhythmship_gamenote_air";

	public const string RHYTHM_GAME_FLICK_EVENT_NAME = "play_ui_rhythmship_gamenote_spin";

	public const string RHYTHM_GAME_FEVER_LOOP_EVENT_NAME = "play_ui_rhythmship_gamefever_start_loop";

	public const string RHYTHM_GAME_FEVER_END_EVENT_NAME = "play_ui_rhythmship_gamefever_end";

	public const string RHYTHM_GAME_SPEED_UP_EVENT_NAME = "play_ui_rhythmship_gamespeedlevel_up";

	public const string RHYTHM_GAME_SPEED_DOWN_EVENT_NAME = "play_ui_rhythmship_gamespeedlevel_down";

	public const string RHYTHM_GAME_FIREWORKS_EVENT_NAME = "play_ui_rhythmship_gamefirework";

	public const string RHYTHM_GAME_END_TIP_SSS_EVENT_NAME = "play_ui_rhythmship_success_sss";

	public const string RHYTHM_GAME_END_TIP_NORMAL_EVENT_NAME = "play_ui_rhythmship_success_normal";

	public const string RHYTHM_GAME_START_EVENT_NAME = "play_ui_rhythmship_gameship_start";
}
