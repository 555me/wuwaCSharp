namespace UnrealEngine;

public struct FUFunctionParamsLayout16 : IUFunctionParamsLayout
{
	public ushort Size;

	public unsafe fixed ushort Offset[16];
}
