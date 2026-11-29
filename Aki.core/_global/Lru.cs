using System;
using System.Collections.Generic;

public class Lru<TK, TV> where TK : notnull where TV : class
{
	private const int USED_THRESHOLD = 3;

	private bool EnableInternal = true;

	private int CapacityInternal;

	private float DecayRate;

	private readonly Dictionary<TK, HashSet<LruNode<TK, TV>>> Table = new Dictionary<TK, HashSet<LruNode<TK, TV>>>();

	private readonly WeakMap<TV, LruNode<TK, TV>> Cache = new WeakMap<TV, LruNode<TK, TV>>();

	private LruNode<TK, TV>? Head;

	private LruNode<TK, TV>? Tail;

	private int SizeInternal;

	private float HitCount;

	private float MissCount;

	private int UsedCount;

	private int ThresholdUsedCount;

	private readonly Func<TK, TV>? Creator;

	private readonly Action<TV>? Clearer;

	public bool Enable
	{
		get
		{
			return EnableInternal;
		}
		set
		{
			if (EnableInternal != value)
			{
				Clear();
			}
			EnableInternal = value;
		}
	}

	public int Size => SizeInternal;

	public int Capacity
	{
		get
		{
			return CapacityInternal;
		}
		set
		{
			if (value < 2)
			{
				Log.Instance.Error((ELogModule)8, (ELogAuthor)1, "容量必须大于 1", ("capacity", (object)value));
				return;
			}
			HitCount = HitCount / (float)CapacityInternal * (float)value;
			MissCount = MissCount / (float)CapacityInternal * (float)value;
			CapacityInternal = value;
			DecayRate = 1f - 1f / (float)value;
			while (SizeInternal > value)
			{
				RemoveTail();
			}
		}
	}

	public float HitRate
	{
		get
		{
			if (!(HitCount > 0f))
			{
				return 0f;
			}
			return HitCount / (HitCount + MissCount);
		}
	}

	public float UsedAvg
	{
		get
		{
			if (SizeInternal <= 0)
			{
				return 0f;
			}
			return (float)UsedCount / (float)SizeInternal;
		}
	}

	public float ThresholdUsedRate
	{
		get
		{
			if (SizeInternal <= 0)
			{
				return 0f;
			}
			return (float)ThresholdUsedCount / (float)SizeInternal;
		}
	}

	public Lru(int capacity, Func<TK, TV>? creator = null, Action<TV>? clearer = null)
	{
		Creator = creator;
		Clearer = clearer;
		if (Creator == null)
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)1, "创建器不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (capacity < 2)
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)1, "容量必须大于 1", ("capacity", (object)capacity));
			return;
		}
		CapacityInternal = capacity;
		DecayRate = 1f - 1f / (float)capacity;
	}

	public TV? Create(TK key)
	{
		if (Creator == null)
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)1, "创建器不存在", ("key", (object)key));
			return null;
		}
		TV val = Creator(key);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)1, "创建器创建对象为空", ("key", (object)key));
			return null;
		}
		LruNode<TK, TV> value = new LruNode<TK, TV>(key, val);
		Cache.Set(val, value);
		return val;
	}

	public TV? Get(TK key)
	{
		if (!EnableInternal || !LruConstants.IsLruEnabledGlobal)
		{
			return null;
		}
		if (!Table.TryGetValue(key, out HashSet<LruNode<TK, TV>> value))
		{
			return null;
		}
		LruNode<TK, TV> lruNode = null;
		using (HashSet<LruNode<TK, TV>>.Enumerator enumerator = value.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				lruNode = enumerator.Current;
			}
		}
		if (lruNode == null)
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)1, "存在键对应的节点集合，但集合为空", ("key", (object)key));
			HitCount *= DecayRate;
			MissCount = MissCount * DecayRate + 1f;
			return null;
		}
		if (value.Remove(lruNode) && value.Count == 0)
		{
			Table.Remove(key);
		}
		RemoveNode(lruNode);
		lruNode.Count++;
		HitCount = HitCount * DecayRate + 1f;
		MissCount *= DecayRate;
		return lruNode.Value;
	}

	public int GetCount(TK key)
	{
		if (!EnableInternal || !LruConstants.IsLruEnabledGlobal)
		{
			return 0;
		}
		if (!Table.TryGetValue(key, out HashSet<LruNode<TK, TV>> value))
		{
			return 0;
		}
		return value.Count;
	}

	public bool Put(TV value)
	{
		if (value == null)
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)1, "无效对象", ("value", (object)value));
			return false;
		}
		if (!EnableInternal || !LruConstants.IsLruEnabledGlobal)
		{
			Cache.Remove(value);
			return false;
		}
		if (!Cache.TryGetValue(value, out LruNode<TK, TV> value2))
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)1, "对象不在容器中", ("value", (object)value));
			return false;
		}
		AddToFront(value2);
		if (!Table.TryGetValue(value2.Key, out HashSet<LruNode<TK, TV>> value3))
		{
			value3 = new HashSet<LruNode<TK, TV>>();
			Table[value2.Key] = value3;
		}
		value3.Add(value2);
		if (SizeInternal > CapacityInternal)
		{
			RemoveTail();
		}
		return true;
	}

	public bool RemoveExternal(TV value)
	{
		if (value == null)
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)1, "无效对象", ("value", (object)value));
			return false;
		}
		Cache.Remove(value);
		return true;
	}

	public void Clear()
	{
		while (SizeInternal > 0)
		{
			RemoveTail();
		}
		Table.Clear();
		Head = null;
		Tail = null;
		HitCount = 0f;
		MissCount = 0f;
	}

	private void AddToFront(LruNode<TK, TV> node)
	{
		node.Prev = null;
		node.Next = Head;
		if (Head != null)
		{
			Head.Prev = node;
		}
		else
		{
			Tail = node;
		}
		Head = node;
		SizeInternal++;
		UsedCount += node.Count;
		if (node.Count >= 3)
		{
			ThresholdUsedCount++;
		}
	}

	private void RemoveNode(LruNode<TK, TV> node)
	{
		if (node.Prev != null)
		{
			node.Prev.Next = node.Next;
		}
		else
		{
			Head = node.Next;
		}
		if (node.Next != null)
		{
			node.Next.Prev = node.Prev;
		}
		else
		{
			Tail = node.Prev;
		}
		node.Prev = null;
		node.Next = null;
		SizeInternal--;
		UsedCount -= node.Count;
		if (node.Count >= 3)
		{
			ThresholdUsedCount--;
		}
	}

	private void RemoveTail()
	{
		if (Tail != null)
		{
			LruNode<TK, TV> tail = Tail;
			RemoveNode(tail);
			tail.Count = 0;
			TV value = tail.Value;
			if (Table.TryGetValue(tail.Key, out HashSet<LruNode<TK, TV>> value2) && value2.Remove(tail) && value2.Count == 0)
			{
				Table.Remove(tail.Key);
			}
			Cache.Remove(value);
			if (Clearer != null)
			{
				Clearer(value);
			}
		}
	}
}
