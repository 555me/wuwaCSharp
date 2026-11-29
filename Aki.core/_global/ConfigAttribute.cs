using System;

[AttributeUsage(AttributeTargets.Class)]
public class ConfigAttribute : Attribute
{
	public int Priority { get; private set; }

	public ConfigAttribute(int priority = 0)
	{
		Priority = priority;
	}
}
