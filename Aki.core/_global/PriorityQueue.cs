using System;
using System.Collections.Generic;
using UnrealEngine.Extension;

public class PriorityQueue<T> : IClearable
{
	private readonly List<T> _Heap = new List<T>();

	private readonly Dictionary<T, int> _Hash = new Dictionary<T, int>();

	private readonly Comparison<T> _Compare;

	public int Size => _Heap.Count;

	public bool Empty => _Heap.Count == 0;

	public T? Top
	{
		get
		{
			if (_Heap.Count <= 0)
			{
				Log.Instance.Error((ELogModule)16, (ELogAuthor)1, "优先队列为空", default(ReadOnlySpan<(string, object)>));
				return default;
			}
			return _Heap[0];
		}
	}

	public PriorityQueue(Comparison<T> compare)
	{
		_Compare = compare;
	}

	public void Clone(PriorityQueue<T> origin)
	{
		Clear();
		foreach (T item in origin._Heap)
		{
			_Heap.Add(item);
		}
		foreach (KeyValuePair<T, int> item2 in origin._Hash)
		{
			_Hash.Add(item2.Key, item2.Value);
		}
	}

	public void Clear()
	{
		_Heap.Clear();
		_Hash.Clear();
	}

	public bool Has(T item)
	{
		return _Hash.ContainsKey(item);
	}

	public void ForEach(Func<T, bool> callback)
	{
		foreach (T item in _Heap)
		{
			if (!callback(item))
			{
				break;
			}
		}
	}

	public void Push(T item)
	{
		int count = _Heap.Count;
		_Heap.Add(item);
		_Hash[item] = count;
		Up(count);
	}

	public T? Pop()
	{
		if (_Heap.Count <= 0)
		{
			Log.Instance.Error((ELogModule)16, (ELogAuthor)1, "优先队列为空", default(ReadOnlySpan<(string, object)>));
			return default;
		}
		T val = _Heap[0];
		_Hash.Remove(val);
		T val2 = _Heap[_Heap.Count - 1];
		_Heap.RemoveAt(_Heap.Count - 1);
		if (_Heap.Count > 0)
		{
			_Heap[0] = val2;
			_Hash[val2] = 0;
			Down(0);
		}
		return val;
	}

	public bool Remove(T item)
	{
		if (!_Hash.TryGetValue(item, out var value))
		{
			Log.Instance.Error((ELogModule)16, (ELogAuthor)1, "元素不在优先队列中", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (value == _Heap.Count - 1)
		{
			_Heap.RemoveAt(_Heap.Count - 1);
			_Hash.Remove(item);
			return true;
		}
		_Hash.Remove(item);
		T val = _Heap[_Heap.Count - 1];
		_Heap.RemoveAt(_Heap.Count - 1);
		_Heap[value] = val;
		_Hash[val] = value;
		Down(value);
		return true;
	}

	public bool Update(T item)
	{
		if (!_Hash.TryGetValue(item, out var value))
		{
			Log.Instance.Error((ELogModule)16, (ELogAuthor)1, "元素不在优先队列中", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (!Up(value))
		{
			Down(value);
		}
		return true;
	}

	public void Heapify()
	{
		for (int num = (_Heap.Count - 2) / 2; num >= 0; num--)
		{
			Down(num);
		}
	}

	private bool Up(int index)
	{
		bool result = false;
		int num = index;
		while (num > 0)
		{
			int num2 = (num - 1) / 2;
			if (_Compare(_Heap[num], _Heap[num2]) >= 0)
			{
				break;
			}
			Swap(num, num2);
			num = num2;
			result = true;
		}
		return result;
	}

	private bool Down(int index)
	{
		bool result = false;
		int num = index;
		while (true)
		{
			int num2 = 2 * num + 1;
			int num3 = 2 * num + 2;
			int num4 = num2;
			if (num3 < _Heap.Count && _Compare(_Heap[num3], _Heap[num2]) < 0)
			{
				num4 = num3;
			}
			if (num4 >= _Heap.Count || _Compare(_Heap[num], _Heap[num4]) <= 0)
			{
				break;
			}
			Swap(num, num4);
			num = num4;
			result = true;
		}
		return result;
	}

	private void Swap(int i, int j)
	{
		T value = _Heap[i];
		_Heap[i] = _Heap[j];
		_Heap[j] = value;
		_Hash[_Heap[i]] = i;
		_Hash[_Heap[j]] = j;
	}
}
