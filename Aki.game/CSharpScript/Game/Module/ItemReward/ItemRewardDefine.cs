using System;

namespace CSharpScript.Game.Module.ItemReward;

public class ItemRewardDefine : IStaticVariableResetter
{
	public const int ITEM_EXCHANGE_RESON = 13000;

	public const int BLACK_STONE_RESON = 15008;

	public const int COMPLETE_GAME_RESON = 15009;

	public const int INSTANCE_EXCHANGE_RESON = 150010;

	public const int BLACK_STONE_CONFIG = 3006;

	public const int QUEST_SPECIAL_REWARD = 6003;

	public const int EXPLORE_LEVEL_RESON = 20200;

	public const int ACHIEVEMENT_RESON = 19100;

	public const int ACHIEVEMENT_GROUP_REWARD_REASON = 19101;

	public const int ACHIEVEMENT_MULTI_REASON = 19102;

	public const int FISHING_ITEM_AUTO_CONVERT = 27002;

	public const int ROGUE_INST_FIRST_REWARD_CONFIG = 3010;

	public const int ROGUE_INST_FIRST_REWARD = 19707;

	public const int LORD_GYM_RESULT = 3011;

	public const int MOWING_RESULT = 3013;

	public const int MOWING_ERROR_RESULT = 3012;

	public const int ROLE_TRIAL_ERROR_RESULT = 3014;

	public const int BOSS_RUSH_SUCCESS = 3016;

	public const int BOSS_RUSH_FAIL = 3015;

	public const int TRACK_MOON_PHASE_REWARD = 25001;

	public const int FARM_GOLD_FAIL = 3021;

	public const int FARM_GOLD_SUCCESS = 3022;

	public const int ROLE_SKIN_TRIAL_ERROR_RESULT = 3023;

	public const int SHIP_TOWER_SUCCESS = 3016;

	public const int SOLAR_SPEED_SUCCESS = 3024;

	public const int BABEL_TOWER_SUCCESS = 3025;

	public const int BABEL_TOWER_FAIL = 3026;

	public const int ABYSS_FAIL = 3027;

	public const int ABYSS_SUCCESS = 3028;

	public const int ROGUELIKE_BOSS_CHALLENGE_INSTANCE_SUCCESS = 3032;

	public const int BATTLE_PASS_REWARD_REASON = 18500;

	public const int BATTLE_PASS_REWARD_REASON1 = 18504;

	public const int BATTLE_PASS_REWARD_REASON2 = 18505;

	public const int DAILY_ACTIVITY_REWARD_REASON = 19600;

	public const int REGRESS_BP_REASON = 48007;

	public const int REGRESS_BP_PAY_ITEM_ID = 50021;

	public const int PAY_REASON = 8001;

	public const int CONSOLE_EXTRA_PAY_GIFT_PREVIEW_DURATION_SEC = 2592000;

	public const int PHANTOM_ARENA_BATTLE_RESULT = 49011;

	public const int PHANTOM_ARENA_BATTLE_FIRST = 49012;

	public const int INFR_ROAD_NETWORK_SHOP_REASON = 50600;

	public const int NEW_PLAYER_SUPPORT_REWARD_REASON = 51201;

	public const int ENCIRCLE_REWARD_REASON = 52401;

	public const int MOTOR_FIGHT_FIRST_CLEAR = 51705;

	public const int FLAG_CHALLENGE_STRONGHOLD_REWARD = 52803;

	public const int TETRIS_REWARD_REASON = 53101;

	public const int VILLAGE_INFRA_TREE_BUILD = 53512;

	public const int SHERIFF_REWARD_REASON = 54801;

	public const int SHERIFF_CRIMINAL_REASON = 54802;

	public const int DART_LEVEL_REWARD_REASON = 59001;

	private static int[]? _fillRoleDevelopStateTagReasonIdList;

	private static int[]? _blockReasonIdList;

	private static int[]? _blockObtainReasonIdList;

	public const int DEFAULT_REWARD_UI = 50000;

	public static int[] FillRoleDevelopStateTagReasonIdList => _fillRoleDevelopStateTagReasonIdList;

	public static int[] BlockReasonIdList => _blockReasonIdList;

	public static int[] BlockObtainReasonIdList => _blockObtainReasonIdList;

	static ItemRewardDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_fillRoleDevelopStateTagReasonIdList = new int[3] { 15008, 15009, 150010 };
		_blockReasonIdList = new int[8] { 25001, 49011, 49012, 19102, 19100, 19101, 51201, 52803 };
		_blockObtainReasonIdList = new int[8] { 50600, 51201, 51705, 52803, 53512, 54801, 54802, 59001 };
	}

	public static void ResetStaticDefaultValue()
	{
		_fillRoleDevelopStateTagReasonIdList = null;
		_blockReasonIdList = null;
		_blockObtainReasonIdList = null;
	}
}
