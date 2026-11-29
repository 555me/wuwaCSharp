using System.Runtime.CompilerServices;

namespace UnrealEngine;

public abstract class NativeMapProcessor<K, V> : INativeMapProcessor<K, V>
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern nint AllocNativeMemory();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern nint CopyNativeMemory(nint Src);
}
