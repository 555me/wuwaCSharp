using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingRiskSortedMap<T>
{
	private readonly Func<T, object> GetUniqueKey;

	private readonly List<T> ListCache = new List<T>();

	private readonly Dictionary<object, T> MapCache;

	public MowingRiskSortedMap(Func<T, object> getUniqueKey)
	{
		GetUniqueKey = getUniqueKey ?? throw new ArgumentNullException("getUniqueKey");
		ListCache = new List<T>();
		MapCache = new Dictionary<object, T>();
	}

	private void Add(T value)
	{
		object key = GetUniqueKey(value);
		ListCache.Add(value);
		MapCache[key] = value;
	}

	public void DeleteByKey(object key)
	{
		if (key != null)
		{
			ListCache.RemoveAll((T item) => GetUniqueKey(item).Equals(key));
			MapCache.Remove(key);
		}
	}

	public void Set(T value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		object key = GetUniqueKey(value);
		if (MapCache.ContainsKey(key))
		{
			int num = ListCache.FindIndex((T item) => GetUniqueKey(item).Equals(key));
			if (num >= 0)
			{
				ListCache[num] = value;
			}
			MapCache[key] = value;
		}
		else
		{
			Add(value);
		}
	}

	public T Get(object key)
	{
		if (key == null)
		{
			return default;
		}
		MapCache.TryGetValue(key, out var value);
		return value;
	}

	public IEnumerable<T> GetAll()
	{
		return ListCache.AsReadOnly();
	}
}
