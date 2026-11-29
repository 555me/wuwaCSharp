using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;

public interface IPatrolParams
{
	bool? DebugMode { get; set; }

	bool? ReturnFalseWhenNavigationFailed { get; set; }

	EPatrolStartMode? StartMode { get; set; }

	List<double>? RandomDistanceRange { get; set; }

	bool? IsFollowStrictly { get; set; }

	int? StartPointIndex { get; set; }

	int? EndPointIndex { get; set; }

	bool? NoRequestServer { get; set; }

	bool? NoSyncPoint { get; set; }

	float? TurnSpeed { get; set; }

	Action<int>? OnArrivePointHandle { get; set; }

	Action<IList<ActionInfo>>? OnTriggerActionsHandle { get; set; }

	Action<ELevelEventState>? OnPatrolEndHandle { get; set; }

	Action? OnResetLocationCallback { get; set; }
}
