using System.Runtime.InteropServices;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 16, Size = 16)]
public ref struct FPlaneView
{
	[FieldOffset(0)]
	public FVector V;
}
