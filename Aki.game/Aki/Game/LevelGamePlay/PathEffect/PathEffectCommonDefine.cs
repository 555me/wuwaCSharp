using UnrealEngine;

namespace Aki.Game.LevelGamePlay.PathEffect;

public static class PathEffectCommonDefine
{
	public enum EPathEffectTrackerState
	{
		Following,
		Suspended,
		Chasing,
		Returning
	}

	public enum EJellyfishReturnPhase
	{
		Idle,
		Loading,
		WaitStart,
		Walking
	}

	public const int PATH_POINT_NUM_PADDING = 2;

	public const int MIN_RECORD_DIST = 10;

	public const int DEFAULT_CHASE_DURATION = 1500;

	public const int MIN_CHASE_DURATION = 100;

	public const int RETURN_DURATION = 500;

	public const int DISCONNECT_PROMPT_COOLDOWN = 2000;

	public const double PATH_ARRIVAL_TOLERANCE = 0.01;

	public const int TRAIL_SAMPLE_COUNT = 100;

	[StaticVariableRuleIgnore]
	public static readonly FName TrailPointsParamName = FNameUtil.GetDynamicFName("TrailPoints").Value;

	public const double TRAIL_SYNC_TOLERANCE_SQ = 1.0;

	public const double TRAIL_ANCHOR_RELOCATE_DIST_SQ = 22500.0;

	public const double CATMULL_ROM_MIN_KNOT_INTERVAL = 0.0001;

	public const int INVALID_MATERIAL_HANDLE = -1;

	public const string PATH_EFFECT_DEBUG_KEY = "PathEffect";

	public const int DEBUG_DRAW_DURATION = 0;

	public const int DEBUG_DRAW_LINE_THICKNESS = 3;

	public const int DEBUG_DRAW_POINT_SIZE = 10;

	public const int DEBUG_DRAW_CIRCLE_SEGMENTS = 32;

	public const int DEBUG_DRAW_TEXT_Z_OFFSET = 50;

	[StaticVariableRuleIgnore]
	public static readonly FLinearColor DebugColorFollowing = new FLinearColor(0f, 1f, 0f, 1f);

	[StaticVariableRuleIgnore]
	public static readonly FLinearColor DebugColorSuspended = new FLinearColor(1f, 0.5f, 0f, 1f);

	[StaticVariableRuleIgnore]
	public static readonly FLinearColor DebugColorChasing = new FLinearColor(1f, 1f, 0f, 1f);

	[StaticVariableRuleIgnore]
	public static readonly FLinearColor DebugColorPending = new FLinearColor(0.6f, 0.6f, 0.6f, 1f);

	[StaticVariableRuleIgnore]
	public static readonly FLinearColor DebugColorChaseHead = new FLinearColor(1f, 0f, 1f, 1f);

	[StaticVariableRuleIgnore]
	public static readonly FLinearColor DebugColorResumeAnchor = new FLinearColor(0f, 1f, 1f, 1f);

	[StaticVariableRuleIgnore]
	public static readonly FLinearColor DebugColorHead = new FLinearColor(1f, 0f, 0f, 1f);

	public const int MIN_ARRIVE_RADIUS_SQ = 100;

	public const string TASK_LOAD_TYPE = "LoadLevelConfigDaType";

	public const string TASK_LOAD_ASSET = "LoadLevelConfigDaAsset";

	public const int JELLYFISH_ARRIVE_CHECK_INTERVAL = 100;

	static PathEffectCommonDefine()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
	}
}
