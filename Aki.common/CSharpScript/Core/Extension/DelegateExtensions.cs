using System;
using System.Reflection;

namespace CSharpScript.Core.Extension;

public static class DelegateExtensions
{
	public static string GetDelegateInfo(this Delegate delegateObj)
	{
		MethodInfo method = delegateObj.Method;
		ParameterInfo[] parameters = method.GetParameters();
		return $"{method.DeclaringType?.FullName ?? "Unknown"}.{method.Name}({string.Join(", ", NoLinq.Select(parameters, (ParameterInfo p) => p.ParameterType.Name + " " + p.Name))})";
	}
}
