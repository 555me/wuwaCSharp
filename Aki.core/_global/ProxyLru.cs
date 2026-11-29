using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class ProxyLru<TK, TV> where TV : class
{
	private readonly Lru<TK, TV>? Lru;

	private readonly ConditionalWeakTable<TV, IRevocableObject<TK, TV>> RevocableWeakMap = new ConditionalWeakTable<TV, IRevocableObject<TK, TV>>();

	private readonly ConditionalWeakTable<object, Dictionary<object, IRevocable<object>>> ProxyToOwnRevocableMap = new ConditionalWeakTable<object, Dictionary<object, IRevocable<object>>>();

	private readonly Func<object, object, bool>? Checker;

	private readonly bool ProxyEnable = true;

	public bool Enable
	{
		get
		{
			return Lru.Enable;
		}
		set
		{
			Lru.Enable = value;
		}
	}

	public int Size => Lru.Size;

	public int Capacity
	{
		get
		{
			return Lru.Capacity;
		}
		set
		{
			Lru.Capacity = value;
		}
	}

	public float HitRate => Lru.HitRate;

	public float UsedAvg => Lru.UsedAvg;

	public float ThresholdUsedRate => Lru.ThresholdUsedRate;

	public ProxyLru(int capacity, Func<TK, TV> creator, Action<TV>? clearer = null, Func<object, object, bool>? checker = null)
	{
		Lru = new Lru<TK, TV>(capacity, creator, clearer);
		Checker = checker;
		ProxyEnable = ProxyLruConstants.ProxyLruEnable;
	}

	public TV? Create(TK key)
	{
		return Lru.Create(key);
	}

	public TV? Get(TK key)
	{
		return Lru.Get(key);
	}

	public bool Put(TV value)
	{
		if (ProxyEnable)
		{
			if (!RevocableWeakMap.TryGetValue(value, out IRevocableObject<TK, TV> value2))
			{
				Log.Instance.Error((ELogModule)8, (ELogAuthor)1, "对象不在维护列表中", ("value", (object)value));
				return false;
			}
			if (!ProxyToOwnRevocableMap.TryGetValue(value, out Dictionary<object, IRevocable<object>> value3))
			{
				Log.Instance.Error((ELogModule)8, (ELogAuthor)1, "对象不存在所属代理表", ("value", (object)value));
				return false;
			}
			ProxyToOwnRevocableMap.Remove(value);
			foreach (IRevocable<object> value4 in value3.Values)
			{
				ProxyToOwnRevocableMap.Remove(value4.proxy);
				value4.Revoke();
			}
			value3.Clear();
			value2.Revoke();
			RevocableWeakMap.Remove(value);
			return Lru.Put(value2.Value);
		}
		return Lru.Put(value);
	}

	public void Clear()
	{
		Lru.Clear();
	}

	public int GetCount(TK key)
	{
		return Lru.GetCount(key);
	}
}
