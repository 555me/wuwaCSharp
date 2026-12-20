using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

public sealed class WeakSet<T> : WeakSetBase where T : class
{
	private struct Entry
	{
		public GCHandle Handle;

		public int HashCode;

		public int Next;
	}

	private const int InitialCapacity = 8;

	private int[] Buckets;

	private Entry[] Entries;

	private int Count;

	private int FreeList = -1;

	private int FreeCount;

	public WeakSet()
	{
		Buckets = new int[8];
		Entries = new Entry[8];
		Array.Fill(Buckets, -1);
	}

	~WeakSet()
	{
		int i = 0;
		for (; i < Count; i++)
		{
			if (Entries[i].Handle.IsAllocated)
			{
				Entries[i].Handle.Free();
			}
		}
	}

	public bool Add(T value)
	{
		int hashCode = RuntimeHelpers.GetHashCode(value);
		for (int num = Buckets[hashCode & (Buckets.Length - 1)]; num >= 0; num = Entries[num].Next)
		{
			ref Entry reference = ref Entries[num];
			if (reference.HashCode == hashCode && reference.Handle.Target == value)
			{
				return false;
			}
		}
		int num2 = TakeSlot();
		ref Entry reference2 = ref Entries[num2];
		reference2.HashCode = hashCode;
		if (reference2.Handle.IsAllocated)
		{
			reference2.Handle.Target = value;
		}
		else
		{
			reference2.Handle = GCHandle.Alloc(value, GCHandleType.Weak);
		}
		int num3 = hashCode & (Buckets.Length - 1);
		reference2.Next = Buckets[num3];
		Buckets[num3] = num2;
		return true;
	}

	public bool Has(T value)
	{
		int hashCode = RuntimeHelpers.GetHashCode(value);
		for (int num = Buckets[hashCode & (Buckets.Length - 1)]; num >= 0; num = Entries[num].Next)
		{
			ref Entry reference = ref Entries[num];
			if (reference.HashCode == hashCode && reference.Handle.Target == value)
			{
				return true;
			}
		}
		return false;
	}

	public bool Remove(T value)
	{
		int hashCode = RuntimeHelpers.GetHashCode(value);
		int num = hashCode & (Buckets.Length - 1);
		int num2 = -1;
		int num3 = Buckets[num];
		while (num3 >= 0)
		{
			ref Entry reference = ref Entries[num3];
			int next = reference.Next;
			if (reference.HashCode == hashCode && reference.Handle.Target == value)
			{
				if (num2 < 0)
				{
					Buckets[num] = next;
				}
				else
				{
					Entries[num2].Next = next;
				}
				reference.Handle.Target = null;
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
				reference.Handle.Free();
				reference.Handle = default;
			}
		}
		Array.Fill(Buckets, -1);
		Count = 0;
		FreeList = -1;
		FreeCount = 0;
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
			}
			else
			{
				reference.Next = FreeList;
				FreeList = i;
				FreeCount++;
			}
		}
	}
}
