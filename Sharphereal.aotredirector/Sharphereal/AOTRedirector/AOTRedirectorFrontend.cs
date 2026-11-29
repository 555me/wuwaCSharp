using System;
using System.Collections.Generic;
using System.Reflection;
using Sharphereal.AOTRedirector.Attributes;

namespace Sharphereal.AOTRedirector;

public static class AOTRedirectorFrontend
{
	private static Dictionary<string, Backend> backends = new Dictionary<string, Backend>();

	public static void AddRedirectAssembly(Assembly redirectAssembly, Assembly originalAssembly)
	{
		Backend backend = GetBackend(originalAssembly.GetName().Name);
		backend.patchSwitch = true;
		Type[] types = redirectAssembly.GetTypes();
		foreach (Type type in types)
		{
			if (type.GetCustomAttribute(typeof(RedirectGenericTypeAttribute)) is RedirectGenericTypeAttribute redirectGenericTypeAttribute)
			{
				backend.SetRedirectGenericType(redirectGenericTypeAttribute.sourceGenericDefinitionType, type);
			}
			MethodInfo[] methods = type.GetMethods();
			foreach (MethodInfo methodInfo in methods)
			{
				RedirectMethod(type, methodInfo, backend);
			}
		}
	}

	private static void RedirectMethod(Type type, MethodInfo methodInfo, Backend backend)
	{
		if (methodInfo.GetCustomAttribute(typeof(RedirectAttribute)) is RedirectAttribute { RRID: var rRID } redirectAttribute)
		{
			if (rRID == 0)
			{
				throw new Exception($"Invalid method: {type.FullName}.{methodInfo.Name}, RRID: {rRID}");
			}
			if (!redirectAttribute.DelegateType.ContainsGenericParameters)
			{
				Delegate obj = methodInfo.CreateDelegate(redirectAttribute.DelegateType);
				backend.SetRedirectDelegate(rRID, obj);
			}
			else if (!type.ContainsGenericParameters)
			{
				backend.SetRedirectGenericMethodInfo(rRID, methodInfo);
			}
			backend.SetMethodRedirect(rRID);
		}
	}

	public static Backend CreateBackend(string assemblyName)
	{
		Console.WriteLine(assemblyName + " is Creating backend!!!");
		Backend backend = new Backend(assemblyName);
		backends.Add(assemblyName, backend);
		return backend;
	}

	private static Backend GetBackend(string assemblyName)
	{
		Console.WriteLine(assemblyName + " is Searching backend!!!");
		return backends[assemblyName];
	}
}
