using System;
using System.Collections.Generic;

namespace UnrealEngine;

public static class TArrayExtensions
{
	public unsafe static void CopyTo<T>(this TArray<T> Self, nint Dest)
	{
		TArray<T>._CopyTo((FScriptArray*)Dest, Self.ScriptArray);
	}

	public unsafe static void MoveTo<T>(this TArray<T> Self, nint Dest)
	{
		TArray<T>._MoveTo((FScriptArray*)Dest, Self.ScriptArray);
	}

	public unsafe static void CopyTo<T>(this TArray<T> Self, TArray<T> Dest)
	{
		TArray<T>._CopyTo(Dest.ScriptArray, Self.ScriptArray);
	}

	public unsafe static void CopyAssign<T>(this TArray<T> Self, TArray<T> Src)
	{
		TArray<T>._CopyTo(Self.ScriptArray, Src.ScriptArray);
	}

	public unsafe static void MoveTo<T>(this TArray<T> Self, TArray<T> Dest)
	{
		TArray<T>._MoveTo(Dest.ScriptArray, Self.ScriptArray);
	}

	public unsafe static void MoveAssign<T>(this TArray<T> Self, TArray<T> Src)
	{
		TArray<T>._MoveTo(Self.ScriptArray, Src.ScriptArray);
	}

	public unsafe static Span<T> AsSpan<T>(this TArray<T> InArr)
	{
		if (!TArray<T>.Processor.CanAsSpan)
		{
			throw new NotSupportedException();
		}
		return InArr.ScriptArray->AsSpan<T>();
	}

	public unsafe static Span<U> AsSpan<T, U>(this TArray<T> InArr) where U : unmanaged
	{
		return new Span<U>((void*)InArr.ScriptArray->Data, InArr.ScriptArray->ArrayNum * TArray<T>.Processor.Size / sizeof(U));
	}

	public static T[] ToArray<T>(this TArray<T> InArr)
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

	public static List<T> ToList<T>(this TArray<T> InArr)
	{
		int num = InArr.Num();
		if (num == 0)
		{
			return new List<T>();
		}
		List<T> list = new List<T>(num);
		if (TArray<T>.Processor.CanAsSpan)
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

	public unsafe static ref T GetRefStruct_Unsafe<T>(this TArray<T> InArray, int Index) where T : unmanaged
	{
		InArray.CheckValidIndex(Index);
		if (TArray<T>.Processor.CanAsSpan)
		{
			return ref *(T*)(InArray.ScriptArray->Data + (nint)Index * (nint)sizeof(T));
		}
		throw new NotImplementedException();
	}

	public unsafe static T GetRef_Unsafe<T>(this TArray<T> InArray, int Index) where T : class
	{
		InArray.CheckValidIndex(Index);
		if (TArray<T>.Processor.CanAsSpan)
		{
			throw new NotImplementedException();
		}
		return TArray<T>.Processor.GetRef_Unsafe(InArray.ScriptArray->Data, Index, InArray.MemoryOwner ?? InArray);
	}
}
