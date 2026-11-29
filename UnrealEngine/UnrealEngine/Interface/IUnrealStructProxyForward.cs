namespace UnrealEngine.Interface;

public interface IUnrealStructProxyForward<T, Base> : IUnrealStructProxy<T> where Base : IUnrealStructProxy<Base>
{
	static int IUnrealStructProxy<T>.Size => Base.Size;

	static int IUnrealStructProxy<T>.MinAlignment => Base.MinAlignment;

	static abstract T IUnrealStructProxy<T>.Create(nint Pointer);

	static void IUnrealStructProxy<T>.NativeConstruct(nint Pointer, int ArrDim)
	{
		Base.NativeConstruct(Pointer, ArrDim);
	}

	static void IUnrealStructProxy<T>.NativeDestruct(nint Pointer, int ArrDim)
	{
		Base.NativeDestruct(Pointer, ArrDim);
	}

	static void IUnrealStructProxy<T>.NativeCopy(nint Dest, nint Src, int ArrDim)
	{
		Base.NativeCopy(Dest, Src, ArrDim);
	}

	static int IUnrealStructProxy<T>.NativeFindIndex(nint Pointer, int ArrDim, nint Value)
	{
		return Base.NativeFindIndex(Pointer, ArrDim, Value);
	}
}
