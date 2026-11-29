namespace UnrealEngine.Interface;

public interface IUnrealStructProxy<T>
{
	nint NativePtr { get; }

	static abstract int Size { get; }

	static abstract int MinAlignment { get; }

	static abstract T Create(nint Src);

	static abstract T Create(nint Src, UnrealObject? MemoryOwner);

	static abstract void NativeConstruct(nint Pointer, int ArrDim = 1);

	static abstract void NativeDestruct(nint Pointer, int ArrDim = 1);

	static abstract void NativeCopy(nint Dest, nint Src, int ArrDim = 1);

	static abstract int NativeFindIndex(nint Pointer, int ArrDim, nint Value);
}
