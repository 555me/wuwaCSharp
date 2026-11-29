namespace UnrealEngine;

public struct FUFunctionParamsLayout2 : IUFunctionParamsLayout
{
	public ushort Size;

	public unsafe fixed ushort Offset[2];
}
