using System;
using System.Diagnostics;

namespace UnrealEngine.Service;

[Conditional("COMPILE_TIME_ONLY")]
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property, AllowMultiple = true)]
public class FNameAttribute : Attribute
{
	public FNameAttribute(params string[] inNames)
	{
	}

	public FNameAttribute(FNameType type, params string[] inNames)
	{
	}
}
