using System;

internal class ActionQueueEntry
{
	public EPerformMode Mode;

	public EPerformAction ActionType;

	public IActionParamMap Param;

	public Action<int>? OnBeforeExecute;

	public Action<int>? OnAfterExecute;

	public bool Persistent;

	public EPerformGroup Group;

	public int LoadId;

	public bool Loaded;
}
