using System;

public class TaskInterruptOptions
{
	public readonly ETaskPriority Priority;

	public readonly bool Interruptible;

	public readonly Action? OnInterrupt;

	public TaskInterruptOptions(ETaskPriority priority = ETaskPriority.Normal, bool interruptible = false, Action? onInterrupt = null)
	{
		Priority = priority;
		Interruptible = interruptible;
		OnInterrupt = onInterrupt;
	}
}
