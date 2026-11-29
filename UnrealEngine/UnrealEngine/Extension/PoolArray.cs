using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UnrealEngine.Extension;

public readonly struct PoolArray<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IDisposable
{
	private readonly int _length;

	private readonly T[] _array;

	public int Count => _length;

	public bool IsReadOnly => false;

	public T this[int index]
	{
		get
		{
			if ((uint)index >= (uint)_length)
			{
				throw new IndexOutOfRangeException();
			}
			return _array[index];
		}
		set
		{
			if ((uint)index >= (uint)_length)
			{
				throw new IndexOutOfRangeException();
			}
			_array[index] = value;
		}
	}

	public PoolArray()
	{
		_length = 0;
		_array = Array.Empty<T>();
	}

	public PoolArray(int inLength, bool clear)
	{
		_length = inLength;
		_array = ArrayPool<T>.Shared.Rent(inLength);
		if (clear)
		{
			Array.Clear(_array, 0, _length);
		}
	}

	internal PoolArray(T[] inSharedArray, int inLength)
	{
		_length = inLength;
		_array = inSharedArray;
	}

	public void Dispose()
	{
		if (_array.Length != 0)
		{
			ArrayPool<T>.Shared.Return(_array, RuntimeHelpers.IsReferenceOrContainsReferences<T>());
		}
	}

	public PoolArrayEnumerator<T> GetEnumerator()
	{
		return new PoolArrayEnumerator<T>(_array, _length);
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return new PoolArrayEnumerator<T>(_array, _length);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(T item)
	{
		throw new NotImplementedException();
	}

	public bool Remove(T item)
	{
		throw new NotImplementedException();
	}

	public void Insert(int index, T item)
	{
		throw new NotImplementedException();
	}

	public void RemoveAt(int index)
	{
		throw new NotImplementedException();
	}

	public void Clear()
	{
		Array.Clear(_array, 0, _length);
	}

	public bool Contains(T item)
	{
		return Array.IndexOf(_array, item, 0, _length) != -1;
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		_array.AsSpan(0, _length).CopyTo(array.AsSpan(arrayIndex));
	}

	public int IndexOf(T item)
	{
		return Array.IndexOf(_array, item, 0, _length);
	}

	public ref T Ref(int index)
	{
		if ((uint)index >= (uint)_length)
		{
			throw new IndexOutOfRangeException();
		}
		return ref _array[index];
	}

	public Span<T> AsSpan()
	{
		return _array.AsSpan(0, _length);
	}

	public T[] UnsafeAsArray()
	{
		return _array;
	}
}
