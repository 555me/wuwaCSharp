using System;
using System.Collections;
using System.Collections.Generic;

public class ProxyLruMap<TC, TK, TV> : IEnumerable<TC>, IEnumerable where TV : class
{
	private readonly Dictionary<TC, ProxyLru<TK, TV>> Table = new Dictionary<TC, ProxyLru<TK, TV>>();

	private readonly Action<TC>? Callback;

	public ProxyLruMap(Action<TC>? callback = null)
	{
		Callback = callback;
	}

	public void Add(TC category, int capacity, Func<TK, TV> creator, Action<TV>? clearer = null)
	{
		if (Table.ContainsKey(category))
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)1, "池中已存在该种类", ("category", (object)category));
		}
		else
		{
			Table[category] = new ProxyLru<TK, TV>(capacity, creator, clearer);
		}
	}

	public void Remove(TC category)
	{
		ProxyLru<TK, TV> category2 = GetCategory(category);
		if (category2 != null)
		{
			Table.Remove(category);
			category2.Clear();
			if (Callback != null)
			{
				Callback(category);
			}
		}
	}

	public TV? Create(TC category, TK key)
	{
		ProxyLru<TK, TV>? category2 = GetCategory(category);
		if (category2 == null)
		{
			return null;
		}
		return category2.Create(key);
	}

	public TV? Get(TC category, TK key)
	{
		ProxyLru<TK, TV>? category2 = GetCategory(category);
		if (category2 == null)
		{
			return null;
		}
		return category2.Get(key);
	}

	public void Put(TC category, TV value)
	{
		ProxyLru<TK, TV> category2 = GetCategory(category);
		if (category2 != null && category2.Put(value) && Callback != null)
		{
			Callback(category);
		}
	}

	public bool GetEnable(TC category)
	{
		return GetCategory(category)?.Enable ?? false;
	}

	public void SetEnable(TC category, bool value)
	{
		ProxyLru<TK, TV> category2 = GetCategory(category);
		if (category2 != null)
		{
			category2.Enable = value;
		}
	}

	public int GetSize(TC category)
	{
		return GetCategory(category)?.Size ?? 0;
	}

	public int GetCapacity(TC category)
	{
		return GetCategory(category)?.Capacity ?? 0;
	}

	public void SetCapacity(TC category, int value)
	{
		ProxyLru<TK, TV> category2 = GetCategory(category);
		if (category2 != null)
		{
			category2.Capacity = value;
		}
	}

	public float GetHitRate(TC category)
	{
		return GetCategory(category)?.HitRate ?? 0f;
	}

	public float GetUsedAvg(TC category)
	{
		return GetCategory(category)?.UsedAvg ?? 0f;
	}

	public float GetThresholdUsedRate(TC category)
	{
		return GetCategory(category)?.ThresholdUsedRate ?? 0f;
	}

	public IEnumerator<TC> GetEnumerator()
	{
		return Table.Keys.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	private ProxyLru<TK, TV>? GetCategory(TC category)
	{
		if (!Table.TryGetValue(category, out ProxyLru<TK, TV> value))
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)1, "池中不存在该种类", ("category", (object)category));
			return null;
		}
		return value;
	}
}
