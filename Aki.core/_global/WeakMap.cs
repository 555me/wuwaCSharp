using System;
using System.Runtime;
using System.Runtime.CompilerServices;

public sealed class WeakMap<TKey, TValue> : WeakMapBase where TKey : class
{
	private struct Entry
	{
		public DependentHandle Handle;

		public int HashCode;

		public int Next;
	}

	private const int InitialCapacity = 8;

	private int[] Buckets;

	private Entry[] Entries;

	private int Count;

	private int FreeList = -1;

	private int FreeCount;

	public WeakMap()
	{
		Buckets = new int[8];
		Entries = new Entry[8];
		Array.Fill(Buckets, -1);
	}

	~WeakMap()
	{
		int i = 0;
		for (; i < Count; i++)
		{
			if (Entries[i].Handle.IsAllocated)
			{
				Entries[i].Handle.Dispose();
			}
		}
	}

	public void Set(TKey key, TValue value)
	{
		int hashCode = RuntimeHelpers.GetHashCode(key);
		for (int num = Buckets[hashCode & (Buckets.Length - 1)]; num >= 0; num = Entries[num].Next)
		{
			ref Entry reference = ref Entries[num];
			if (reference.HashCode == hashCode && reference.Handle.Target == key)
			{
				reference.Handle.Dependent = value;
				return;
			}
		}
		int num2 = TakeSlot();
		ref Entry reference2 = ref Entries[num2];
		reference2.HashCode = hashCode;
		reference2.Handle = new DependentHandle(key, value);
		int num3 = hashCode & (Buckets.Length - 1);
		reference2.Next = Buckets[num3];
		Buckets[num3] = num2;
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		int hashCode = RuntimeHelpers.GetHashCode(key);
		for (int num = Buckets[hashCode & (Buckets.Length - 1)]; num >= 0; num = Entries[num].Next)
		{
			ref Entry reference = ref Entries[num];
			if (reference.HashCode == hashCode)
			{
				var (obj, obj2) = reference.Handle.TargetAndDependent;
				if (obj == key)
				{
					value = (TValue)obj2;
					return true;
				}
			}
		}
		value = default;
		return false;
	}

	public bool Has(TKey key)
	{
		TValue value;
		return TryGetValue(key, out value);
	}

	public bool Remove(TKey key)
	{
		int hashCode = RuntimeHelpers.GetHashCode(key);
		int num = hashCode & (Buckets.Length - 1);
		int num2 = -1;
		int num3 = Buckets[num];
		while (num3 >= 0)
		{
			ref Entry reference = ref Entries[num3];
			int next = reference.Next;
			if (reference.HashCode == hashCode && reference.Handle.Target == key)
			{
				if (num2 < 0)
				{
					Buckets[num] = next;
				}
				else
				{
					Entries[num2].Next = next;
				}
				reference.Handle.Dispose();
				reference.Handle = default;
				reference.Next = FreeList;
				FreeList = num3;
				FreeCount++;
				return true;
			}
			num2 = num3;
			num3 = next;
		}
		return false;
	}

	public void Clear()
	{
		for (int i = 0; i < Count; i++)
		{
			ref Entry reference = ref Entries[i];
			if (reference.Handle.IsAllocated)
			{
				reference.Handle.Dispose();
				reference.Handle = default;
			}
		}
		Array.Fill(Buckets, -1);
		Count = 0;
		FreeList = -1;
		FreeCount = 0;
	}

	public void TrimExcess()
	{
		Reindex(Entries.Length);
	}

	private int TakeSlot()
	{
		if (FreeList < 0 && Count >= Entries.Length)
		{
			Reindex(Entries.Length);
			if (FreeCount < Entries.Length / 4)
			{
				Reindex(Entries.Length * 2);
			}
		}
		if (FreeList >= 0)
		{
			int freeList = FreeList;
			FreeList = Entries[freeList].Next;
			FreeCount--;
			return freeList;
		}
		return Count++;
	}

	private void Reindex(int capacity)
	{
		if (capacity != Entries.Length)
		{
			Array.Resize(ref Entries, capacity);
		}
		Buckets = new int[capacity];
		Array.Fill(Buckets, -1);
		FreeList = -1;
		FreeCount = 0;
		for (int i = 0; i < Count; i++)
		{
			ref Entry reference = ref Entries[i];
			if (reference.Handle.IsAllocated && reference.Handle.Target != null)
			{
				int num = reference.HashCode & (capacity - 1);
				reference.Next = Buckets[num];
				Buckets[num] = i;
				continue;
			}
			if (reference.Handle.IsAllocated)
			{
				reference.Handle.Dispose();
				reference.Handle = default;
			}
			reference.Next = FreeList;
			FreeList = i;
			FreeCount++;
		}
	}
}
