using System;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public class StaticVariableRuleIgnoreAttribute : Attribute
{
}
