using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnrealEngine;

public abstract class PodBaseArrayProcessor<T> : NativeArrayProcessorBase<T> where T : unmanaged
{
	public PodBaseArrayProcessor()
	{
		CanAsSpan = true;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe sealed override T Get(nint Data, int Index)
	{
		return *(T*)(Data + Index * Size);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe sealed override void Set(nint Data, int Index, T Value)
	{
		*(T*)(Data + Index * Size) = Value;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void ConstructValues(nint Data, int Index, int Count)
	{
		NativeMemory.Clear((void*)(Data + Index * Size), (nuint)(Count * Size));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe sealed override void CopyTo(nint Data, nint Dest, int Num)
	{
		Buffer.MemoryCopy((void*)Data, (void*)Dest, Size * Num, Size * Num);
	}
}
