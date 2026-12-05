using System;
using System.Collections.Generic;

public class CustomMap<TKey, TValue>
{
	private readonly Dictionary<TKey, int> Key2Index = new Dictionary<TKey, int>();

	private readonly List<TValue> List = new List<TValue>();

	private readonly Dictionary<int, TKey> Index2Key = new Dictionary<int, TKey>();

	public int Size()
	{
		return Key2Index.Count;
	}

	public void Set(TKey key, TValue value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value", "Value cannot be null");
		}
		if (Key2Index.TryGetValue(key, out var value2))
		{
			List[value2] = value;
			return;
		}
		value2 = Key2Index.Count;
		Key2Index[key] = value2;
		List.Add(value);
		Index2Key[value2] = key;
	}

	public TValue Get(TKey key)
	{
		if (Key2Index.TryGetValue(key, out var value))
		{
			return List[value];
		}
		return default;
	}

	public bool TryGetValue(TKey key, out TValue? value)
	{
		if (Key2Index.TryGetValue(key, out var value2))
		{
			value = List[value2];
			return true;
		}
		value = default;
		return false;
	}

	public TValue GetByIndex(int index)
	{
		if (Index2Key.TryGetValue(index, out var value))
		{
			return Get(value);
		}
		return default;
	}

	public bool Contains(TKey key)
	{
		return Key2Index.ContainsKey(key);
	}

	public bool Remove(TKey key)
	{
		if (!Key2Index.Remove(key, out var value))
		{
			return false;
		}
		Index2Key.Remove(value);
		if (List.Count > 1)
		{
			int num = List.Count - 1;
			if (Index2Key.Remove(num, out var value2))
			{
				Key2Index[value2] = value;
				Index2Key[value] = value2;
			}
			List[value] = List[num];
			List.RemoveAt(num);
		}
		else
		{
			List.Clear();
		}
		return true;
	}

	public bool Remove(TKey key, out TValue? value)
	{
		if (!Key2Index.Remove(key, out var value2))
		{
			value = default;
			return false;
		}
		value = List[value2];
		Index2Key.Remove(value2);
		if (List.Count > 1)
		{
			int num = List.Count - 1;
			if (Index2Key.Remove(num, out var value3))
			{
				Key2Index[value3] = value2;
				Index2Key[value2] = value3;
			}
			List[value2] = List[num];
			List.RemoveAt(num);
		}
		else
		{
			List.Clear();
		}
		return true;
	}

	public bool RemoveByIndex(int index)
	{
		if (!Index2Key.TryGetValue(index, out var value))
		{
			return false;
		}
		return Remove(value);
	}

	public IEnumerable<TKey> Keys()
	{
		return Key2Index.Keys;
	}

	public IReadOnlyList<TValue> GetItems()
	{
		return List;
	}

	public void Clear()
	{
		Key2Index.Clear();
		Index2Key.Clear();
		List.Clear();
	}
}
