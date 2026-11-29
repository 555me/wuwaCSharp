using System;
using System.Diagnostics.CodeAnalysis;
using UnrealEngine.Service.Flags;

namespace UnrealEngine.Service;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class UClassAttribute([NotNull] string path, EClassFlags flags = EClassFlags.CLASS_None) : Attribute
{
	public string Path = path;

	public EClassFlags Flags = flags;
}
