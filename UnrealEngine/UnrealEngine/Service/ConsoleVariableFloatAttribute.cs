using System;

namespace UnrealEngine.Service;

[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
public class ConsoleVariableFloatAttribute : Attribute
{
	public ConsoleVariableFloatAttribute(string Name, float DefaultValue, string Help, EConsoleVariableFlags Flags = EConsoleVariableFlags.ECVF_Default)
	{
	}
}
