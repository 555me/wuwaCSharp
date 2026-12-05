using System.Runtime.InteropServices;

namespace UnrealEngine;

[StructLayout(LayoutKind.Sequential, Pack = 8)]
public readonly struct FSubclassOf
{
	public readonly nint _NativePtr;
}
