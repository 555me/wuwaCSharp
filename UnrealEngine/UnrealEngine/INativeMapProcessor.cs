namespace UnrealEngine;

public interface INativeMapProcessor<K, V>
{
	static void AllocNativeMemory();

	static void CopyNativeMemory(nint Src);
}
