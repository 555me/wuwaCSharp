using System.Collections.Generic;

public class TrimLru<TK, TV> where TV : class
{
	private const int USED_THRESHOLD = 3;

	private bool EnableInternal = true;

	private int CapacityInternal;

	private float DecayRate;

	private readonly Dictionary<TK, TrimLruNode<TK, TV>> Table = new Dictionary<TK, TrimLruNode<TK, TV>>();

	private TrimLruNode<TK, TV>? Head;

	private TrimLruNode<TK, TV>? Tail;

	private int SizeInternal;

	private float HitCount;

	private float MissCount;

	private int UsedCount;

	private int ThresholdUsedCount;

	private readonly bool AllowEmpty;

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
			DecayRate = 1f - 1f / (float)value;
			HitCount = HitCount / (float)CapacityInternal * (float)value;
			MissCount = MissCount / (float)CapacityInternal * (float)value;
			CapacityInternal = value;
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

	public TrimLru(int capacity, bool allowEmpty = false)
	{
		AllowEmpty = allowEmpty;
		if (capacity < 2)
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)1, "容量必须大于 1", ("capacity", (object)capacity));
			return;
		}
		CapacityInternal = capacity;
		DecayRate = 1f - 1f / (float)capacity;
	}

	public TV? Get(TK key)
	{
		if (!EnableInternal)
		{
			return null;
		}
		if (!Table.TryGetValue(key, out TrimLruNode<TK, TV> value))
		{
			HitCount *= DecayRate;
			MissCount = MissCount * DecayRate + 1f;
			return null;
		}
		RemoveNode(value);
		value.Count++;
		AddToFront(value);
		HitCount = HitCount * DecayRate + (float)value.Size;
		MissCount *= DecayRate;
		return value.Value;
	}

	public bool Put(TK key, TV value, int size = 1)
	{
		if (key == null)
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)1, "无效键", ("key", (object)key));
			return false;
		}
		if (Table.ContainsKey(key))
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)1, "键已存在", ("key", (object)key));
			return false;
		}
		if (!AllowEmpty && value == null)
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)1, "无效对象", ("value", (object)value));
			return false;
		}
		if (!EnableInternal)
		{
			return false;
		}
		TrimLruNode<TK, TV> trimLruNode = new TrimLruNode<TK, TV>(key, value, size);
		Table[key] = trimLruNode;
		AddToFront(trimLruNode);
		while (SizeInternal > CapacityInternal)
		{
			RemoveTail();
		}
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

	private void AddToFront(TrimLruNode<TK, TV> node)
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
		SizeInternal += node.Size;
		UsedCount += node.Count * node.Size;
		if (node.Count >= 3)
		{
			ThresholdUsedCount += node.Count * node.Size;
		}
	}

	private void RemoveNode(TrimLruNode<TK, TV> node)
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
		SizeInternal -= node.Size;
		UsedCount -= node.Count * node.Size;
		if (node.Count >= 3)
		{
			ThresholdUsedCount -= node.Count * node.Size;
		}
	}

	private void RemoveTail()
	{
		if (Tail != null)
		{
			TrimLruNode<TK, TV> tail = Tail;
			RemoveNode(tail);
			tail.Count = 0;
			Table.Remove(tail.Key);
		}
	}
}
