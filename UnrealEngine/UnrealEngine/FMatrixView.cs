using System.Runtime.InteropServices;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 16, Size = 64)]
public ref struct FMatrixView
{
	[FieldOffset(0)]
	public unsafe fixed float Arr[16];

	[FieldOffset(0)]
	public FVector V0;

	[FieldOffset(0)]
	public FVector4 Row0;

	[FieldOffset(16)]
	public FVector V1;

	[FieldOffset(16)]
	public FVector4 Row1;

	[FieldOffset(32)]
	public FVector V2;

	[FieldOffset(32)]
	public FVector4 Row2;

	[FieldOffset(48)]
	public FVector V3;

	[FieldOffset(48)]
	public FVector4 Row3;
}
