namespace UnrealEngine;

public struct FUFunctionParamsLayout3 : IUFunctionParamsLayout
{
	public ushort Size;

	public unsafe fixed ushort Offset[3];
}
