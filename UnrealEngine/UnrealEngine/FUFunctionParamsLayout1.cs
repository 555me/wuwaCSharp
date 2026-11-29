namespace UnrealEngine;

public struct FUFunctionParamsLayout1 : IUFunctionParamsLayout
{
	public ushort Size;

	public unsafe fixed ushort Offset[1];
}
