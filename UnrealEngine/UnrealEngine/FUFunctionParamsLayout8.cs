namespace UnrealEngine;

public struct FUFunctionParamsLayout8 : IUFunctionParamsLayout
{
	public ushort Size;

	public unsafe fixed ushort Offset[8];
}
