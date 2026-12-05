using System;

namespace CSharpScript.Core.Common;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
public class GeneratePropertyAccessMethodAttribute : Attribute
{
	public GeneratePropertyAccessMethodAttribute(bool generateIter = false, bool generateSet = true, string? uniformType = null)
	{
	}
}
