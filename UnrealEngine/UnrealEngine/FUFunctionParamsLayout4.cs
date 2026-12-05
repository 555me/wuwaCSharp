namespace UnrealEngine;

public struct FUFunctionParamsLayout4 : IUFunctionParamsLayout
{
	public ushort Size;

	public unsafe fixed ushort Offset[4];
}
