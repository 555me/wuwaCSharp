using System;

namespace CSharpScript.Core.Framework;

[AttributeUsage(AttributeTargets.Class)]
public class TickControllerAttribute : Attribute
{
	public int Priority { get; private set; }

	public TickControllerAttribute(int priority = 0)
	{
		Priority = priority;
	}
}
