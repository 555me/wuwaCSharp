using System.Runtime.CompilerServices;
using UnrealEngine.Service;

namespace Aki.Core.ConsoleManagerGenerate;

public static class ConsoleRegister
{
	[ModuleInitializer]
	public static void RegisterAll()
	{
		IConsoleManager.RegisterConsoleVariable("cs.GameBudget.UseOnceBuckets", true, "启动时选择三桶 Once，下次启动生效", (EConsoleVariableFlags)0);
	}
}
