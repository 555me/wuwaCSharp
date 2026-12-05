using System;

namespace UnrealEngine.Service;

[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
public class ConsoleVariableIntAttribute : Attribute
{
	public ConsoleVariableIntAttribute(string Name, int DefaultValue, string Help, EConsoleVariableFlags Flags = EConsoleVariableFlags.ECVF_Default)
	{
	}
}
