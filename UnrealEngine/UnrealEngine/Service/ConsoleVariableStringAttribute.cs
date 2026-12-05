using System;

namespace UnrealEngine.Service;

[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
public class ConsoleVariableStringAttribute : Attribute
{
	public ConsoleVariableStringAttribute(string Name, string DefaultValue, string Help, EConsoleVariableFlags Flags = EConsoleVariableFlags.ECVF_Default)
	{
	}
}
