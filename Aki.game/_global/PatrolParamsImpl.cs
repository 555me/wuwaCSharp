using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;

public class PatrolParamsImpl : IPatrolParams
{
	public bool? DebugMode { get; set; }

	public bool? ReturnFalseWhenNavigationFailed { get; set; }

	public EPatrolStartMode? StartMode { get; set; }

	public List<double>? RandomDistanceRange { get; set; }

	public bool? IsFollowStrictly { get; set; }

	public int? StartPointIndex { get; set; }

	public int? EndPointIndex { get; set; }

	public bool? NoRequestServer { get; set; }

	public bool? NoSyncPoint { get; set; }

	public float? TurnSpeed { get; set; }

	public Action<int>? OnArrivePointHandle { get; set; }

	public Action<IList<ActionInfo>>? OnTriggerActionsHandle { get; set; }

	public Action<ELevelEventState>? OnPatrolEndHandle { get; set; }

	public Action? OnResetLocationCallback { get; set; }
}
