namespace CSharpScript.Game.Module.PhantomArena.Battle;

public static class PhantomArenaBattleDefine
{
	[StaticVariableRuleIgnore]
	public static readonly int[] functionAreaTypeList = new int[7] { 0, 0, 0, 0, 0, 0, 1 };

	public const int CHECK_ATTACH_DISTANCE = 200;

	public const int DISTANCE_MAX = 99999;

	public const int HANDCARD_LIMIT = 6;

	public const int HAND_PHANTOMARENA_INDEX = -1;

	public const int INVALID_CARD_ID = -1;

	public const int UNVALID_FIGHT_ID = -1;

	public const int UNVALID_DURABILITY = -1;

	public const int LIMIT_BATTLE_CARD_NUM = 4;

	public const int COST_ONE = 1;

	public const int COST_THREE = 3;

	public const int AI_SENSE_ID = 80017;

	public const string AI_HATE_ID = "80017";

	public const int HIDETIPS_BY_FUNCTIONALDRAG_DISTANCE = 100;

	public const int PLAY_STARTTIME_CARD_TWEEN_DELAY = 30;

	public const float PLAY_TWEEN_DURATION = 0.5f;

	public const float PLAY_RESET_POS_TWEEN_DURATION = 0.2f;

	public const float PLAY_CHANGE_CARD_TWEEN_DURATION = 0.2f;

	public const float PLAY_MOVE_DURATION = 0.2f;

	public const float ACCUMULATE_TWEEN_TIME = 0.3f;

	public const float DAMAGE_TWEEN_TIME = 0.4f;

	public const float DAMAGE_COUNT_TWEEN_TIME = 0.2f;

	public const float NPC_DISSOLVE_VALUE = 0.55f;

	public const float NPC_DISSOLVE_TWEEN_TIME = 0.5f;

	public const string ENTITY_COMPONENT_DISABLE_KEY = "PhantomArenaBattle";

	public const string HIT_AUDIO = "play_ui_phantomarena_missile_shot_cardskill";

	public const string DAMAGE_AUDIO = "play_ui_phantomarena_missile_shot_settlement";
}
