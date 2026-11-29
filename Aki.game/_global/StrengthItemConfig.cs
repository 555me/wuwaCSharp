using System;

public class StrengthItemConfig
{
	public int Group;

	public int Priority;

	public Type ItemClass;

	public bool DestroyWhenLowPriority;

	public StrengthItemConfig(int group, int priority, Type itemClass, bool destroyWhenLowPriority)
	{
		Group = group;
		Priority = priority;
		ItemClass = itemClass;
		DestroyWhenLowPriority = destroyWhenLowPriority;
	}
}
