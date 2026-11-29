using System;

namespace CSharpScript.Core.Framework;

[AttributeUsage(AttributeTargets.Method, Inherited = false)]
public sealed class OverrideFunctionAttribute : Attribute
{
	public OverrideFunctionAttribute()
	{
	}

	public OverrideFunctionAttribute(string propertyName)
	{
	}
}
