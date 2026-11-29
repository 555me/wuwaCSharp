using System;
using UnrealEngine.Service.Flags;

namespace UnrealEngine.Service;

[AttributeUsage(AttributeTargets.Property, Inherited = false)]
public class UPropertyAttribute(EPropertyFlags flags = EPropertyFlags.CPF_None) : Attribute
{
	public EPropertyFlags Flags = flags;
}
