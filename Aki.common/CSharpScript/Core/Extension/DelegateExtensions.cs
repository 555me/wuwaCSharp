using System;
using System.Linq;
using System.Reflection;

namespace CSharpScript.Core.Extension;

public static class DelegateExtensions
{
	public static string GetDelegateInfo(this Delegate delegateObj)
	{
		MethodInfo method = delegateObj.Method;
		ParameterInfo[] parameters = method.GetParameters();
		return $"{method.DeclaringType?.FullName ?? "Unknown"}.{method.Name}({string.Join(", ", parameters.Select((ParameterInfo p) => p.ParameterType.Name + " " + p.Name))})";
	}
}
