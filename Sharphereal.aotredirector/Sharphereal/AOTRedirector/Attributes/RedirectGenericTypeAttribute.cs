using System;

namespace Sharphereal.AOTRedirector.Attributes;

[AttributeUsage(AttributeTargets.Class)]
public class RedirectGenericTypeAttribute(Type sourceGenericDefinitionType) : Attribute
{
	public Type sourceGenericDefinitionType = sourceGenericDefinitionType;
}
