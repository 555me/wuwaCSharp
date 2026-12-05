using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.Array, PropertiesSize = 16)]
public sealed class TArray<T> : UnrealProxyObject, IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IReadOnlyList<T>, IReadOnlyCollection<T>
{
	public struct Enumerator(TArray<T> Array) : IEnumerator<T>, IEnumerator, IDisposable
	{
		private int _Index = 0;

		private int _MaxIndex = Array.Num();

		private T _Current = default;

		public T Current => _Current;

		readonly T IEnumerator<T>.Current => _Current;

		readonly object? IEnumerator.Current => _Current;

		public bool MoveNext()
		{
			if (_Index < _MaxIndex)
			{
				_Current = Array[_Index++];
				return true;
			}
			return false;
		}

		public void Reset()
		{
			_Index = 0;
			_Current = default;
		}

		public void Dispose()
		{
		}
	}

	internal static readonly NativeArrayProcessorBase<T> Processor = NativeArrayProcessorFactory<T>.Processor;

	public unsafe FScriptArray* ScriptArray => (FScriptArray*)_NativePtr;

	public override bool AllowMoveAssign => true;

	public override bool AllowCopyAssign => true;

	public unsafe int Count => ScriptArray->ArrayNum;

	public bool IsReadOnly => false;

	public unsafe T this[int Index]
	{
		get
		{
			CheckValidIndex(Index);
			return Processor.Get(ScriptArray->Data, Index);
		}
		set
		{
			CheckValidIndex(Index);
			Processor.Set(ScriptArray->Data, Index, value);
		}
	}

	public TArray()
	{
	}

	public TArray(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
		if (IsNativePtrAllocated)
		{
			NativeArrayProcessorFactory.AddRef(Processor);
		}
	}

