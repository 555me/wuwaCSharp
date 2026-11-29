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

	public const int PathPointNumPadding = 2;

	public const int MinRecordDist = 10;

	public const int DefaultChaseDuration = 1500;

	public const int MinChaseDuration = 100;

	public const int ReturnDuration = 500;

	public const int DisconnectPromptCooldown = 2000;

	public const double PathArrivalTolerance = 0.01;

	public const string PathEffectDebugKey = "PathEffect";

	public const int DebugDrawDuration = 0;

	public const int DebugDrawLineThickness = 3;

	public const int DebugDrawPointSize = 10;

	public const int DebugDrawCircleSegments = 32;

	public const int DebugDrawTextZOffset = 50;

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

	public const int MinArriveRadiusSq = 100;

	public const string TaskLoadType = "LoadLevelConfigDaType";

	public const string TaskLoadAsset = "LoadLevelConfigDaAsset";

	public const int JellyfishArriveCheckInterval = 100;

	static PathEffectCommonDefine()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
	}
}
