using System.Runtime.CompilerServices;
using UnrealEngine.Service;

namespace Aki.Common.ConsoleManagerGenerate;

public static class ConsoleRegister
{
	[ModuleInitializer]
	public static void RegisterAll()
	{
		IConsoleManager.RegisterConsoleVariable("cs.JitProfile.Disable", false, "Disable JitProfile", (EConsoleVariableFlags)0);
		IConsoleManager.RegisterConsoleVariable("cs.JitProfile.FrameSplit", true, "Enable JitProfile frameSplit mode, if true, async will disable", (EConsoleVariableFlags)0);
		IConsoleManager.RegisterConsoleVariable("cs.JitProfile.FrameSplitBatch", 100, "JitProfile frameSplit batch job count", (EConsoleVariableFlags)0);
	}
}
