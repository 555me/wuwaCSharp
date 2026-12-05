using System;
using UnrealEngine;

public class Ticker
{
	public int Count;

	public float CoolDown;

	public bool Pause;

	public readonly Stat? StatObj;

	public readonly int Id;

	public readonly Action<float> Handle;

	public readonly ETickingGroup Group;

	public readonly int Priority;

	public readonly string Name;

	public int TickIntervalMs;

	public bool TickEvenPaused;

	public bool IgnoreSelfCenterMode;

	public bool PendingRemove;

	public Ticker(int id, Action<float> handle, ETickingGroup group, int priority, string name, int tickIntervalMs = 0, bool tickEvenPaused = false, bool ignoreSelfCenterMode = false)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Id = id;
		Handle = handle;
		Group = group;
		Priority = priority;
		Name = name;
		TickIntervalMs = tickIntervalMs;
		TickEvenPaused = tickEvenPaused;
		IgnoreSelfCenterMode = ignoreSelfCenterMode;
		StatObj = Stat.CreateNoFlameGraph("In TickSystem." + Name);
	}
}
