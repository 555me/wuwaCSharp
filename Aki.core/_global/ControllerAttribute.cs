using System;

[AttributeUsage(AttributeTargets.Class)]
public class ControllerAttribute : Attribute
{
	public int Priority { get; private set; }

	public ControllerAttribute(int priority = 0)
	{
		Priority = priority;
	}
}
