#define SHARPHEREAL_ASSERT_ENABLED
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class TFixedArray<T> : UnrealProxyObject, IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IReadOnlyList<T>, IReadOnlyCollection<T>
{
	public struct Enumerator(TFixedArray<T> Array) : IEnumerator<T>, IEnumerator, IDisposable
	{
		private int _Index = 0;

		private T _Current = default;

		public T Current => _Current;

		readonly T IEnumerator<T>.Current => _Current;

		readonly object? IEnumerator.Current => _Current;

		public bool MoveNext()
		{
			if (_Index < Array.Num())
			{
				_Current = Array[_Index++];
				return true;
			}
			return false;
		}

		public void Reset()
		{
			_Index = 0;
		}

		public void Dispose()
		{
		}
	}

	internal static readonly NativeArrayProcessorBase<T> Processor = NativeArrayProcessorFactory<T>.Processor;

	private int _Length;

	public override bool AllowMoveAssign => false;

	public override bool AllowCopyAssign => true;

	public int Count => _Length;

	public bool IsReadOnly => false;

	public T this[int Index]
	{
		get
		{
			CheckValidIndex(Index);
			return Processor.Get(_NativePtr, Index);
		}
		set
		{
			CheckValidIndex(Index);
			Processor.Set(_NativePtr, Index, value);
		}
	}

	public TFixedArray(int InLength)
		: base(ENoInit.NoInit)
	{
		SharpherealAssert.Assert(InLength > 0);
		_Length = InLength;
		_NativePtr = AllocNativePtr();
	}

	public TFixedArray(nint NativePtr, int InLength, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
		SharpherealAssert.Assert(InLength > 0);
		_Length = InLength;
		if (IsNativePtrAllocated)
		{
			NativeArrayProcessorFactory.AddRef(Processor);
		}
	}

	public TFixedArray(nint NativePtr, int InLength, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(ENoInit.NoInit)
	{
		SharpherealAssert.Assert(InLength > 0);
		_Length = InLength;
		_NativePtr = AllocNativePtr();
		CopyAssign(NativePtr);
	}

	protected unsafe override nint AllocNativePtr()
	{
		NativeArrayProcessorFactory.AddRef(Processor);
		void* result = BuiltinUtils.Malloc((nuint)(Processor.Size * _Length), (uint)Processor.MinAlignment);
		Processor.ConstructValues(_NativePtr, 0, _Length);
		return (nint)result;
	}

	protected unsafe override void DeallocNativePtr()
	{
		Processor.DestructValues(_NativePtr, 0, _Length);
		BuiltinUtils.Free((void*)_NativePtr);
		NativeArrayProcessorFactory.DecRef(Processor);
	}

	public override void CopyAssign(nint FromNativePtr)
	{
		if (FromNativePtr == 0)
		{
			Clear();
		}
		else
		{
			Processor.CopyTo(FromNativePtr, _NativePtr, _Length);
		}
	}

	public override void CopyTo(nint DestPtr, UScriptStructStackOnlyPtr NativeUStructPtr = default(UScriptStructStackOnlyPtr))
	{
		CopyTo(DestPtr);
	}

	public void CopyTo(nint DestPtr)
	{
		Processor.CopyTo(_NativePtr, DestPtr, _Length);
	}

	public void CopyTo(TFixedArray<T> Dest)
	{
		Processor.CopyTo(_NativePtr, Dest.NativePtr, Math.Min(_Length, Dest._Length));
	}

	public void CopyAssign(TFixedArray<T>? Src)
	{
		if (Src == null)
		{
			Clear();
			return;
		}
		if (Src._Length != _Length)
		{
			throw new RankException($"Except length: {_Length}, argument: {Src._Length}");
		}
		Processor.CopyTo(Src.NativePtr, _NativePtr, Math.Min(_Length, Src._Length));
	}

	public T? Get(int Index)
	{
		CheckValidIndex(Index);
		return Processor.Get(_NativePtr, Index);
	}

	public void Set(int Index, in T Value)
	{
		CheckValidIndex(Index);
		Processor.Set(_NativePtr, Index, Value);
	}

	[Obsolete("NotSupported")]
	public void Add(T Item)
	{
		throw new NotSupportedException();
	}

	[Obsolete("NotSupported")]
	public void Insert(int Index, T Value)
	{
		throw new NotSupportedException();
	}

	[Obsolete("NotSupported")]
	public bool Remove(T Item)
	{
		throw new NotSupportedException();
	}

	[Obsolete("NotSupported")]
	public void RemoveAt(int Index)
	{
		throw new NotSupportedException();
	}

	public bool Contains(T Value)
	{
		return Processor.FindIndex(_NativePtr, _Length, Value) != -1;
	}

	public int FindIndex(in T Value)
	{
		return Processor.FindIndex(_NativePtr, _Length, Value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool IsValidIndex(int Index)
	{
		if (Index >= 0)
		{
			return Index < _Length;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int Num()
	{
		return _Length;
	}

	public void Clear()
	{
		Processor.DestructValues(_NativePtr, 0, _Length);
		Processor.ConstructValues(_NativePtr, 0, _Length);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Empty()
	{
		Clear();
	}

	public int IndexOf(T Item)
	{
		return FindIndex(in Item);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal void CheckValidIndex(int Index)
	{
		if (!IsValidIndex(Index))
		{
			throw new ArgumentOutOfRangeException("Index", $"Argument out of range. Index: {Index}, Length: {_Length}");
		}
	}

	public void CopyTo(T[] Array, int ArrayIndex)
	{
		for (int i = 0; i < Array.Length && i < _Length; i++)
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
}
