using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;

namespace UnrealEngine.Utils;

internal static class ModuleInitializer
{
	[Obfuscation]
	internal static void Initialize()
	{
		IEnumerable<Assembly> enumerable = AssemblyLoadContext.GetLoadContext(Assembly.GetExecutingAssembly())?.Assemblies;
		if (enumerable == null)
		{
			return;
		}
		foreach (Assembly item in enumerable)
		{
			Module manifestModule = item.ManifestModule;
			RuntimeHelpers.RunModuleConstructor(manifestModule.ModuleHandle);
			UnrealLogger.Info($"Assembly mvid {manifestModule} {manifestModule.ModuleVersionId}");
		}
	}
}
