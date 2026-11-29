using System;
using System.Collections.Generic;

namespace UnrealEngine;

public static class TFixedArrayExtensions
{
	public unsafe static Span<T> AsSpan<T>(this TFixedArray<T> InArr)
	{
		if (!TFixedArray<T>.Processor.CanAsSpan)
		{
			throw new NotSupportedException();
		}
		return new Span<T>((void*)InArr.NativePtr, InArr.Num());
	}

	public unsafe static Span<U> AsSpan<T, U>(this TArray<T> InArr) where U : unmanaged
	{
		return new Span<U>((void*)InArr.ScriptArray->Data, InArr.ScriptArray->ArrayNum * TArray<T>.Processor.Size / sizeof(U));
	}

	public static T[] ToArray<T>(this TFixedArray<T> InArr)
	{
		int num = InArr.Num();
		if (num == 0)
		{
			return Array.Empty<T>();
		}
		T[] array = new T[num];
		InArr.CopyTo(array, 0);
		return array;
	}

	public static List<T> ToList<T>(this TFixedArray<T> InArr)
	{
		int num = InArr.Num();
		if (num == 0)
		{
			return new List<T>();
		}
		List<T> list = new List<T>(num);
		if (TFixedArray<T>.Processor.CanAsSpan)
		{
			list.AddRange(InArr.AsSpan());
		}
		else
		{
			for (int i = 0; i < num; i++)
			{
				list.Add(InArr[i]);
			}
		}
		return list;
	}

	public unsafe static ref T GetRefStruct_Unsafe<T>(this TFixedArray<T> InArray, int Index) where T : unmanaged
	{
		InArray.CheckValidIndex(Index);
		if (TFixedArray<T>.Processor.CanAsSpan)
		{
			return ref *(T*)(InArray.NativePtr + (nint)Index * (nint)sizeof(T));
		}
		throw new NotImplementedException();
	}

	public static T GetRef_Unsafe<T>(this TFixedArray<T> InArray, int Index) where T : class
	{
		if (TFixedArray<T>.Processor.CanAsSpan)
		{
			throw new NotImplementedException();
		}
		return TFixedArray<T>.Processor.GetRef_Unsafe(InArray.NativePtr, Index, InArray.MemoryOwner ?? InArray);
	}
}
