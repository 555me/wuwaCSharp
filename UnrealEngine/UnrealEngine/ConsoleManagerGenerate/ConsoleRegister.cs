using System.Runtime.CompilerServices;
using UnrealEngine.Service;

namespace UnrealEngine.ConsoleManagerGenerate;

public static class ConsoleRegister
{
	[ModuleInitializer]
	public static void RegisterAll()
	{
		IConsoleManager.RegisterConsoleVariable("cs.IsValidFast", DefaultValue: true, "Enable Fast IsValid");
	}
}
