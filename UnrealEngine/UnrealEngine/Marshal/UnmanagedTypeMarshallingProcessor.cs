using System.Runtime.CompilerServices;

namespace UnrealEngine.Marshal;

internal class UnmanagedTypeMarshallingProcessor<T> : IPropertyMarshallingProcessor<T>
{
	public static int Size { get; } = Unsafe.SizeOf<T>();

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public unsafe static void Write(byte* buffer, ref int offset, in T value)
	{
		Unsafe.Write(buffer + offset, value);
		offset += Size;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public unsafe static T? Read(byte* buffer, ref int offset)
	{
		T result = Unsafe.Read<T>(buffer + offset);
		offset += Size;
		return result;
	}

	unsafe static void IPropertyMarshallingProcessor<T>.Write(byte* buffer, ref int offset, in T value)
	{
		Write(buffer, ref offset, in value);
	}
}
