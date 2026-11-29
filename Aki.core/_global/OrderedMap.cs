using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

public sealed class OrderedMap<K, V> : IReadOnlyCollection<KeyValuePair<K, V>>, IEnumerable<KeyValuePair<K, V>>, IEnumerable
{
	private struct Entry
	{
		public K Key;

		public V Value;

		public int Handle;

		public readonly bool Alive => Handle >= 0;
	}

	private readonly struct IndexKey(K key) : IEquatable<IndexKey>
	{
		public readonly K Key = key;

		public bool Equals(IndexKey other)
		{
			return EqualityComparer<K>.Default.Equals(Key, other.Key);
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
			if (Key != null)
			{
				return EqualityComparer<K>.Default.GetHashCode(Key);
			}
			return 0;
		}
	}

	public struct Enumerator : IEnumerator<KeyValuePair<K, V>>, IEnumerator, IDisposable
	{
		private readonly OrderedMap<K, V> Owner;

		private readonly long Lease;

		private int IndexPos;

		private bool Done;

		private bool Exhausted;

		private bool HasCurrent;

		private KeyValuePair<K, V> CurrentPair;

		public readonly KeyValuePair<K, V> Current
		{
			get
			{
				if (Done || !Owner.IsLeaseActive(Lease) || Exhausted || !HasCurrent)
				{
					throw new InvalidOperationException("枚举器不在有效位置（未开始/已结束/已释放）");
				}
				return CurrentPair;
			}
		}

		readonly KeyValuePair<K, V> IEnumerator<KeyValuePair<K, V>>.Current => Current;

		readonly object? IEnumerator.Current => Current;

		internal Enumerator(OrderedMap<K, V> owner)
		{
			Owner = owner;
			Lease = owner.AcquireLease();
			IndexPos = -1;
			Done = false;
			Exhausted = false;
			HasCurrent = false;
			CurrentPair = default;
		}

		public bool MoveNext()
		{
			HasCurrent = false;
			CurrentPair = default;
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
			CurrentPair = new KeyValuePair<K, V>(entry.Key, entry.Value);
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
				CurrentPair = default;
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

	public bool IsIterating => IterateDepth > 0;

	public V this[K key]
	{
		get
		{
			if (!TryGetValue(key, out var value))
			{
				throw new KeyNotFoundException($"OrderedMap key 不存在: {key}");
			}
			return value;
		}
		set
		{
			Set(key, value);
		}
	}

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

	public OrderedMap()
	{
	}

	public OrderedMap(int capacity)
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

	public void Set(K key, V value)
	{
		TryInsert(key, value, overwrite: true);
	}

	public bool Add(K key, V value)
	{
		return TryInsert(key, value, overwrite: false);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private bool TryInsert(K key, V value, bool overwrite)
	{
		if (ShouldCompact)
		{
			TryCompact();
		}
		int count = Entries.Count;
		IndexKey key2 = new IndexKey(key);
		if ((count == Entries.Capacity || (FreeHandleHead < 0 && HandlePositions.Count == HandlePositions.Capacity)) && Index.TryGetValue(key2, out var value2))
		{
			if (overwrite)
			{
				CollectionsMarshal.AsSpan(Entries)[HandlePositions[value2]].Value = value;
			}
			return false;
		}
		PrepareEntryCapacity(count);
		ref int valueRefOrAddDefault = ref CollectionsMarshal.GetValueRefOrAddDefault(Index, key2, out var exists);
		if (exists)
		{
			if (overwrite)
			{
				CollectionsMarshal.AsSpan(Entries)[HandlePositions[valueRefOrAddDefault]].Value = value;
			}
			return false;
		}
		int num = AcquireHandle(count);
		Entries.Add(new Entry
		{
			Key = key,
			Value = value,
			Handle = num
		});
		valueRefOrAddDefault = num;
		return true;
	}

	public bool Remove(K key)
	{
		if (!Index.Remove(new IndexKey(key), out var value))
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
		reference.Key = default;
		reference.Value = default;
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
				reference.Key = default;
				reference.Value = default;
			}
		}
		DeadCount = count;
		ClearScanStart = count;
		Index.Clear();
	}

	public bool ContainsKey(K key)
	{
		return Index.ContainsKey(new IndexKey(key));
	}

	public bool TryGetValue(K key, out V value)
	{
		if (Index.TryGetValue(new IndexKey(key), out var value2))
		{
			value = CollectionsMarshal.AsSpan(Entries)[HandlePositions[value2]].Value;
			return true;
		}
		value = default;
		return false;
	}

	public void ForEach(Action<K, V> action)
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
					action(entry.Key, entry.Value);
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

	IEnumerator<KeyValuePair<K, V>> IEnumerable<KeyValuePair<K, V>>.GetEnumerator()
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
		throw new InvalidOperationException($"OrderedMap 索引与顺序存储不一致: position={position}, entries={Entries.Count}, count={Index.Count}");
	}

	[Conditional("UE_BUILD_DEBUG")]
	[Conditional("UE_BUILD_DEVELOPMENT")]
	[Conditional("UE_BUILD_TEST")]
	private void LogCompactionFailure(Exception exception)
	{
	}
}
