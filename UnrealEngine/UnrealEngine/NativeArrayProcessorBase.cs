using System.Diagnostics;

namespace UnrealEngine;

public abstract class NativeArrayProcessorBase<T>
{
	public bool IsStructProxyProcessor;

	public bool RequireConstructAndDestruct;

	public bool HasGetTypeHash;

	public bool CanAsSpan;

	public int Size;

	public int MinAlignment;

	public abstract T? Get(nint Data, int Index);

	public virtual T GetRef_Unsafe(nint Data, int Index, UnrealObject Caller)
	{
		return Get(Data, Index);
	}

	public abstract void Set(nint Data, int Index, T Value);

	public abstract int FindIndex(nint Data, int Num, T Value);

	public abstract void ConstructValues(nint Data, int Index, int Count);

	public virtual void DestructValues(nint Data, int Index, int Count)
	{
	}

	public abstract void CopyTo(nint Data, nint Dest, int Num);

	public unsafe virtual void* GetElementPtr(ref T Value, ref bool bRequireToDelete)
	{
		return null;
	}

	public unsafe virtual void DeleteElementPtr(void* Data)
	{
		throw new UnreachableException();
	}
}
