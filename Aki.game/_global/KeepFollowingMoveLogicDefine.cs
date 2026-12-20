public static class KeepFollowingMoveLogicDefine
{
	public const int DEBUG_RADIUS = 20;

	public const int DEBUG_SEGMENTS = 10;

	public const int DETECT_HEIGHT = 2;

	public const string PROFILE_KEY = "KeepFollowing";

	public const int CHECK_DIRECTION_ANGLE = 40;

	[StaticVariableRuleIgnore]
	public static readonly int[] checkDirectionList = new int[6] { 0, 1, 2, 3, 4, -1 };

	[StaticVariableRuleIgnore]
	public static readonly int[] checkDistanceList = new int[5] { 0, 100, 200, 300, 400 };

	public const float FALLBACK_TELEPORT_RADIUS_MARGIN = 200f;

	public const int MIN_ANGLE = 5;

	public const float STAND_TOLERANCE_RATE = 0.4f;

	public const int COMPENSATE_TOLERANCE_DISTANCE = 5;

	public const int ANGLE_DIRECTION_TOLERANCE = 45;

	public const float DECELERATION_SPEED_RATE = -5f;

	public const int ROTATION_STOP_DELAY_STAND = 200;

	public const float MIN_MOVE_SPEED_RATE = 0.3f;

	public const int FREE_FOLLOWING_TARGET_RESOLVE_INTERVAL = 150;

	public const int FREE_FOLLOWING_TARGET_MIN_RESOLVE_INTERVAL = 100;

	public const int FREE_FOLLOWING_TARGET_WAIT_RETRY_INTERVAL = 500;

	public const int FREE_FOLLOWING_TARGET_REFRESH_DISTANCE = 100;

	public const int FREE_FOLLOWING_NAV_PATH_MIN_CHECK_DISTANCE = 100;

	public const int FREE_FOLLOWING_NAV_MOVE_POINT_REFRESH_DISTANCE = 50;

	public const int FREE_FOLLOWING_NAV_SAFE_LOCATION_REACHED_DISTANCE = 1;

	public const int MODEL_BUFFER_TIME = 100;

	public const int STAND_CHECK_TIME = 800;

	public const int STAND_ROTATION_INTERVAL = 2000;

	public const int SECOND_TO_MILLISECOND = 1000;

	public const float HEIGHT_LIMIT = 800f;

	public const int END_DISTANCE = 80;

	public const int FIND_FLOOR_OFFSET = 3;
}
