namespace UnrealEngine;

public interface INativeSetProcessor<T>
{
	T? Get(nint data, int index);

	void Set(nint data, int index, T value);

	int Add(T value);

	static void AllocNativeMemory();

	static void CopyNativeMemory(nint Src);
}
