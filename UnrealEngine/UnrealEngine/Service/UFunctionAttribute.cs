using System;
using UnrealEngine.Service.Flags;

namespace UnrealEngine.Service;

[AttributeUsage(AttributeTargets.Method, Inherited = false)]
public class UFunctionAttribute(EFunctionFlags flags = EFunctionFlags.FUNC_None) : Attribute
{
	public EFunctionFlags Flags = flags;
}