	public TArray(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	protected unsafe override nint AllocNativePtr()
	{
		NativeArrayProcessorFactory.AddRef(Processor);
		return (nint)FScriptArray.AllocNativeMemory();
	}

	protected unsafe override void DeallocNativePtr()
	{
		_Empty(ScriptArray);
		FScriptArray.DeallocNativeMemory(_NativePtr);
		NativeArrayProcessorFactory.DecRef(Processor);
	}

	public unsafe override void MoveAssign(nint FromNativePtr)
	{
		_MoveTo(ScriptArray, (FScriptArray*)FromNativePtr);
	}

	public unsafe override void CopyAssign(nint FromNativePtr)
	{
		_CopyTo(ScriptArray, (FScriptArray*)FromNativePtr);
	}

	public unsafe T? Get(int Index)
	{
		CheckValidIndex(Index);
		return Processor.Get(ScriptArray->Data, Index);
	}

	public unsafe void Set(int Index, in T Value)
	{
		CheckValidIndex(Index);
		Processor.Set(ScriptArray->Data, Index, Value);
	}

	public unsafe void Add(T Value)
	{
		int index = FScriptArray.AddUninitialized(_NativePtr, 1, Processor.Size, Processor.MinAlignment);
		if (Processor.RequireConstructAndDestruct)
		{
			Processor.ConstructValues(ScriptArray->Data, index, 1);
		}
		Set(index, in Value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int AddZeroed(int Count)
	{
		return FScriptArray.AddZeroed(_NativePtr, Count, Processor.Size, Processor.MinAlignment);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int AddUninitialized(int Count)
	{
		return FScriptArray.AddUninitialized(_NativePtr, Count, Processor.Size, Processor.MinAlignment);
	}

	public unsafe int AddDefaulted(int Count)
	{
		int num = FScriptArray.AddUninitialized(_NativePtr, Count, Processor.Size, Processor.MinAlignment);
		Processor.ConstructValues(ScriptArray->Data, num, Count);
		return num;
	}

	public unsafe bool Contains(T Value)
	{
		return Processor.FindIndex(ScriptArray->Data, ScriptArray->ArrayNum, Value) != -1;
	}

	public unsafe bool Remove(T Value)
	{
		int num = Processor.FindIndex(ScriptArray->Data, ScriptArray->ArrayNum, Value);
		if (num != -1)
		{
			RemoveAt(num);
			return true;
		}
		return false;
	}

	public unsafe void RemoveAt(int Index)
	{
		CheckValidIndex(Index);
		if (Processor.RequireConstructAndDestruct)
		{
			Processor.DestructValues(ScriptArray->Data, Index, 1);
		}
		FScriptArray.RemoveAt(_NativePtr, Index, 1, Processor.Size, Processor.MinAlignment);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe int FindIndex(in T Value)
	{
		return Processor.FindIndex(ScriptArray->Data, ScriptArray->ArrayNum, Value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe bool IsValidIndex(int Index)
	{
		if (Index >= 0)
		{
			return Index < ScriptArray->ArrayNum;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe int Num()
	{
		return ScriptArray->ArrayNum;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe void SetNum(int Num)
	{
		_SetNum(ScriptArray, Num);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe void Clear()
	{
		_Empty(ScriptArray);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe void Empty(bool Shrinking = true)
	{
		_Empty(ScriptArray, Shrinking);
	}

	public int IndexOf(T Item)
	{
		return FindIndex(in Item);
	}

	public unsafe void Insert(int Index, T Value)
	{
		FScriptArray.Insert((nint)ScriptArray, Index, 1, Processor.Size, Processor.MinAlignment);
		if (Processor.RequireConstructAndDestruct)
		{
			Processor.ConstructValues(ScriptArray->Data, Index, 1);
		}
		Processor.Set(ScriptArray->Data, Index, Value);
	}

	private bool IsSame(object? Obj)
	{
		if (this != Obj)
		{
			if (Obj is TArray<T> tArray)
			{
				return _NativePtr == tArray._NativePtr;
			}
			return false;
		}
		return true;
	}

	public unsafe void Insert(int Index, IEnumerable<T> Values)
	{
		if (!IsSame(Values) && Values is ICollection<T> { Count: var count })
		{
			if (count <= 0)
			{
				return;
			}
			FScriptArray.Insert((nint)ScriptArray, Index, count, Processor.Size, Processor.MinAlignment);
			if (Processor.RequireConstructAndDestruct)
			{
				Processor.ConstructValues(ScriptArray->Data, Index, count);
			}
			int num = Index;
			{
				foreach (T Value in Values)
				{
					Processor.Set(ScriptArray->Data, num++, Value);
				}
				return;
			}
		}
		T[] array = Values.ToArray();
		Insert(Index, array.AsSpan());
	}

	public unsafe void Insert(int Index, ReadOnlySpan<T> Values)
	{
		if (!Values.IsEmpty)
		{
			FScriptArray.Insert((nint)ScriptArray, Index, Values.Length, Processor.Size, Processor.MinAlignment);
			if (Processor.RequireConstructAndDestruct)
			{
				Processor.ConstructValues(ScriptArray->Data, Index, Values.Length);
			}
			int num = Index;
			ReadOnlySpan<T> readOnlySpan = Values;
			for (int i = 0; i < readOnlySpan.Length; i++)
			{
				T value = readOnlySpan[i];
				Processor.Set(ScriptArray->Data, num++, value);
			}
		}
	}

	public unsafe void InsertZero(int Index, int Count)
	{
		FScriptArray.InsertZeroed((nint)ScriptArray, Index, Count, Processor.Size, Processor.MinAlignment);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal unsafe void CheckValidIndex(int Index)
	{
		if (!IsValidIndex(Index))
		{
			throw new ArgumentOutOfRangeException("Index", $"Argument out of range. Index: {Index}, ArrayNum: {ScriptArray->ArrayNum}");
		}
	}

	public override void CopyTo(nint DestPtr, UScriptStructStackOnlyPtr NativeUStructPtr = default(UScriptStructStackOnlyPtr))
	{
		TArrayExtensions.CopyTo(this, DestPtr);
	}

	public unsafe void CopyTo(T[] Array, int ArrayIndex)
	{
		int num = Math.Min(ScriptArray->ArrayNum, Array.Length - ArrayIndex);
		if (Processor.CanAsSpan)
		{
			ScriptArray->AsSpan<T>().CopyTo(Array.AsSpan(ArrayIndex));
			return;
		}
		for (int i = 0; i < num; i++)
		{
			Array[ArrayIndex + i] = this[i];
		}
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new Enumerator(this);
	}

	private unsafe static void _Empty(FScriptArray* Array, bool Shrinking = true)
	{
		if (Array->ArrayNum != 0)
		{
			if (Processor.RequireConstructAndDestruct)
			{
				Processor.DestructValues(Array->Data, 0, Array->ArrayNum);
			}
			FScriptArray.Empty((nint)Array, Processor.Size, Processor.MinAlignment, (!Shrinking) ? Array->ArrayMax : 0);
		}
	}

	private unsafe static void _SetNum(FScriptArray* Array, int Num)
	{
		if (Num < 0)
		{
			throw new ArgumentOutOfRangeException("Num", "Num must be greater than or equal to 0");
		}
		if (Num > 0)
		{
			int arrayNum = Array->ArrayNum;
			if (arrayNum != Num)
			{
				if (arrayNum > 0 && Num < arrayNum && Processor.RequireConstructAndDestruct)
				{
					Processor.DestructValues(Array->Data, Num, arrayNum - Num);
				}
				FScriptArray.SetNum((nint)Array, Num, Processor.Size, Processor.MinAlignment);
				if (Num > arrayNum && Processor.RequireConstructAndDestruct)
				{
					Processor.ConstructValues(Array->Data, arrayNum, Num - arrayNum);
				}
			}
		}
		else
		{
			_Empty(Array);
		}
	}

	internal unsafe static void _CopyTo(FScriptArray* Dest, FScriptArray* Src)
	{
		if (Dest == null || Dest == Src)
		{
			return;
		}
		if (Src == null)
		{
			_Empty(Dest);
			return;
		}
		int arrayNum = Src->ArrayNum;
		_SetNum(Dest, arrayNum);
		if (arrayNum > 0)
		{
			Processor.CopyTo(Src->Data, Dest->Data, arrayNum);
		}
	}

	internal unsafe static void _MoveTo(FScriptArray* Dest, FScriptArray* Src)
	{
		if (Dest != null && Src != Dest)
		{
			if (Src == null)
			{
				_Empty(Dest);
				return;
			}
			_Empty(Dest, Shrinking: false);
			FScriptArray.MoveAssign((nint)Dest, (nint)Src, Processor.Size, Processor.MinAlignment);
		}
	}
}
