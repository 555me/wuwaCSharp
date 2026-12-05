using System;

namespace UnrealEngine.Service;

[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
public class ConsoleVariableBoolAttribute : Attribute
{
	public ConsoleVariableBoolAttribute(string Name, bool DefaultValue, string Help, EConsoleVariableFlags Flags = EConsoleVariableFlags.ECVF_Default)
	{
	}
}
