using System;

namespace UnrealEngine.Service;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface)]
public class UnrealObjectPathAttribute(string Path) : Attribute
{
	public string Path = Path;
}
