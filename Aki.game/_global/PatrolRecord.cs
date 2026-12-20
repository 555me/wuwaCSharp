using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;

public class PatrolRecord
{
	public bool IsActive;

	public EPatrolState PatrolState;

	public int LastPointIndex = -1;

	public Action<int>? OnArrivePointHandle;

	public Action<IList<ActionInfo>>? OnTriggerActionsHandle;

	public Action<ELevelEventState>? OnPatrolEndHandle;

	public Action? OnResetLocationCallback;

	public EPatrolStartMode StartMode { get; }

	public PatrolRecord(IPatrolParams config)
	{
		OnArrivePointHandle = config.OnArrivePointHandle;
		OnTriggerActionsHandle = config.OnTriggerActionsHandle;
		OnPatrolEndHandle = config.OnPatrolEndHandle;
		OnResetLocationCallback = config.OnResetLocationCallback;
		StartMode = config.StartMode.GetValueOrDefault();
	}
}
