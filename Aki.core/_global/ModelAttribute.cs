using System;

[AttributeUsage(AttributeTargets.Class)]
public class ModelAttribute : Attribute
{
	public int Priority { get; private set; }

	public ModelAttribute(int priority = 0)
	{
		Priority = priority;
	}
}
