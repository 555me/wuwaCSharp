using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Helper;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class UnrealUObjectArrayProcessor<T> : NativeArrayProcessorBase<T> where T : UnrealUObject
{
	public UnrealUObjectArrayProcessor()
	{
		HasGetTypeHash = true;
		Size = IntPtrHelper.Size;
		MinAlignment = IntPtrHelper.Size;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override T? Get(nint Data, int Index)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<T>(*(nint*)(Data + Index * Size));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void Set(nint Data, int Index, T? Value)
	{
		*(nint*)(Data + Index * Size) = Value?._NativePtr ?? IntPtr.Zero;
	}

	public unsafe override int FindIndex(nint Data, int Num, T? Value)
	{
		nint num = Value?.NativePtr ?? IntPtr.Zero;
		for (int i = 0; i < Num; i++)
		{
			if (*(IntPtr*)(Data + i * Size) == (IntPtr)num)
			{
				return i;
			}
		}
		return -1;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void ConstructValues(nint Data, int Index, int Count)
	{
		NativeMemory.Clear((void*)(Data + Index * Size), (nuint)(Count * Size));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void CopyTo(nint Data, nint Dest, int Num)
	{
		Buffer.MemoryCopy((void*)Data, (void*)Dest, Size * Num, Size * Num);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void* GetElementPtr(ref T Value, ref bool bRequireToDelete)
	{
		return (void*)Value._NativePtr;
	}
}
