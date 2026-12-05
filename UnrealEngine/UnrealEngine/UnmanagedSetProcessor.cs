using System.Runtime.CompilerServices;

namespace UnrealEngine;

public class UnmanagedSetProcessor<T> : NativeSetProcessor<T> where T : unmanaged
{
	private unsafe static readonly int s_Size = sizeof(T);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override T Get(nint data, int index)
	{
		return *(T*)(data + index);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void Set(nint data, int index, T value)
	{
		*(T*)(data + index * s_Size) = value;
	}
}
