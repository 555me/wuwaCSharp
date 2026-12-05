using System;
using UnrealEngine.Service.Flags;

namespace UnrealEngine.Service;

[AttributeUsage(AttributeTargets.Enum, Inherited = false)]
public class UEnumAttribute(EEnumFlags flags = EEnumFlags.None) : Attribute
{
	private EEnumFlags Flags = flags;
}
