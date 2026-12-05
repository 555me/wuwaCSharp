public class RacingBetsDefine
{
	public const int RACING_BETS_MAP_POINT_COUNT = 24;

	public const int RACING_BETS_DICE_ANIM_COUNT = 10;

	public const float RACING_BETS_DANGO_BROADCAST_MOVE_SPEED = 0.2f;

	public const int RACING_BETS_DANGO_BROADCAST_INTERVAL = 5000;

	public const int RACING_BETS_DANGO_ORDER_INTERVAL = 1000;

	public const float RACING_BETS_FREE_CAMERA_TO_DICE_CAMERA_TIME = 1f;

	public const float RACING_BETS_DICE_CAMERA_TO_FREE_CAMERA_TIME = 1f;

	public const int RACING_BETS_DANGO_RANK_ITEM_OFFSET_INTERVAL = 20;

	public const int RACING_BETS_DANGO_RANK_ITEM_LERP_INTERVAL = 1000;

	public const int RACING_BETS_BULLET_SCREEN_MIN_ALPHA = 10;

	public const int RACING_BETS_BULLET_SCREEN_MAX_ALPHA = 100;

	public const int RACING_BETS_FOUR_DANGO = 4;

	public const int RACING_BETS_SIX_DANGO = 6;

	public const string CAMERA_DANGO_PREVIEW_SIX_PLAYER = "Camera_DangoPreview_6Player";

	public const string CAMERA_DANGO_PREVIEW_FOUR_PLAYER = "Camera_DangoPreview_4Player";

	public const string CAMERA_DANGO_PREVIEW_ONE_PLAYER = "Camera_DangoFocus_RaceEnd";

	public const string CAMERA_DANGO_PREVIEW_START = "Camera_DangoPreview_Start";

	public const string DANGO_PREVIEW_POINT_CASE_ONE_PLAYER = "DangoChampionCase";

	public const string DANGO_GLOBAL_CONFIG_PATH = "/Game/Aki/Character/NPC/Tuanzi/CommonConfig/DangoGlobalConfig.DangoGlobalConfig";

	public const string MPC_DICE_DATE_PATH = "/Game/Aki/Render/Data/MPC_DiceDate.MPC_DiceDate";

	public const string RACING_BETS_AUDIO_STATE_GROUP = "dungeon_2_3_race_music";

	public const string AUDIO_EVENT_BLACK_HOLE_SINK = "play_ui_fx_spl_rsnt_blackhole_sink";

	private const float RACING_BETS_OFFSET_ZERO = 108f;

	private const float RACING_BETS_OFFSET_ONE = 111.5f;

	private const float RACING_BETS_OFFSET_TWO = 113.8f;

	private const float RACING_BETS_OFFSET_THREE = 119.8f;

	private const float RACING_BETS_OFFSET_FOUR = 120.1f;

	private const float RACING_BETS_OFFSET_FIVE = 117.9f;

	[StaticVariableRuleIgnore]
	public static readonly float[] RacingBetsDangoOddsOffsetList = new float[6] { 108f, 111.5f, 113.8f, 119.8f, 120.1f, 117.9f };

	[StaticVariableRuleIgnore]
	public static readonly int[] RacingBetsDiceIndexList = new int[6] { 1, 2, 4, 5, 6, 7 };
}
