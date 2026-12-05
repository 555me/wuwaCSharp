public static class FreeFollowingUtilsDefine
{
	public const double FORWARD_OFFSET_SMOOTHING_TIME_SECONDS = 0.25;

	public const double LEADER_SPEED_SMOOTHING_TIME_SECONDS = 0.2;

	public const double LEADER_ACCELERATION_SMOOTHING_TIME_SECONDS = 0.12;

	public const double ACCELERATION_PREDICTION_TIME_SECONDS = 0.18;

	public const double MAX_LEADER_ACCELERATION_CMPS2 = 1200.0;

	public const double REFERENCE_DIRECTION_SPEED_DEG_PER_SECOND = 180.0;

	public const double REFERENCE_DIRECTION_DEAD_ZONE_DEGREES = 3.0;

	public const double REFERENCE_DIRECTION_SNAP_ANGLE_DEGREES = 135.0;

	public const double MOVEMENT_DIRECTION_MIN_SPEED_CMPS = 30.0;

	public const double REVERSAL_TEASING_WINDOW_SECONDS = 1.5;

	public const double REVERSAL_DETECT_DOT = -0.7071067811865476;

	public const double REVERSAL_DETECT_MIN_SPEED_CMPS = 60.0;

	public const double LOCAL_MOVEMENT_EXIT_RATE = 0.7;

	public const double LOCAL_MOVEMENT_EXIT_CONFIRM_SECONDS = 0.2;

	public const double HOLD_RADIUS_TOLERANCE = 1.0;

	public const double WALK_ARRIVAL_HOLD_SECONDS = 0.3;

	public const double WALK_BEHIND_TARGET_ENTER_ANGLE = 100.0;

	public const double WALK_BEHIND_TARGET_RESET_ANGLE = 80.0;

	public const double REJOIN_MIN_DURATION_SECONDS = 0.3;

	public const double RECOVER_DURATION_SECONDS = 0.4;

	public const double WALK_SIDE_SWITCH_MIN_ANGLE_DEGREES = 3.0;

	public const double HIGH_SPEED_SIDE_SWITCH_MIN_ANGLE_DEGREES = 15.0;

	public const double WALK_SIDE_SWITCH_MIN_RATE = 0.052335956242943835;

	public const double HIGH_SPEED_SIDE_SWITCH_MIN_RATE = 0.25881904510252074;

	[StaticVariableRuleIgnore]
	public static readonly string[] FreeFollowingStateNames = new string[4] { "Stable", "FormationFollow", "Rejoin", "Recover" };

	[StaticVariableRuleIgnore]
	public static readonly double[] FreeFollowingCandidateAngles = new double[5] { 0.0, -30.0, 30.0, -60.0, 60.0 };
}
