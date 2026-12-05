using System;
using System.Runtime.CompilerServices;

namespace UnrealEngine.Marshal;

internal class UnrealStructObjectMarshallingProcessor<T> : IPropertyMarshallingProcessor<T>
{
	public unsafe static int Size { get; } = sizeof(void*);

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public unsafe static void Write(byte* buffer, ref int offset, in T value)
	{
		throw new NotImplementedException();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public unsafe static T? Read(byte* buffer, ref int offset)
	{
		throw new NotImplementedException();
	}

	unsafe static void IPropertyMarshallingProcessor<T>.Write(byte* buffer, ref int offset, in T value)
	{
		Write(buffer, ref offset, in value);
	}
}
