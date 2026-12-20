using System.Runtime.CompilerServices;
using UnrealEngine.Service;

namespace Aki.Game.ConsoleManagerGenerate;

public static class ConsoleRegister
{
	[ModuleInitializer]
	public static void RegisterAll()
	{
		IConsoleManager.RegisterConsoleVariable("cs.formation3d.meshstream.timeout", -1, "3D编队 AllMips 显示等待上限(ms)：负数不限，0立即显示，正数至少20ms；目标 Mip 请求不使用此超时", (EConsoleVariableFlags)0);
	}
}
