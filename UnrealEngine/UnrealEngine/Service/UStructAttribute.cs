using System;
using UnrealEngine.Service.Flags;

namespace UnrealEngine.Service;

[AttributeUsage(AttributeTargets.Struct, Inherited = false)]
public class UStructAttribute(EStructFlags flags = EStructFlags.STRUCT_NoFlags) : Attribute
{
	public EStructFlags Flags = flags;
}
