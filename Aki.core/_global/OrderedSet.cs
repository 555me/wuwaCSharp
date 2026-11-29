using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

public sealed class OrderedSet<T> : ICollection<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>
{
	private struct Entry
	{
		public T Item;

		public int Handle;

		public readonly bool Alive => Handle >= 0;
	}

	private readonly struct IndexKey(T item) : IEquatable<IndexKey>
	{
		public readonly T Item = item;

		public bool Equals(IndexKey other)
		{
			return EqualityComparer<T>.Default.Equals(Item, other.Item);
		}

		public override bool Equals(object? obj)
		{
			if (obj is IndexKey other)
			{
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			if (Item != null)
			{
				return EqualityComparer<T>.Default.GetHashCode(Item);
			}
			return 0;
		}
	}

	public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
	{
		private readonly OrderedSet<T> Owner;

		private readonly long Lease;

		private int IndexPos;

		private bool Done;

		private bool Exhausted;

		private bool HasCurrent;

		private T CurrentItem;

		public readonly T Current
		{
			get
			{
				if (Done || !Owner.IsLeaseActive(Lease) || Exhausted || !HasCurrent)
				{
					throw new InvalidOperationException("枚举器不在有效位置（未开始/已结束/已释放）");
				}
				return CurrentItem;
			}
		}

		readonly T IEnumerator<T>.Current => Current;

		readonly object? IEnumerator.Current => Current;

		internal Enumerator(OrderedSet<T> owner)
		{
			Owner = owner;
			Lease = owner.AcquireLease();
			IndexPos = -1;
			Done = false;
			Exhausted = false;
			HasCurrent = false;
			CurrentItem = default;
		}

		public bool MoveNext()
		{
			HasCurrent = false;
			CurrentItem = default;
			if (Done || !Owner.IsLeaseActive(Lease) || Exhausted)
			{
				return false;
			}
			List<Entry> entries = Owner.Entries;
			Entry entry;
			do
			{
				if (IndexPos >= entries.Count - 1)
				{
					Exhausted = true;
					return false;
				}
				IndexPos++;
				entry = entries[IndexPos];
			}
			while (!entry.Alive);
			CurrentItem = entry.Item;
			HasCurrent = true;
			return true;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}

		public void Dispose()
		{
			if (!Done)
			{
				Done = true;
				HasCurrent = false;
				CurrentItem = default;
				Owner.ReleaseLease(Lease);
			}
		}
	}

	private List<Entry> Entries = new List<Entry>();

	private readonly Dictionary<IndexKey, int> Index = new Dictionary<IndexKey, int>();

	private readonly List<int> HandlePositions = new List<int>();

	private int FreeHandleHead = -1;

	private int DeadCount;

	private int ClearScanStart;

	private int IterateDepth;

	private long PrimaryLease;

	private List<long>? AdditionalLeases;

	private long LeaseCounter;

	public int Count => Index.Count;

	public bool IsReadOnly => false;

	public bool IsIterating => IterateDepth > 0;

	private bool ShouldCompact
	{
		get
		{
			if (IterateDepth == 0 && DeadCount >= 8)
			{
				return DeadCount * 2 >= Entries.Count;
			}
			return false;
		}
	}

	public OrderedSet()
	{
	}

	public OrderedSet(int capacity)
	{
		EnsureCapacity(capacity);
	}

	public int EnsureCapacity(int capacity)
	{
		if (capacity < 0)
		{
			throw new ArgumentOutOfRangeException("capacity");
		}
		Index.EnsureCapacity(capacity);
		HandlePositions.EnsureCapacity(capacity);
		return Entries.EnsureCapacity(capacity);
	}

	public static void WarmUp()
	{
		OrderedSet<T> orderedSet = new OrderedSet<T>();
		orderedSet.Add(default);
		orderedSet.Remove(default);
	}

	private long AcquireLease()
	{
		long num = ++LeaseCounter;
		if (PrimaryLease == 0L)
		{
			PrimaryLease = num;
		}
		else
		{
			(AdditionalLeases ?? (AdditionalLeases = new List<long>())).Add(num);
		}
		IterateDepth++;
		return num;
	}

	private bool ReleaseLease(long lease)
	{
		if (PrimaryLease == lease)
		{
			int num = (AdditionalLeases?.Count ?? 0) - 1;
			if (num >= 0)
			{
				PrimaryLease = AdditionalLeases[num];
				AdditionalLeases.RemoveAt(num);
			}
			else
			{
				PrimaryLease = 0L;
			}
		}
		else
		{
			int num2 = (AdditionalLeases?.Count ?? 0) - 1;
			int num3 = ((num2 >= 0) ? AdditionalLeases.LastIndexOf(lease) : (-1));
			if (num3 < 0)
			{
				return false;
			}
			AdditionalLeases[num3] = AdditionalLeases[num2];
			AdditionalLeases.RemoveAt(num2);
		}
		IterateDepth--;
		if (IterateDepth == 0 && ShouldCompact)
		{
			TryCompact();
		}
		return true;
	}

	private bool IsLeaseActive(long lease)
	{
		if (PrimaryLease != lease)
		{
			List<long>? additionalLeases = AdditionalLeases;
			if (additionalLeases == null)
			{
				return false;
			}
			return additionalLeases.LastIndexOf(lease) >= 0;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Add(T item)
	{
		if (ShouldCompact)
		{
			TryCompact();
		}
		int count = Entries.Count;
		IndexKey key = new IndexKey(item);
		if ((count == Entries.Capacity || (FreeHandleHead < 0 && HandlePositions.Count == HandlePositions.Capacity)) && Index.ContainsKey(key))
		{
			return false;
		}
		PrepareEntryCapacity(count);
		ref int valueRefOrAddDefault = ref CollectionsMarshal.GetValueRefOrAddDefault(Index, key, out var exists);
		if (exists)
		{
			return false;
		}
		int num = AcquireHandle(count);
		Entries.Add(new Entry
		{
			Item = item,
			Handle = num
		});
		valueRefOrAddDefault = num;
		return true;
	}

	void ICollection<T>.Add(T item)
	{
		Add(item);
	}

	public bool Remove(T item)
	{
		if (!Index.Remove(new IndexKey(item), out var value))
		{
			return false;
		}
		if ((uint)value >= (uint)HandlePositions.Count)
		{
			ThrowInvalidEntry(-1);
		}
		int num = HandlePositions[value];
		if ((uint)num >= (uint)Entries.Count || Entries[num].Handle != value)
		{
			ThrowInvalidEntry(num);
		}
		ref Entry reference = ref CollectionsMarshal.AsSpan(Entries)[num];
		if (!reference.Alive)
		{
			ThrowInvalidEntry(num);
		}
		ReleaseHandle(value);
		reference.Handle = -1;
		reference.Item = default;
		DeadCount++;
		if (ShouldCompact)
		{
			TryCompact();
		}
		return true;
	}

	public void Clear()
	{
		if (IterateDepth == 0)
		{
			Entries.Clear();
			Index.Clear();
			HandlePositions.Clear();
			FreeHandleHead = -1;
			DeadCount = 0;
			ClearScanStart = 0;
			return;
		}
		int count = Entries.Count;
		Span<Entry> span = CollectionsMarshal.AsSpan(Entries);
		for (int i = ClearScanStart; i < count; i++)
		{
			ref Entry reference = ref span[i];
			if (reference.Alive)
			{
				ReleaseHandle(reference.Handle);
				reference.Handle = -1;
				reference.Item = default;
			}
		}
		DeadCount = count;
		ClearScanStart = count;
		Index.Clear();
	}

	public bool Contains(T item)
	{
		return Index.ContainsKey(new IndexKey(item));
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		if (arrayIndex < 0 || arrayIndex > array.Length)
		{
			throw new ArgumentOutOfRangeException("arrayIndex");
		}
		if (array.Length - arrayIndex < Count)
		{
			throw new ArgumentException("目标数组空间不足", "array");
		}
		Span<Entry> span = CollectionsMarshal.AsSpan(Entries);
		for (int i = 0; i < span.Length; i++)
		{
			ref Entry reference = ref span[i];
			if (reference.Alive)
			{
				array[arrayIndex++] = reference.Item;
			}
		}
	}

	public void ForEach(Action<T> action)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		IterateDepth++;
		try
		{
			List<Entry> entries = Entries;
			for (int i = 0; i < entries.Count; i++)
			{
				Entry entry = entries[i];
				if (entry.Alive)
				{
					action(entry.Item);
				}
			}
		}
		finally
		{
			if (--IterateDepth == 0 && ShouldCompact)
			{
				TryCompact();
			}
		}
	}

	private void Compact()
	{
		Span<Entry> span = CollectionsMarshal.AsSpan(Entries);
		for (int i = 0; i < span.Length; i++)
		{
			ref Entry reference = ref span[i];
			if (reference.Alive && ((uint)reference.Handle >= (uint)HandlePositions.Count || HandlePositions[reference.Handle] != i))
			{
				ThrowInvalidEntry(i);
			}
		}
		int num = 0;
		for (int j = 0; j < span.Length; j++)
		{
			Entry entry = span[j];
			if (entry.Alive)
			{
				if (num != j)
				{
					span[num] = entry;
				}
				HandlePositions[entry.Handle] = num++;
			}
		}
		if (num < Entries.Count)
		{
			Entries.RemoveRange(num, Entries.Count - num);
		}
		DeadCount = 0;
		ClearScanStart = 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void PrepareEntryCapacity(int position)
	{
		Entries.EnsureCapacity(position + 1);
		if (FreeHandleHead < 0)
		{
			HandlePositions.EnsureCapacity(HandlePositions.Count + 1);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private int AcquireHandle(int position)
	{
		if (FreeHandleHead >= 0)
		{
			int freeHandleHead = FreeHandleHead;
			FreeHandleHead = -HandlePositions[freeHandleHead] - 2;
			HandlePositions[freeHandleHead] = position;
			return freeHandleHead;
		}
		HandlePositions.Add(position);
		return HandlePositions.Count - 1;
	}

	private void ReleaseHandle(int handle)
	{
		HandlePositions[handle] = -FreeHandleHead - 2;
		FreeHandleHead = handle;
	}

	private void TryCompact()
	{
		try
		{
			Compact();
		}
		catch (Exception)
		{
		}
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new Enumerator(this);
	}

	[Conditional("UE_BUILD_DEBUG")]
	[Conditional("UE_BUILD_DEVELOPMENT")]
	[Conditional("UE_BUILD_TEST")]
	private void LogInvariantViolation(string reason, int position)
	{
	}

	[DoesNotReturn]
	private void ThrowInvalidEntry(int position)
	{
		throw new InvalidOperationException($"OrderedSet 索引与顺序存储不一致: position={position}, entries={Entries.Count}, count={Index.Count}");
	}

	[Conditional("UE_BUILD_DEBUG")]
	[Conditional("UE_BUILD_DEVELOPMENT")]
	[Conditional("UE_BUILD_TEST")]
	private void LogCompactionFailure(Exception exception)
	{
	}
}
