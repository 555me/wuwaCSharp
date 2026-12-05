using System;

namespace CSharpScript.Core.Utils.StaticVariableReset;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
public class StaticVariablePriorityAttribute(int priority = 0) : Attribute
{
	public int Priority { get; private set; } = priority;
}
