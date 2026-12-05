using System;

namespace Sharphereal.AOTRedirector.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Event)]
public class DontRedirectAttribute : Attribute
{
}
