using System.Runtime.CompilerServices;

namespace UnrealEngine;

public abstract class NativeSetProcessor<T> : INativeSetProcessor<T>
{
	public abstract T? Get(nint data, int index);

	public abstract void Set(nint data, int index, T value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public extern int Add(T value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern nint AllocNativeMemory();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern nint CopyNativeMemory(nint Src);
}
