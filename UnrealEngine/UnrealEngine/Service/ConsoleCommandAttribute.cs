using System;

namespace UnrealEngine.Service;

[AttributeUsage(AttributeTargets.Method, Inherited = false)]
public class ConsoleCommandAttribute : Attribute
{
	public ConsoleCommandAttribute(string Name, string Help, EConsoleVariableFlags Flags = EConsoleVariableFlags.ECVF_Default)
	{
	}
}
