using System;
using System.Collections.Generic;

public class DisjointSet<TKey> where TKey : IEquatable<TKey>
{
	private readonly Dictionary<TKey, TKey> Root = new Dictionary<TKey, TKey>();

	private readonly Dictionary<TKey, List<TKey>> Set = new Dictionary<TKey, List<TKey>>();

	private TKey FindRoot(TKey key)
	{
		if (!Root.TryGetValue(key, out var value) || value.Equals(key))
		{
			return key;
		}
		value = FindRoot(value);
		Root[key] = value;
		return value;
	}

	public void Add(TKey key)
	{
		if (!Root.ContainsKey(key))
		{
			Root[key] = key;
			Set[key] = new List<TKey> { key };
		}
	}

	public void Union(TKey key1, TKey key2)
	{
		if (!Root.ContainsKey(key1))
		{
			Add(key1);
		}
		if (!Root.ContainsKey(key2))
		{
			Add(key2);
		}
		TKey val = FindRoot(key1);
		TKey val2 = FindRoot(key2);
		if (!val.Equals(val2))
		{
			Root[val2] = val;
			if (Set.TryGetValue(val, out List<TKey> value) && Set.TryGetValue(val2, out List<TKey> value2))
			{
				value.AddRange(value2);
				Set.Remove(val2);
			}
		}
	}

	public void Delete(TKey key)
	{
		TKey key2 = FindRoot(key);
		if (!Set.TryGetValue(key2, out List<TKey> value))
		{
			return;
		}
		if (value.Count <= 2)
		{
			foreach (TKey item in value)
			{
				Root.Remove(item);
			}
			Set.Remove(key2);
			return;
		}
		if (!key2.Equals(key))
		{
			value.RemoveAt(value.IndexOf(key));
			Root.Remove(key);
			return;
		}
		TKey val = value[0];
		for (int i = 0; i < value.Count; i++)
		{
			if (!val.Equals(key))
			{
				break;
			}
			val = value[i];
		}
		value.RemoveAt(value.IndexOf(key));
		foreach (TKey item2 in value)
		{
			Root[item2] = val;
		}
		Root.Remove(key);
		Set.Remove(key2);
		Set[val] = value;
	}

	public void DeleteSet(TKey key)
	{
		TKey key2 = FindRoot(key);
		if (!Set.TryGetValue(key2, out List<TKey> value))
		{
			return;
		}
		foreach (TKey item in value)
		{
			Root.Remove(item);
		}
		Set.Remove(key2);
	}

	public IReadOnlyList<TKey>? GetSet(TKey key)
	{
		TKey key2 = FindRoot(key);
		if (!Set.TryGetValue(key2, out List<TKey> value))
		{
			return null;
		}
		return value.AsReadOnly();
	}

	public bool Has(TKey key)
	{
		return Root.ContainsKey(key);
	}

	public void Clear()
	{
		Root.Clear();
		Set.Clear();
	}
}
