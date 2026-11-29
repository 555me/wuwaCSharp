using System;

public class CacheLru<TK, TV> where TK : notnull where TV : class
{
	private readonly TrimLru<TK, TV> Lru;

	private readonly Func<TK, TV?> Creator;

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

	public CacheLru(int capacity, Func<TK, TV?> creator)
	{
		Lru = new TrimLru<TK, TV>(capacity);
		Creator = creator;
	}

	public TV? Get(TK key)
	{
		TV val = Lru.Get(key);
		if (val != null)
		{
			return val;
		}
		val = Creator(key);
		if (val == null)
		{
			return null;
		}
		Lru.Put(key, val);
		return val;
	}

	public void Clear()
	{
		Lru.Clear();
	}
}
