using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

public static class NoLinq
{
	private abstract class DeferredIterator<T> : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable
	{
		private readonly int threadId = Environment.CurrentManagedThreadId;

		protected int state;

		protected T current;

		public T Current => current;

		object? IEnumerator.Current => Current;

		protected abstract DeferredIterator<T> Clone();

		internal virtual IEnumerable<TOut> Select<TOut>(Func<T, TOut> selector)
		{
			return new EnumerableSelectIterator<T, TOut>(this, selector);
		}

		public IEnumerator<T> GetEnumerator()
		{
			DeferredIterator<T> obj = ((state == 0 && threadId == Environment.CurrentManagedThreadId) ? this : Clone());
			obj.state = 1;
			return obj;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public abstract bool MoveNext();

		internal virtual int GetCount(bool onlyIfCheap)
		{
			if (onlyIfCheap)
			{
				return -1;
			}
			int num = 0;
			using IEnumerator<T> enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				_ = enumerator.Current;
				num = checked(num + 1);
			}
			return num;
		}

		internal virtual T TryGetFirst(out bool found)
		{
			using IEnumerator<T> enumerator = GetEnumerator();
			if (enumerator.MoveNext())
			{
				found = true;
				return enumerator.Current;
			}
			found = false;
			return default;
		}

		public virtual void Dispose()
		{
			current = default;
			state = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	private abstract class FilteredIterator<T> : DeferredIterator<T>
	{
		internal override IEnumerable<TOut> Select<TOut>(Func<T, TOut> selector)
		{
			return new WhereSelectIterator<T, TOut>(this, selector);
		}

		internal virtual TOut TryGetFirst<TOut>(Func<T, TOut> selector, out bool found)
		{
			T arg = TryGetFirst(out found);
			if (!found)
			{
				return default;
			}
			return selector(arg);
		}

		internal abstract FilteredIterator<T> Where(Func<T, bool> predicate);

		internal abstract List<T> ToList();

		internal abstract T[] ToArray();

		internal abstract List<TOut> SelectToList<TOut>(Func<T, TOut> selector);

		internal abstract TOut[] SelectToArray<TOut>(Func<T, TOut> selector);
	}

	private abstract class ProjectedIterator<T> : DeferredIterator<T>
	{
		internal abstract List<T> ToList();

		internal abstract T[] ToArray();
	}

	private sealed class ArrayWhereIterator<T>(T[] source, Func<T, bool> predicate) : FilteredIterator<T>
	{
		protected override DeferredIterator<T> Clone()
		{
			return new ArrayWhereIterator<T>(source, predicate);
		}

		internal override FilteredIterator<T> Where(Func<T, bool> next)
		{
			return new ArrayWhereIterator<T>(source, (T item) => predicate(item) && next(item));
		}

		internal override List<T> ToList()
		{
			return WhereToList(source, predicate);
		}

		internal override T[] ToArray()
		{
			return WhereSpanToArray(source, predicate);
		}

		internal override T TryGetFirst(out bool found)
		{
			return TryGetFirstWhere(source, predicate, out found);
		}

		internal override List<TOut> SelectToList<TOut>(Func<T, TOut> selector)
		{
			return WhereSelectToList(source, predicate, selector);
		}

		internal override TOut[] SelectToArray<TOut>(Func<T, TOut> selector)
		{
			return WhereSelectToArray(source, predicate, selector);
		}

		public override bool MoveNext()
		{
			int num = state - 1;
			while ((uint)num < (uint)source.Length)
			{
				T arg = source[num++];
				state = num + 1;
				if (predicate(arg))
				{
					current = arg;
					return true;
				}
			}
			Dispose();
			return false;
		}
	}

	private sealed class ListWhereIterator<T>(List<T> source, Func<T, bool> predicate) : FilteredIterator<T>
	{
		private List<T>.Enumerator enumerator;

		protected override DeferredIterator<T> Clone()
		{
			return new ListWhereIterator<T>(source, predicate);
		}

		internal override T TryGetFirst(out bool found)
		{
			return TryGetFirstWhere(CollectionsMarshal.AsSpan(source), predicate, out found);
		}

		internal override FilteredIterator<T> Where(Func<T, bool> next)
		{
			return new ListWhereIterator<T>(source, (T item) => predicate(item) && next(item));
		}

		internal override List<T> ToList()
		{
			return WhereToList(source, predicate);
		}

		internal override T[] ToArray()
		{
			return WhereSpanToArray(CollectionsMarshal.AsSpan(source), predicate);
		}

		internal override List<TOut> SelectToList<TOut>(Func<T, TOut> selector)
		{
			return WhereSelectToList(source, predicate, selector);
		}

		internal override TOut[] SelectToArray<TOut>(Func<T, TOut> selector)
		{
			return WhereSelectToArray(source, predicate, selector);
		}

		public override bool MoveNext()
		{
			if (state == 1)
			{
				enumerator = source.GetEnumerator();
				state = 2;
			}
			if (state == 2)
			{
				while (enumerator.MoveNext())
				{
					T arg = enumerator.Current;
					if (predicate(arg))
					{
						current = arg;
						return true;
					}
				}
			}
			Dispose();
			return false;
		}

		public override void Dispose()
		{
			enumerator.Dispose();
			enumerator = default;
			base.Dispose();
		}
	}

	private sealed class EnumerableWhereIterator<T>(IEnumerable<T> source, Func<T, bool> predicate) : FilteredIterator<T>
	{
		private IEnumerator<T>? enumerator;

		protected override DeferredIterator<T> Clone()
		{
			return new EnumerableWhereIterator<T>(source, predicate);
		}

		internal override TOut TryGetFirst<TOut>(Func<T, TOut> selector, out bool found)
		{
			foreach (T item in source)
			{
				if (predicate(item))
				{
					found = true;
					return selector(item);
				}
			}
			found = false;
			return default;
		}

		internal override T TryGetFirst(out bool found)
		{
			foreach (T item in source)
			{
				if (predicate(item))
				{
					found = true;
					return item;
				}
			}
			found = false;
			return default;
		}

		internal override FilteredIterator<T> Where(Func<T, bool> next)
		{
			return new EnumerableWhereIterator<T>(source, (T item) => predicate(item) && next(item));
		}

		internal override List<T> ToList()
		{
			return WhereToList(source, predicate);
		}

		internal override T[] ToArray()
		{
			return WhereToArray(source, predicate);
		}

		internal override List<TOut> SelectToList<TOut>(Func<T, TOut> selector)
		{
			return WhereSelectToList(source, predicate, selector);
		}

		internal override TOut[] SelectToArray<TOut>(Func<T, TOut> selector)
		{
			return WhereSelectToArray(source, predicate, selector);
		}

		public override bool MoveNext()
		{
			if (state == 1)
			{
				enumerator = source.GetEnumerator();
				state = 2;
			}
			if (state == 2)
			{
				while (enumerator.MoveNext())
				{
					T arg = enumerator.Current;
					if (predicate(arg))
					{
						current = arg;
						return true;
					}
				}
			}
			Dispose();
			return false;
		}

		public override void Dispose()
		{
			enumerator?.Dispose();
			enumerator = null;
			base.Dispose();
		}
	}

	private sealed class WhereSelectIterator<TIn, TOut>(FilteredIterator<TIn> source, Func<TIn, TOut> selector) : ProjectedIterator<TOut>
	{
		private IEnumerator<TIn>? enumerator;

		protected override DeferredIterator<TOut> Clone()
		{
			return new WhereSelectIterator<TIn, TOut>(source, selector);
		}

		internal override IEnumerable<TNext> Select<TNext>(Func<TOut, TNext> next)
		{
			return new WhereSelectIterator<TIn, TNext>(source, (TIn item) => next(selector(item)));
		}

		internal override TOut TryGetFirst(out bool found)
		{
			return source.TryGetFirst(selector, out found);
		}

		internal override List<TOut> ToList()
		{
			return source.SelectToList(selector);
		}

		internal override TOut[] ToArray()
		{
			return source.SelectToArray(selector);
		}

		public override bool MoveNext()
		{
			if (state == 1)
			{
				enumerator = source.GetEnumerator();
				state = 2;
			}
			if (state == 2 && enumerator.MoveNext())
			{
				current = selector(enumerator.Current);
				return true;
			}
			Dispose();
			return false;
		}

		public override void Dispose()
		{
			enumerator?.Dispose();
			enumerator = null;
			base.Dispose();
		}
	}

	private sealed class ArraySelectIterator<TIn, TOut>(TIn[] source, Func<TIn, TOut> selector) : ProjectedIterator<TOut>
	{
		protected override DeferredIterator<TOut> Clone()
		{
			return new ArraySelectIterator<TIn, TOut>(source, selector);
		}

		internal override IEnumerable<TNext> Select<TNext>(Func<TOut, TNext> next)
		{
			return new ArraySelectIterator<TIn, TNext>(source, (TIn item) => next(selector(item)));
		}

		internal override int GetCount(bool onlyIfCheap)
		{
			if (!onlyIfCheap)
			{
				TIn[] array = source;
				foreach (TIn arg in array)
				{
					selector(arg);
				}
			}
			return source.Length;
		}

		internal override TOut TryGetFirst(out bool found)
		{
			found = source.Length != 0;
			if (!found)
			{
				return default;
			}
			return selector(source[0]);
		}

		internal override List<TOut> ToList()
		{
			return SelectArrayToList(source, selector);
		}

		internal override TOut[] ToArray()
		{
			return SelectToArray(source, selector);
		}

		public override bool MoveNext()
		{
			int num = state - 1;
			if ((uint)num < (uint)source.Length)
			{
				state++;
				current = selector(source[num]);
				return true;
			}
			Dispose();
			return false;
		}
	}

	private sealed class ListSelectIterator<TIn, TOut>(List<TIn> source, Func<TIn, TOut> selector) : ProjectedIterator<TOut>
	{
		private List<TIn>.Enumerator enumerator;

		protected override DeferredIterator<TOut> Clone()
		{
			return new ListSelectIterator<TIn, TOut>(source, selector);
		}

		internal override IEnumerable<TNext> Select<TNext>(Func<TOut, TNext> next)
		{
			return new ListSelectIterator<TIn, TNext>(source, (TIn item) => next(selector(item)));
		}

		internal override int GetCount(bool onlyIfCheap)
		{
			int count = source.Count;
			if (!onlyIfCheap)
			{
				for (int i = 0; i < count; i++)
				{
					selector(source[i]);
				}
			}
			return count;
		}

		internal override TOut TryGetFirst(out bool found)
		{
			found = source.Count != 0;
			if (!found)
			{
				return default;
			}
			return selector(source[0]);
		}

		internal override List<TOut> ToList()
		{
			return SelectListToList(source, selector);
		}

		internal override TOut[] ToArray()
		{
			return SelectToArray(source, selector);
		}

		public override bool MoveNext()
		{
			if (state == 1)
			{
				enumerator = source.GetEnumerator();
				state = 2;
			}
			if (state == 2 && enumerator.MoveNext())
			{
				current = selector(enumerator.Current);
				return true;
			}
			Dispose();
			return false;
		}

		public override void Dispose()
		{
			enumerator.Dispose();
			enumerator = default;
			base.Dispose();
		}
	}

	private sealed class EnumerableSelectIterator<TIn, TOut>(IEnumerable<TIn> source, Func<TIn, TOut> selector) : ProjectedIterator<TOut>
	{
		private IEnumerator<TIn>? enumerator;

		protected override DeferredIterator<TOut> Clone()
		{
			return new EnumerableSelectIterator<TIn, TOut>(source, selector);
		}

		internal override IEnumerable<TNext> Select<TNext>(Func<TOut, TNext> next)
		{
			return new EnumerableSelectIterator<TIn, TNext>(source, (TIn item) => next(selector(item)));
		}

		internal override List<TOut> ToList()
		{
			return SelectToList(source, selector);
		}

		internal override TOut[] ToArray()
		{
			return SelectToArray(source, selector);
		}

		internal override int GetCount(bool onlyIfCheap)
		{
			if (!onlyIfCheap || !(source is DeferredIterator<TIn> deferredIterator))
			{
				return base.GetCount(onlyIfCheap);
			}
			return deferredIterator.GetCount(onlyIfCheap: true);
		}

		internal override TOut TryGetFirst(out bool found)
		{
			if (source is DeferredIterator<TIn> deferredIterator)
			{
				TIn arg = deferredIterator.TryGetFirst(out found);
				if (!found)
				{
					return default;
				}
				return selector(arg);
			}
			using IEnumerator<TIn> enumerator = source.GetEnumerator();
			if (enumerator.MoveNext())
			{
				found = true;
				return selector(enumerator.Current);
			}
			found = false;
			return default;
		}

		public override bool MoveNext()
		{
			if (state == 1)
			{
				enumerator = source.GetEnumerator();
				state = 2;
			}
			if (state == 2 && enumerator.MoveNext())
			{
				current = selector(enumerator.Current);
				return true;
			}
			Dispose();
			return false;
		}

		public override void Dispose()
		{
			enumerator?.Dispose();
			enumerator = null;
			base.Dispose();
		}
	}

	private sealed class IListSelectIterator<TIn, TOut>(IList<TIn> source, Func<TIn, TOut> selector) : ProjectedIterator<TOut>
	{
		private IEnumerator<TIn>? enumerator;

		protected override DeferredIterator<TOut> Clone()
		{
			return new IListSelectIterator<TIn, TOut>(source, selector);
		}

		internal override IEnumerable<TNext> Select<TNext>(Func<TOut, TNext> next)
		{
			return new IListSelectIterator<TIn, TNext>(source, (TIn item) => next(selector(item)));
		}

		internal override int GetCount(bool onlyIfCheap)
		{
			int count = source.Count;
			if (!onlyIfCheap)
			{
				for (int i = 0; i < count; i++)
				{
					selector(source[i]);
				}
			}
			return count;
		}

		internal override TOut TryGetFirst(out bool found)
		{
			found = source.Count != 0;
			if (!found)
			{
				return default;
			}
			return selector(source[0]);
		}

		internal override List<TOut> ToList()
		{
			int count = source.Count;
			List<TOut> list = new List<TOut>(count);
			for (int i = 0; i < count; i++)
			{
				list.Add(selector(source[i]));
			}
			return list;
		}

		internal override TOut[] ToArray()
		{
			int count = source.Count;
			if (count == 0)
			{
				return Array.Empty<TOut>();
			}
			TOut[] array = new TOut[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = selector(source[i]);
			}
			return array;
		}

		public override bool MoveNext()
		{
			if (state == 1)
			{
				enumerator = source.GetEnumerator();
				state = 2;
			}
			if (state == 2 && enumerator.MoveNext())
			{
				current = selector(enumerator.Current);
				return true;
			}
			Dispose();
			return false;
		}

		public override void Dispose()
		{
			enumerator?.Dispose();
			enumerator = null;
			base.Dispose();
		}
	}

	private sealed class DistinctQuery<T>(IEnumerable<T> source) : DeferredIterator<T>
	{
		private IEnumerator<T>? enumerator;

		private HashSet<T>? seen;

		protected override DeferredIterator<T> Clone()
		{
			return new DistinctQuery<T>(source);
		}

		internal override T TryGetFirst(out bool found)
		{
			return NoLinq.TryGetFirst(source, out found);
		}

		internal List<T> ToList()
		{
			return new List<T>(new HashSet<T>(source));
		}

		internal T[] ToArray()
		{
			return NoLinq.ToArray((IEnumerable<T>)new HashSet<T>(source));
		}

		public override bool MoveNext()
		{
			if (state == 1)
			{
				enumerator = source.GetEnumerator();
				if (!enumerator.MoveNext())
				{
					Dispose();
					return false;
				}
				current = enumerator.Current;
				seen = new HashSet<T>(7);
				seen.Add(current);
				state = 2;
				return true;
			}
			if (state == 2)
			{
				while (enumerator.MoveNext())
				{
					T item = enumerator.Current;
					if (seen.Add(item))
					{
						current = item;
						return true;
					}
				}
			}
			Dispose();
			return false;
		}

		public override void Dispose()
		{
			enumerator?.Dispose();
			enumerator = null;
			seen = null;
			base.Dispose();
		}
	}

	private sealed class GroupLookup<TKey, T>
	{
		private readonly IEqualityComparer<TKey> comparer = EqualityComparer<TKey>.Default;

		private Group<TKey, T>?[] buckets = new Group<TKey, T>[7];

		private int groupCount;

		internal Group<TKey, T>? Last;

		internal int ItemCount;

		internal void Add(TKey key, T item)
		{
			int num = ((key != null) ? (comparer.GetHashCode(key) & 0x7FFFFFFF) : 0);
			int num2 = num % buckets.Length;
			checked
			{
				for (Group<TKey, T> obj = buckets[num2]; obj != null; obj = obj.HashNext)
				{
					if (obj.HashCode == num && comparer.Equals(obj.Key, key))
					{
						obj.Add(item);
						ItemCount++;
						return;
					}
				}
			}
			if (groupCount == buckets.Length)
			{
				Resize();
				num2 = num % buckets.Length;
			}
			Group<TKey, T> obj2 = new Group<TKey, T>(key, num)
			{
				HashNext = buckets[num2]
			};
			buckets[num2] = obj2;
			if (Last == null)
			{
				obj2.Next = obj2;
			}
			else
			{
				obj2.Next = Last.Next;
				Last.Next = obj2;
			}
			Last = obj2;
			groupCount++;
			obj2.Add(item);
			checked
			{
				ItemCount++;
			}
		}

		private void Resize()
		{
			Group<TKey, T>[] array = new Group<TKey, T>[checked(groupCount * 2 + 1)];
			Group<TKey, T> obj = Last;
			do
			{
				obj = obj.Next;
				int num = obj.HashCode % array.Length;
				obj.HashNext = array[num];
				array[num] = obj;
			}
			while (obj != Last);
			buckets = array;
		}
	}

	private interface ArraySource<T>
	{
		T[] ToArray();
	}

	public sealed class Group<TKey, T> : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>, ArraySource<T>
	{
		public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
		{
			private readonly Group<TKey, T> group;

			private int index;

			public T Current
			{
				get
				{
					if (index < 0 || index >= group.Count)
					{
						return default;
					}
					return group[index];
				}
			}

			object? IEnumerator.Current
			{
				get
				{
					if (index < 0 || index >= group.Count)
					{
						throw new InvalidOperationException();
					}
					return Current;
				}
			}

			internal Enumerator(Group<TKey, T> group)
			{
				this.group = group;
				index = -1;
			}

			public bool MoveNext()
			{
				if (index < group.Count)
				{
					index++;
				}
				return index < group.Count;
			}

			public void Reset()
			{
				index = -1;
			}

			public void Dispose()
			{
			}
		}

		private T first;

		private T[]? items;

		internal readonly int HashCode;

		internal Group<TKey, T>? HashNext;

		internal Group<TKey, T>? Next;

		public TKey Key { get; }

		public int Count { get; private set; }

		public T this[int index]
		{
			get
			{
				if ((uint)index >= (uint)Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				if (items != null)
				{
					return items[index];
				}
				return first;
			}
		}

		internal Group(TKey key, int hashCode)
		{
			Key = key;
			HashCode = hashCode;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void Add(T item)
		{
			if (Count == 0)
			{
				first = item;
			}
			else
			{
				if (items == null)
				{
					items = new T[2];
					items[0] = first;
				}
				else if (Count == items.Length)
				{
					Array.Resize(ref items, checked(items.Length * 2));
				}
				items[Count] = item;
			}
			Count++;
		}

		public T[] ToArray()
		{
			if (Count == 0)
			{
				return Array.Empty<T>();
			}
			T[] array = new T[Count];
			array[0] = first;
			if (Count > 1)
			{
				Array.Copy(items, 1, array, 1, Count - 1);
			}
			return array;
		}

		public Enumerator GetEnumerator()
		{
			return new Enumerator(this);
		}

		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}

	private readonly struct ThreeKeyComparer<TKey1, TKey2, TKey3> : IComparer<int>
	{
		private readonly TKey1[] keys1;

		private readonly TKey2[] keys2;

		private readonly TKey3[] keys3;

		private readonly IComparer<TKey1> comparer1;

		private readonly IComparer<TKey2> comparer2;

		private readonly IComparer<TKey3> comparer3;

		private readonly bool descending;

		internal ThreeKeyComparer(TKey1[] keys1, TKey2[] keys2, TKey3[] keys3, bool descending)
		{
			this.keys1 = keys1;
			this.keys2 = keys2;
			this.keys3 = keys3;
			comparer1 = Comparer<TKey1>.Default;
			comparer2 = Comparer<TKey2>.Default;
			comparer3 = Comparer<TKey3>.Default;
			this.descending = descending;
		}

		public int Compare(int left, int right)
		{
			int num = comparer1.Compare(keys1[left], keys1[right]);
			if (num != 0)
			{
				if (!descending)
				{
					return num;
				}
				if (num <= 0)
				{
					return 1;
				}
				return -1;
			}
			num = comparer2.Compare(keys2[left], keys2[right]);
			if (num != 0)
			{
				return num;
			}
			num = comparer3.Compare(keys3[left], keys3[right]);
			if (num == 0)
			{
				return left - right;
			}
			return num;
		}
	}

	private readonly struct FourKeyComparer<TKey1, TKey2, TKey3, TKey4> : IComparer<int>
	{
		private readonly TKey1[] keys1;

		private readonly TKey2[] keys2;

		private readonly TKey3[] keys3;

		private readonly TKey4[] keys4;

		private readonly IComparer<TKey1> comparer1;

		private readonly IComparer<TKey2> comparer2;

		private readonly IComparer<TKey3> comparer3;

		private readonly IComparer<TKey4> comparer4;

		internal FourKeyComparer(TKey1[] keys1, TKey2[] keys2, TKey3[] keys3, TKey4[] keys4)
		{
			this.keys1 = keys1;
			this.keys2 = keys2;
			this.keys3 = keys3;
			this.keys4 = keys4;
			comparer1 = Comparer<TKey1>.Default;
			comparer2 = Comparer<TKey2>.Default;
			comparer3 = Comparer<TKey3>.Default;
			comparer4 = Comparer<TKey4>.Default;
		}

		public int Compare(int left, int right)
		{
			int num = comparer1.Compare(keys1[left], keys1[right]);
			if (num != 0)
			{
				if (num <= 0)
				{
					return 1;
				}
				return -1;
			}
			num = comparer2.Compare(keys2[left], keys2[right]);
			if (num != 0)
			{
				return num;
			}
			num = comparer3.Compare(keys3[left], keys3[right]);
			if (num != 0)
			{
				return num;
			}
			num = comparer4.Compare(keys4[left], keys4[right]);
			if (num == 0)
			{
				return left - right;
			}
			return num;
		}
	}

	private readonly struct RankedItem<T, TKey>(T item, TKey key, long index)
	{
		public readonly T Item = item;

		public readonly TKey Key = key;

		public readonly long Index = index;
	}

	private interface IOrderedQuery<T>
	{
		List<T> ToList();

		T[] ToArray();
	}

	private sealed class OrderedQuery<T, TKey>(IEnumerable<T> source, Func<T, TKey> keySelector) : DeferredIterator<T>, IOrderedQuery<T>
	{
		private T[]? items;

		private int[]? order;

		protected override DeferredIterator<T> Clone()
		{
			return new OrderedQuery<T, TKey>(source, keySelector);
		}

		internal override int GetCount(bool onlyIfCheap)
		{
			if (source is DeferredIterator<T> deferredIterator)
			{
				return deferredIterator.GetCount(onlyIfCheap);
			}
			if (source is ICollection<T> collection)
			{
				return collection.Count;
			}
			if (source is ICollection collection2)
			{
				return collection2.Count;
			}
			if (onlyIfCheap)
			{
				return -1;
			}
			int num = 0;
			foreach (T item in source)
			{
				_ = item;
				num = checked(num + 1);
			}
			return num;
		}

		internal override T TryGetFirst(out bool found)
		{
			using IEnumerator<T> enumerator = source.GetEnumerator();
			if (!enumerator.MoveNext())
			{
				found = false;
				return default;
			}
			T val = enumerator.Current;
			TKey y = keySelector(val);
			Comparer<TKey> comparer = Comparer<TKey>.Default;
			while (enumerator.MoveNext())
			{
				T val2 = enumerator.Current;
				TKey val3 = keySelector(val2);
				if (comparer.Compare(val3, y) < 0)
				{
					val = val2;
					y = val3;
				}
			}
			found = true;
			return val;
		}

		public List<T> ToList()
		{
			return OrderByToList(source, keySelector);
		}

		public T[] ToArray()
		{
			return OrderByToArray(source, keySelector);
		}

		public override bool MoveNext()
		{
			if (state == 1)
			{
				order = GetSortedOrder<T, TKey, TKey>(source, keySelector, null, null, null, out items, directMaterialization: false);
				state = 2;
			}
			int num = state - 2;
			if (order != null && (uint)num < (uint)order.Length)
			{
				current = items[order[num]];
				state++;
				return true;
			}
			Dispose();
			return false;
		}

		public override void Dispose()
		{
			items = null;
			order = null;
			base.Dispose();
		}
	}

	private static class DescendingComparer<T>
	{
		public static readonly IComparer<T> Instance = Comparer<T>.Create((T left, T right) =>
		{
			int num = Comparer<T>.Default.Compare(left, right);
			return (num != 0) ? ((num <= 0) ? 1 : (-1)) : 0;
		});
	}

	[InlineArray(8)]
	private struct ScratchBuffer<T>
	{
		private T item;
	}

	private ref struct PooledArrayBuilder<T>
	{
		[InlineArray(27)]
		private struct Segments
		{
			private T[] segment;
		}

		private Segments segments;

		private readonly Span<T> scratch;

		private Span<T> current;

		private int segmentCount;

		private int completedCount;

		private int currentCount;

		public readonly int Count => checked(completedCount + currentCount);

		public PooledArrayBuilder(Span<T> scratch)
		{
			this = default;
			this.scratch = scratch;
			current = scratch;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Add(T item)
		{
			Span<T> span = current;
			int num = currentCount;
			if ((uint)num < (uint)span.Length)
			{
				span[num] = item;
				currentCount = num + 1;
			}
			else
			{
				AddSlow(item);
			}
		}

		public void AddWhere(ReadOnlySpan<T> source, Func<T, bool> predicate)
		{
			Span<T> span = current;
			int num = currentCount;
			try
			{
				ReadOnlySpan<T> readOnlySpan = source;
				for (int i = 0; i < readOnlySpan.Length; i++)
				{
					T val = readOnlySpan[i];
					if (predicate(val))
					{
						if ((uint)num < (uint)span.Length)
						{
							span[num++] = val;
							continue;
						}
						currentCount = num;
						Grow();
						span = current;
						span[0] = val;
						num = 1;
					}
				}
			}
			finally
			{
				currentCount = num;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private void AddSlow(T item)
		{
			Grow();
			current[0] = item;
			currentCount = 1;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private void Grow()
		{
			int num = checked(completedCount + currentCount);
			if (num >= Array.MaxLength)
			{
				throw new OutOfMemoryException();
			}
			int minimumLength = (int)Math.Min(Math.Max(16L, (long)current.Length * 2L), Array.MaxLength);
			T[] array = ArrayPool<T>.Shared.Rent(minimumLength);
			segments[segmentCount++] = array;
			completedCount = num;
			currentCount = 0;
			current = array;
		}

		public readonly T[] ToArray()
		{
			int num = checked(completedCount + currentCount);
			if (num == 0)
			{
				return Array.Empty<T>();
			}
			T[] array = new T[num];
			CopyTo(array);
			return array;
		}

		public readonly List<T> ToList()
		{
			int num = checked(completedCount + currentCount);
			List<T> list = new List<T>(num);
			CollectionsMarshal.SetCount(list, num);
			CopyTo(CollectionsMarshal.AsSpan(list));
			return list;
		}

		public readonly void CopyTo(Span<T> result)
		{
			if (segmentCount == 0)
			{
				current.Slice(0, currentCount).CopyTo(result);
				return;
			}
			scratch.CopyTo(result);
			int num = scratch.Length;
			for (int i = 0; i < segmentCount; i++)
			{
				T[] array = segments[i];
				int num2 = ((i == segmentCount - 1) ? currentCount : array.Length);
				array.AsSpan(0, num2).CopyTo(result.Slice(num));
				num += num2;
			}
		}

		public void Dispose()
		{
			bool flag = RuntimeHelpers.IsReferenceOrContainsReferences<T>();
			for (int i = 0; i < segmentCount; i++)
			{
				T[] array = segments[i];
				if (flag)
				{
					Array.Clear(array, 0, (i == segmentCount - 1) ? currentCount : array.Length);
				}
				ArrayPool<T>.Shared.Return(array);
				segments[i] = null;
			}
			segmentCount = 0;
		}
	}

	public static IEnumerable<T> Where<T>(IEnumerable<T> source, Func<T, bool> predicate)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(predicate, "predicate");
		if (source is FilteredIterator<T> filteredIterator)
		{
			return filteredIterator.Where(predicate);
		}
		if (source is T[] source2)
		{
			return new ArrayWhereIterator<T>(source2, predicate);
		}
		if (source is List<T> source3)
		{
			return new ListWhereIterator<T>(source3, predicate);
		}
		return new EnumerableWhereIterator<T>(source, predicate);
	}

	public static IEnumerable<TOut> Select<TIn, TOut>(IEnumerable<TIn> source, Func<TIn, TOut> selector)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(selector, "selector");
		if (source is DeferredIterator<TIn> deferredIterator)
		{
			return deferredIterator.Select(selector);
		}
		if (source is TIn[] source2)
		{
			return new ArraySelectIterator<TIn, TOut>(source2, selector);
		}
		if (source is List<TIn> source3)
		{
			return new ListSelectIterator<TIn, TOut>(source3, selector);
		}
		if (source is IList<TIn> source4)
		{
			return new IListSelectIterator<TIn, TOut>(source4, selector);
		}
		return new EnumerableSelectIterator<TIn, TOut>(source, selector);
	}

	private static T TryGetFirstWhere<T>(ReadOnlySpan<T> source, Func<T, bool> predicate, out bool found)
	{
		ReadOnlySpan<T> readOnlySpan = source;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			T val = readOnlySpan[i];
			if (predicate(val))
			{
				found = true;
				return val;
			}
		}
		found = false;
		return default;
	}

	public static IEnumerable<TOut> Select<TIn, TOut>(IEnumerable<TIn> source, Func<TIn, int, TOut> selector)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(selector, "selector");
		if (source is TIn[] source2)
		{
			return SelectIndexedArrayIterator(source2, selector);
		}
		if (source is List<TIn> source3)
		{
			return SelectIndexedListIterator(source3, selector);
		}
		return SelectIndexedIterator(source, selector);
	}

	private static IEnumerable<TOut> SelectIndexedArrayIterator<TIn, TOut>(TIn[] source, Func<TIn, int, TOut> selector)
	{
		int index = -1;
		foreach (TIn arg in source)
		{
			int arg2;
			index = (arg2 = checked(index + 1));
			yield return selector(arg, arg2);
		}
	}

	private static IEnumerable<TOut> SelectIndexedListIterator<TIn, TOut>(List<TIn> source, Func<TIn, int, TOut> selector)
	{
		int index = -1;
		foreach (TIn item in source)
		{
			int arg;
			index = (arg = checked(index + 1));
			yield return selector(item, arg);
		}
	}

	private static IEnumerable<TOut> SelectIndexedIterator<TIn, TOut>(IEnumerable<TIn> source, Func<TIn, int, TOut> selector)
	{
		int index = -1;
		foreach (TIn item in source)
		{
			int arg;
			index = (arg = checked(index + 1));
			yield return selector(item, arg);
		}
	}

	public static IEnumerable<T> OfType<T>(IEnumerable source)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		return OfTypeIterator<T>(source);
	}

	private static IEnumerable<T> OfTypeIterator<T>(IEnumerable source)
	{
		foreach (object item in source)
		{
			if (item is T)
			{
				yield return (T)item;
			}
		}
	}

	public static List<T> DistinctToList<T>(IEnumerable<T> source)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		HashSet<T> hashSet = new HashSet<T>();
		List<T> list = new List<T>();
		foreach (T item in source)
		{
			if (hashSet.Add(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static IEnumerable<T> Distinct<T>(IEnumerable<T> source)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		return new DistinctQuery<T>(source);
	}

	public static bool SequenceEqual<T>(IEnumerable<T> first, IEnumerable<T> second)
	{
		ArgumentNullException.ThrowIfNull(first, "first");
		ArgumentNullException.ThrowIfNull(second, "second");
		EqualityComparer<T> equalityComparer = EqualityComparer<T>.Default;
		if (TryGetSpan(first, out var span) && TryGetSpan(second, out var span2))
		{
			return span.SequenceEqual(span2, equalityComparer);
		}
		if (first is ICollection<T> collection && second is ICollection<T> collection2 && collection.Count != collection2.Count)
		{
			return false;
		}
		if (first is IList<T> list && second is IList<T> list2)
		{
			int count = list.Count;
			if (count != list2.Count)
			{
				return false;
			}
			for (int i = 0; i < count; i++)
			{
				if (!equalityComparer.Equals(list[i], list2[i]))
				{
					return false;
				}
			}
			return true;
		}
		using IEnumerator<T> enumerator = first.GetEnumerator();
		using IEnumerator<T> enumerator2 = second.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (!enumerator2.MoveNext() || !equalityComparer.Equals(enumerator.Current, enumerator2.Current))
			{
				return false;
			}
		}
		return !enumerator2.MoveNext();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static bool TryGetSpan<T>(IEnumerable<T> source, out ReadOnlySpan<T> span)
	{
		if (source.GetType() == typeof(T[]))
		{
			span = Unsafe.As<T[]>(source);
		}
		else
		{
			if (!(source.GetType() == typeof(List<T>)))
			{
				span = default;
				return false;
			}
			span = CollectionsMarshal.AsSpan(Unsafe.As<List<T>>(source));
		}
		return true;
	}

	public static T LastOrDefault<T>(IEnumerable<T> source, Func<T, bool> predicate)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(predicate, "predicate");
		if (source is IList<T> list)
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				T val = list[num];
				if (predicate(val))
				{
					return val;
				}
			}
			return default;
		}
		T result = default;
		foreach (T item in source)
		{
			if (predicate(item))
			{
				result = item;
			}
		}
		return result;
	}

	public static T Single<T>(IEnumerable<T> source)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		if (source is IList<T> list)
		{
			if (list.Count == 1)
			{
				return list[0];
			}
			throw new InvalidOperationException((list.Count == 0) ? "Sequence contains no elements" : "Sequence contains more than one element");
		}
		using IEnumerator<T> enumerator = source.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			throw new InvalidOperationException("Sequence contains no elements");
		}
		T current = enumerator.Current;
		if (enumerator.MoveNext())
		{
			throw new InvalidOperationException("Sequence contains more than one element");
		}
		return current;
	}

	public static int Sum(IEnumerable<int> source)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		if (TryGetSpan(source, out var span))
		{
			return SumSpan(span);
		}
		int num = 0;
		foreach (int item in source)
		{
			num = checked(num + item);
		}
		return num;
	}

	private static int SumSpan(ReadOnlySpan<int> source)
	{
		if (!Vector.IsHardwareAccelerated || Vector<int>.Count <= 2 || source.Length < Vector<int>.Count * 4)
		{
			return SumChecked(source);
		}
		return SumVectorized(source);
	}

	private static int SumVectorized(ReadOnlySpan<int> source)
	{
		ref int reference = ref MemoryMarshal.GetReference(source);
		nuint num = (nuint)Vector<int>.Count;
		nuint num2 = (nuint)source.Length;
		Vector<int> vector = Vector<int>.Zero;
		Vector<int> vector2 = new Vector<int>(int.MinValue);
		nuint num3 = 0u;
		nuint num4 = num2 - num * 4;
		do
		{
			Vector<int> vector3 = Vector.LoadUnsafe(in reference, num3);
			Vector<int> vector4 = vector + vector3;
			Vector<int> vector5 = (vector4 ^ vector) & (vector4 ^ vector3);
			vector3 = Vector.LoadUnsafe(in reference, num3 + num);
			vector = vector4 + vector3;
			Vector<int> vector6 = vector5 | ((vector ^ vector4) & (vector ^ vector3));
			vector3 = Vector.LoadUnsafe(in reference, num3 + num * 2);
			vector4 = vector + vector3;
			Vector<int> vector7 = vector6 | ((vector4 ^ vector) & (vector4 ^ vector3));
			vector3 = Vector.LoadUnsafe(in reference, num3 + num * 3);
			vector = vector4 + vector3;
			if (((vector7 | ((vector ^ vector4) & (vector ^ vector3))) & vector2) != Vector<int>.Zero)
			{
				throw new OverflowException();
			}
			num3 += num * 4;
		}
		while (num3 < num4);
		num4 = num2 - num;
		if (num3 < num4)
		{
			Vector<int> zero = Vector<int>.Zero;
			do
			{
				Vector<int> vector8 = Vector.LoadUnsafe(in reference, num3);
				Vector<int> vector9 = vector + vector8;
				zero |= (vector9 ^ vector) & (vector9 ^ vector8);
				vector = vector9;
				num3 += num;
			}
			while (num3 < num4);
			if ((zero & vector2) != Vector<int>.Zero)
			{
				throw new OverflowException();
			}
		}
		int num5 = 0;
		for (int i = 0; i < Vector<int>.Count; i++)
		{
			num5 = checked(num5 + vector[i]);
		}
		for (; num3 < num2; num3++)
		{
			num5 = checked(num5 + Unsafe.Add(ref reference, num3));
		}
		return num5;
	}

	private static int SumChecked(ReadOnlySpan<int> source)
	{
		int num = 0;
		ReadOnlySpan<int> readOnlySpan = source;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			int num2 = readOnlySpan[i];
			num = checked(num + num2);
		}
		return num;
	}

	public static int Sum<T>(IEnumerable<T> source, Func<T, int> selector)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(selector, "selector");
		int num = 0;
		checked
		{
			if (source is T[] array)
			{
				T[] array2 = array;
				foreach (T arg in array2)
				{
					num += selector(arg);
				}
			}
			else if (source is List<T> list)
			{
				foreach (T item in list)
				{
					num += selector(item);
				}
			}
			else
			{
				foreach (T item2 in source)
				{
					num += selector(item2);
				}
			}
			return num;
		}
	}

	public static long Sum<T>(IEnumerable<T> source, Func<T, long> selector)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(selector, "selector");
		long num = 0L;
		checked
		{
			if (source is T[] array)
			{
				T[] array2 = array;
				foreach (T arg in array2)
				{
					num += selector(arg);
				}
			}
			else if (source is List<T> list)
			{
				foreach (T item in list)
				{
					num += selector(item);
				}
			}
			else
			{
				foreach (T item2 in source)
				{
					num += selector(item2);
				}
			}
			return num;
		}
	}

	public static int Max(IEnumerable<int> source)
	{
		return Max(source, (int value) => value);
	}

	public static int Max<T>(IEnumerable<T> source, Func<T, int> selector)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(selector, "selector");
		using IEnumerator<T> enumerator = source.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			throw new InvalidOperationException("Sequence contains no elements");
		}
		int num = selector(enumerator.Current);
		while (enumerator.MoveNext())
		{
			num = Math.Max(num, selector(enumerator.Current));
		}
		return num;
	}

	public static List<T> TakeToList<T>(IEnumerable<T> source, int count)
	{
		return SkipTakeToList(source, 0, count);
	}

	public static T[] ConcatToArray<T>(IEnumerable<T> first, IEnumerable<T> second)
	{
		ArgumentNullException.ThrowIfNull(first, "first");
		ArgumentNullException.ThrowIfNull(second, "second");
		if (first is ICollection<T> collection && second is ICollection<T> collection2)
		{
			int count = collection.Count;
			int num = checked(count + collection2.Count);
			if (num == 0)
			{
				return Array.Empty<T>();
			}
			T[] array = new T[num];
			collection.CopyTo(array, 0);
			collection2.CopyTo(array, count);
			return array;
		}
		ScratchBuffer<T> buffer = default;
		PooledArrayBuilder<T> pooledArrayBuilder = new PooledArrayBuilder<T>(buffer);
		try
		{
			if (first is T[] array2)
			{
				T[] array3 = array2;
				foreach (T item in array3)
				{
					pooledArrayBuilder.Add(item);
				}
			}
			else if (first is List<T> list)
			{
				foreach (T item3 in list)
				{
					pooledArrayBuilder.Add(item3);
				}
			}
			else
			{
				foreach (T item4 in first)
				{
					pooledArrayBuilder.Add(item4);
				}
			}
			if (second is T[] array4)
			{
				T[] array3 = array4;
				foreach (T item2 in array3)
				{
					pooledArrayBuilder.Add(item2);
				}
			}
			else if (second is List<T> list2)
			{
				foreach (T item5 in list2)
				{
					pooledArrayBuilder.Add(item5);
				}
			}
			else
			{
				foreach (T item6 in second)
				{
					pooledArrayBuilder.Add(item6);
				}
			}
			return pooledArrayBuilder.ToArray();
		}
		finally
		{
			pooledArrayBuilder.Dispose();
		}
	}

	public static HashSet<T> ToHashSet<T>(IEnumerable<T> source)
	{
		return new HashSet<T>(source);
	}

	public static Dictionary<TKey, TValue> ToDictionary<TKey, TValue>(IEnumerable<KeyValuePair<TKey, TValue>> source) where TKey : notnull
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>(GetCountOrZero(source));
		foreach (KeyValuePair<TKey, TValue> item in source)
		{
			dictionary.Add(item.Key, item.Value);
		}
		return dictionary;
	}

	public static IEnumerable<Group<TKey, T>> GroupBy<T, TKey>(IEnumerable<T> source, Func<T, TKey> keySelector)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(keySelector, "keySelector");
		return GroupByIterator(source, keySelector);
	}

	private static IEnumerable<Group<TKey, T>> GroupByIterator<T, TKey>(IEnumerable<T> source, Func<T, TKey> keySelector)
	{
		Group<TKey, T> last = BuildGroups(source, keySelector).Last;
		if (last != null)
		{
			Group<TKey, T> group = last;
			do
			{
				group = group.Next;
				yield return group;
			}
			while (group != last);
		}
	}

	private static GroupLookup<TKey, T> BuildGroups<T, TKey>(IEnumerable<T> source, Func<T, TKey> keySelector)
	{
		GroupLookup<TKey, T> groupLookup = new GroupLookup<TKey, T>();
		if (source is T[] array)
		{
			T[] array2 = array;
			foreach (T val in array2)
			{
				groupLookup.Add(keySelector(val), val);
			}
		}
		else if (source.GetType() == typeof(List<T>))
		{
			foreach (T item in (List<T>)source)
			{
				groupLookup.Add(keySelector(item), item);
			}
		}
		else
		{
			foreach (T item2 in source)
			{
				groupLookup.Add(keySelector(item2), item2);
			}
		}
		return groupLookup;
	}

	public static Dictionary<TKey, List<T>> GroupByToDictionary<T, TKey>(IEnumerable<T> source, Func<T, TKey> keySelector) where TKey : notnull
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(keySelector, "keySelector");
		Dictionary<TKey, List<T>> dictionary = new Dictionary<TKey, List<T>>();
		if (source is T[] array)
		{
			T[] array2 = array;
			foreach (T val in array2)
			{
				TKey key = keySelector(val);
				if (!dictionary.TryGetValue(key, out var value))
				{
					value = new List<T>();
					dictionary.Add(key, value);
				}
				value.Add(val);
			}
		}
		else if (source is List<T> list)
		{
			foreach (T item in list)
			{
				TKey key2 = keySelector(item);
				if (!dictionary.TryGetValue(key2, out var value2))
				{
					value2 = new List<T>();
					dictionary.Add(key2, value2);
				}
				value2.Add(item);
			}
		}
		else
		{
			foreach (T item2 in source)
			{
				TKey key3 = keySelector(item2);
				if (!dictionary.TryGetValue(key3, out var value3))
				{
					value3 = new List<T>();
					dictionary.Add(key3, value3);
				}
				value3.Add(item2);
			}
		}
		return dictionary;
	}

	public static List<TOut> SelectManyToList<TIn, TOut>(IEnumerable<TIn> source, Func<TIn, IEnumerable<TOut>> selector)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(selector, "selector");
		List<TOut> list = new List<TOut>();
		foreach (TIn item in source)
		{
			list.AddRange(selector(item));
		}
		return list;
	}

	public static List<T> OrderByThenByThenByToList<T, TKey1, TKey2, TKey3>(IEnumerable<T> source, Func<T, TKey1> key1, Func<T, TKey2> key2, Func<T, TKey3> key3)
	{
		return OrderByThenByThenByToList(source, key1, key2, key3, descending: false);
	}

	public static List<T> OrderByDescendingThenByThenByToList<T, TKey1, TKey2, TKey3>(IEnumerable<T> source, Func<T, TKey1> key1, Func<T, TKey2> key2, Func<T, TKey3> key3)
	{
		return OrderByThenByThenByToList(source, key1, key2, key3, descending: true);
	}

	private static List<T> OrderByThenByThenByToList<T, TKey1, TKey2, TKey3>(IEnumerable<T> source, Func<T, TKey1> key1, Func<T, TKey2> key2, Func<T, TKey3> key3, bool descending)
	{
		int[] sortedOrder = GetSortedOrder(source, key1, key2, key3, descending, out T[] items);
		List<T> list = new List<T>(items.Length);
		int[] array = sortedOrder;
		foreach (int num in array)
		{
			list.Add(items[num]);
		}
		return list;
	}

	private static int[] GetSortedOrder<T, TKey1, TKey2, TKey3>(IEnumerable<T> source, Func<T, TKey1> key1, Func<T, TKey2> key2, Func<T, TKey3> key3, bool descending, out T[] items, bool directMaterialization = true)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(key1, "key1");
		ArgumentNullException.ThrowIfNull(key2, "key2");
		ArgumentNullException.ThrowIfNull(key3, "key3");
		items = ToArray(source);
		if (items.Length == 0)
		{
			return Array.Empty<int>();
		}
		if (directMaterialization && items.Length == 1)
		{
			return new int[1];
		}
		TKey1[] keys = SelectToArray(items, key1);
		TKey2[] keys2 = SelectToArray(items, key2);
		TKey3[] keys3 = SelectToArray(items, key3);
		int[] array = new int[items.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = i;
		}
		array.AsSpan().Sort(new ThreeKeyComparer<TKey1, TKey2, TKey3>(keys, keys2, keys3, descending));
		return array;
	}

	public static List<T> OrderByDescendingThenByThenByThenByToList<T, TKey1, TKey2, TKey3, TKey4>(IEnumerable<T> source, Func<T, TKey1> key1, Func<T, TKey2> key2, Func<T, TKey3> key3, Func<T, TKey4> key4)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(key1, "key1");
		ArgumentNullException.ThrowIfNull(key2, "key2");
		ArgumentNullException.ThrowIfNull(key3, "key3");
		ArgumentNullException.ThrowIfNull(key4, "key4");
		T[] array = ToArray(source);
		if (array.Length == 0)
		{
			return new List<T>();
		}
		if (array.Length == 1)
		{
			return new List<T> { array[0] };
		}
		TKey1[] keys = SelectToArray(array, key1);
		TKey2[] keys2 = SelectToArray(array, key2);
		TKey3[] keys3 = SelectToArray(array, key3);
		TKey4[] keys4 = SelectToArray(array, key4);
		int[] array2 = new int[array.Length];
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i] = i;
		}
		array2.AsSpan().Sort(new FourKeyComparer<TKey1, TKey2, TKey3, TKey4>(keys, keys2, keys3, keys4));
		List<T> list = new List<T>(array.Length);
		int[] array3 = array2;
		foreach (int num in array3)
		{
			list.Add(array[num]);
		}
		return list;
	}

	public static List<TOut> OrderByThenBySelectToList<T, TKey1, TKey2, TOut>(IEnumerable<T> source, Func<T, TKey1> key1, Func<T, TKey2> key2, Func<T, TOut> selector)
	{
		ArgumentNullException.ThrowIfNull(key2, "key2");
		ArgumentNullException.ThrowIfNull(selector, "selector");
		int[] sortedOrder = GetSortedOrder(source, key1, key2, null, null, out T[] items, directMaterialization: false);
		List<TOut> list = new List<TOut>(items.Length);
		int[] array = sortedOrder;
		foreach (int num in array)
		{
			list.Add(selector(items[num]));
		}
		return list;
	}

	public static List<TOut> OrderByDescendingThenByThenBySelectToList<T, TKey1, TKey2, TKey3, TOut>(IEnumerable<T> source, Func<T, TKey1> key1, Func<T, TKey2> key2, Func<T, TKey3> key3, Func<T, TOut> selector)
	{
		ArgumentNullException.ThrowIfNull(selector, "selector");
		int[] sortedOrder = GetSortedOrder(source, key1, key2, key3, descending: true, out T[] items, directMaterialization: false);
		List<TOut> list = new List<TOut>(items.Length);
		int[] array = sortedOrder;
		foreach (int num in array)
		{
			list.Add(selector(items[num]));
		}
		return list;
	}

	public static List<T> GroupByOrderByThenByThenByToList<T, TGroupKey, TKey1, TKey2, TKey3>(IEnumerable<T> source, Func<T, TGroupKey> groupKey, Func<T, TKey1> key1, Func<T, TKey2> key2, Func<T, TKey3> key3)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(groupKey, "groupKey");
		ArgumentNullException.ThrowIfNull(key1, "key1");
		ArgumentNullException.ThrowIfNull(key2, "key2");
		ArgumentNullException.ThrowIfNull(key3, "key3");
		GroupLookup<TGroupKey, T> groupLookup = BuildGroups(source, groupKey);
		List<T> list = new List<T>(groupLookup.ItemCount);
		Group<TGroupKey, T> last = groupLookup.Last;
		if (last == null)
		{
			return list;
		}
		Group<TGroupKey, T> obj = last;
		do
		{
			obj = obj.Next;
			int[] sortedOrder = GetSortedOrder(obj, key1, key2, key3, descending: false, out T[] items, directMaterialization: false);
			foreach (int num in sortedOrder)
			{
				list.Add(items[num]);
			}
		}
		while (obj != last);
		return list;
	}

	public static List<T> ToList<T>(IEnumerable<T> source)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		if (source is IOrderedQuery<T> orderedQuery)
		{
			return orderedQuery.ToList();
		}
		if (source is DistinctQuery<T> distinctQuery)
		{
			return distinctQuery.ToList();
		}
		if (source is ProjectedIterator<T> projectedIterator)
		{
			return projectedIterator.ToList();
		}
		if (source is FilteredIterator<T> filteredIterator)
		{
			return filteredIterator.ToList();
		}
		return new List<T>(source);
	}

	public static T[] ToArray<T>(IEnumerable<T> source)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		if (source is IOrderedQuery<T> orderedQuery)
		{
			return orderedQuery.ToArray();
		}
		if (source is DistinctQuery<T> distinctQuery)
		{
			return distinctQuery.ToArray();
		}
		if (source is ProjectedIterator<T> projectedIterator)
		{
			return projectedIterator.ToArray();
		}
		if (source is FilteredIterator<T> filteredIterator)
		{
			return filteredIterator.ToArray();
		}
		if (source is ArraySource<T> arraySource)
		{
			return arraySource.ToArray();
		}
		if (source is ICollection<T> { Count: var count } collection)
		{
			if (count == 0)
			{
				return Array.Empty<T>();
			}
			T[] array = new T[count];
			collection.CopyTo(array, 0);
			return array;
		}
		ScratchBuffer<T> buffer = default;
		PooledArrayBuilder<T> pooledArrayBuilder = new PooledArrayBuilder<T>(buffer);
		try
		{
			foreach (T item in source)
			{
				pooledArrayBuilder.Add(item);
			}
			return pooledArrayBuilder.ToArray();
		}
		finally
		{
			pooledArrayBuilder.Dispose();
		}
	}

	public static List<T> WhereToList<T>(IEnumerable<T> source, Func<T, bool> predicate)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(predicate, "predicate");
		ScratchBuffer<T> buffer = default;
		PooledArrayBuilder<T> pooledArrayBuilder = new PooledArrayBuilder<T>(buffer);
		try
		{
			if (source is T[] array)
			{
				T[] array2 = array;
				foreach (T val in array2)
				{
					if (predicate(val))
					{
						pooledArrayBuilder.Add(val);
					}
				}
			}
			else if (source is List<T> list)
			{
				Span<T> span = CollectionsMarshal.AsSpan(list);
				for (int i = 0; i < span.Length; i++)
				{
					T val2 = span[i];
					if (predicate(val2))
					{
						pooledArrayBuilder.Add(val2);
					}
				}
			}
			else
			{
				foreach (T item in source)
				{
					if (predicate(item))
					{
						pooledArrayBuilder.Add(item);
					}
				}
			}
			return pooledArrayBuilder.ToList();
		}
		finally
		{
			pooledArrayBuilder.Dispose();
		}
	}

	public static T[] WhereToArray<T>(IEnumerable<T> source, Func<T, bool> predicate)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(predicate, "predicate");
		if (source is T[] array)
		{
			return WhereSpanToArray(array, predicate);
		}
		if (source is List<T> list)
		{
			return WhereSpanToArray(CollectionsMarshal.AsSpan(list), predicate);
		}
		ScratchBuffer<T> buffer = default;
		PooledArrayBuilder<T> pooledArrayBuilder = new PooledArrayBuilder<T>(buffer);
		try
		{
			foreach (T item in source)
			{
				if (predicate(item))
				{
					pooledArrayBuilder.Add(item);
				}
			}
			return pooledArrayBuilder.ToArray();
		}
		finally
		{
			pooledArrayBuilder.Dispose();
		}
	}

	private static T[] WhereSpanToArray<T>(ReadOnlySpan<T> source, Func<T, bool> predicate)
	{
		ScratchBuffer<T> buffer = default;
		PooledArrayBuilder<T> pooledArrayBuilder = new PooledArrayBuilder<T>(buffer);
		try
		{
			pooledArrayBuilder.AddWhere(source, predicate);
			return pooledArrayBuilder.ToArray();
		}
		finally
		{
			pooledArrayBuilder.Dispose();
		}
	}

	public static List<TOut> SelectToList<TIn, TOut>(IEnumerable<TIn> source, Func<TIn, TOut> selector)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(selector, "selector");
		if (source is FilteredIterator<TIn> filteredIterator)
		{
			return filteredIterator.SelectToList(selector);
		}
		if (source is TIn[] source2)
		{
			return SelectArrayToList(source2, selector);
		}
		if (source is List<TIn> source3)
		{
			return SelectListToList(source3, selector);
		}
		List<TOut> list = new List<TOut>(GetCountOrZero(source));
		foreach (TIn item in source)
		{
			list.Add(selector(item));
		}
		return list;
	}

	private static List<TOut> SelectArrayToList<TIn, TOut>(TIn[] source, Func<TIn, TOut> selector)
	{
		List<TOut> list = new List<TOut>(source.Length);
		CollectionsMarshal.SetCount(list, source.Length);
		Span<TOut> span = CollectionsMarshal.AsSpan(list);
		for (int i = 0; i < source.Length; i++)
		{
			span[i] = selector(source[i]);
		}
		return list;
	}

	private static List<TOut> SelectListToList<TIn, TOut>(List<TIn> source, Func<TIn, TOut> selector)
	{
		ReadOnlySpan<TIn> readOnlySpan = CollectionsMarshal.AsSpan(source);
		List<TOut> list = new List<TOut>(readOnlySpan.Length);
		CollectionsMarshal.SetCount(list, readOnlySpan.Length);
		Span<TOut> span = CollectionsMarshal.AsSpan(list);
		for (int i = 0; i < span.Length; i++)
		{
			span[i] = selector(readOnlySpan[i]);
		}
		return list;
	}

	public static TOut[] SelectToArray<TIn, TOut>(IEnumerable<TIn> source, Func<TIn, TOut> selector)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(selector, "selector");
		if (source is FilteredIterator<TIn> filteredIterator)
		{
			return filteredIterator.SelectToArray(selector);
		}
		if (source is TIn[] array)
		{
			if (array.Length == 0)
			{
				return Array.Empty<TOut>();
			}
			TOut[] array2 = new TOut[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = selector(array[i]);
			}
			return array2;
		}
		if (source is List<TIn> list)
		{
			ReadOnlySpan<TIn> readOnlySpan = CollectionsMarshal.AsSpan(list);
			if (readOnlySpan.Length == 0)
			{
				return Array.Empty<TOut>();
			}
			TOut[] array3 = new TOut[readOnlySpan.Length];
			for (int j = 0; j < array3.Length; j++)
			{
				array3[j] = selector(readOnlySpan[j]);
			}
			return array3;
		}
		ScratchBuffer<TOut> buffer = default;
		PooledArrayBuilder<TOut> pooledArrayBuilder = new PooledArrayBuilder<TOut>(buffer);
		try
		{
			foreach (TIn item in source)
			{
				pooledArrayBuilder.Add(selector(item));
			}
			return pooledArrayBuilder.ToArray();
		}
		finally
		{
			pooledArrayBuilder.Dispose();
		}
	}

	public static List<T> SkipToList<T>(IEnumerable<T> source, int count)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		int num = Math.Max(0, count);
		if (source is List<T> list)
		{
			int num2 = Math.Min(num, list.Count);
			return list.GetRange(num2, list.Count - num2);
		}
		if (source is IList<T> list2)
		{
			int num3 = Math.Max(0, list2.Count - num);
			List<T> list3 = new List<T>(num3);
			for (int i = 0; i < num3; i++)
			{
				list3.Add(list2[num + i]);
			}
			return list3;
		}
		List<T> list4 = new List<T>(Math.Max(0, GetCountOrZero(source) - num));
		foreach (T item in source)
		{
			if (num == 0)
			{
				list4.Add(item);
			}
			else
			{
				num--;
			}
		}
		return list4;
	}

	public static List<T> SkipTakeToList<T>(IEnumerable<T> source, int skip, int take)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		int num = Math.Max(0, skip);
		if (take <= 0)
		{
			return new List<T>();
		}
		if (source is List<T> list)
		{
			num = Math.Min(num, list.Count);
			return list.GetRange(num, Math.Min(take, list.Count - num));
		}
		if (source is IList<T> list2)
		{
			num = Math.Min(num, list2.Count);
			int num2 = Math.Min(take, list2.Count - num);
			List<T> list3 = new List<T>(num2);
			for (int i = 0; i < num2; i++)
			{
				list3.Add(list2[num + i]);
			}
			return list3;
		}
		List<T> list4 = new List<T>(Math.Min(take, Math.Max(0, GetCountOrZero(source) - num)));
		foreach (T item in source)
		{
			if (num > 0)
			{
				num--;
				continue;
			}
			list4.Add(item);
			if (list4.Count != take)
			{
				continue;
			}
			break;
		}
		return list4;
	}

	public static List<TOut> SkipSelectToList<TIn, TOut>(IEnumerable<TIn> source, int count, Func<TIn, TOut> selector)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(selector, "selector");
		int num = Math.Max(0, count);
		List<TOut> list = new List<TOut>(Math.Max(0, GetCountOrZero(source) - num));
		foreach (TIn item in source)
		{
			if (num == 0)
			{
				list.Add(selector(item));
			}
			else
			{
				num--;
			}
		}
		return list;
	}

	public static T[] SkipToArray<T>(IEnumerable<T> source, int count)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		int num = Math.Max(0, count);
		if (source is T[] array)
		{
			int num2 = Math.Max(0, array.Length - num);
			if (num2 == 0)
			{
				return Array.Empty<T>();
			}
			T[] array2 = new T[num2];
			Array.Copy(array, num, array2, 0, num2);
			return array2;
		}
		if (source is List<T> list)
		{
			int num3 = Math.Max(0, list.Count - num);
			if (num3 == 0)
			{
				return Array.Empty<T>();
			}
			T[] array3 = new T[num3];
			list.CopyTo(num, array3, 0, num3);
			return array3;
		}
		if (source is IList<T> list2)
		{
			int num4 = Math.Max(0, list2.Count - num);
			if (num4 == 0)
			{
				return Array.Empty<T>();
			}
			T[] array4 = new T[num4];
			for (int i = 0; i < num4; i++)
			{
				array4[i] = list2[num + i];
			}
			return array4;
		}
		ScratchBuffer<T> buffer = default;
		PooledArrayBuilder<T> pooledArrayBuilder = new PooledArrayBuilder<T>(buffer);
		try
		{
			foreach (T item in source)
			{
				if (num == 0)
				{
					pooledArrayBuilder.Add(item);
				}
				else
				{
					num--;
				}
			}
			return pooledArrayBuilder.ToArray();
		}
		finally
		{
			pooledArrayBuilder.Dispose();
		}
	}

	public static IEnumerable<T> Skip<T>(IEnumerable<T> source, int count)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		return SkipIterator(source, Math.Max(0, count));
	}

	private static IEnumerable<T> SkipIterator<T>(IEnumerable<T> source, int remaining)
	{
		foreach (T item in source)
		{
			if (remaining == 0)
			{
				yield return item;
			}
			else
			{
				remaining--;
			}
		}
	}

	public static List<T> ConcatToList<T>(IEnumerable<T> first, IEnumerable<T> second)
	{
		ArgumentNullException.ThrowIfNull(first, "first");
		ArgumentNullException.ThrowIfNull(second, "second");
		List<T> list = new List<T>(checked(GetCountOrZero(first) + GetCountOrZero(second)));
		list.AddRange(first);
		list.AddRange(second);
		return list;
	}

	public static List<T> UnionToList<T>(IEnumerable<T> first, IEnumerable<T> second, IEqualityComparer<T>? comparer = null)
	{
		ArgumentNullException.ThrowIfNull(first, "first");
		ArgumentNullException.ThrowIfNull(second, "second");
		HashSet<T> hashSet = new HashSet<T>(comparer);
		ScratchBuffer<T> buffer = default;
		PooledArrayBuilder<T> pooledArrayBuilder = new PooledArrayBuilder<T>(buffer);
		try
		{
			foreach (T item in first)
			{
				if (hashSet.Add(item))
				{
					pooledArrayBuilder.Add(item);
				}
			}
			foreach (T item2 in second)
			{
				if (hashSet.Add(item2))
				{
					pooledArrayBuilder.Add(item2);
				}
			}
			return pooledArrayBuilder.ToList();
		}
		finally
		{
			pooledArrayBuilder.Dispose();
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int Count<T>(IEnumerable<T> source, Func<T, bool> predicate)
	{
		if (source == null)
		{
			ThrowQueryArgumentNull("source");
		}
		if (predicate == null)
		{
			ThrowQueryArgumentNull("predicate");
		}
		ReadOnlySpan<T> readOnlySpan;
		if (source.GetType() == typeof(T[]))
		{
			readOnlySpan = Unsafe.As<T[]>(source);
		}
		else
		{
			if (!(source.GetType() == typeof(List<T>)))
			{
				return CountEnumerable(source, predicate);
			}
			readOnlySpan = CollectionsMarshal.AsSpan(Unsafe.As<List<T>>(source));
		}
		int num = 0;
		ReadOnlySpan<T> readOnlySpan2 = readOnlySpan;
		for (int i = 0; i < readOnlySpan2.Length; i++)
		{
			T arg = readOnlySpan2[i];
			if (predicate(arg))
			{
				num++;
			}
		}
		return num;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DoesNotReturn]
	private static void ThrowQueryArgumentNull(string name)
	{
		throw new ArgumentNullException(name);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int CountEnumerable<T>(IEnumerable<T> source, Func<T, bool> predicate)
	{
		int num = 0;
		foreach (T item in source)
		{
			if (predicate(item))
			{
				num = checked(num + 1);
			}
		}
		return num;
	}

	public static (int Matching, int Total) CountWhere<T>(IEnumerable<T> source, Func<T, bool> filter, Func<T, bool> predicate)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(filter, "filter");
		ArgumentNullException.ThrowIfNull(predicate, "predicate");
		int num = 0;
		int num2 = 0;
		checked
		{
			foreach (T item in source)
			{
				if (filter(item))
				{
					num2++;
					if (predicate(item))
					{
						num++;
					}
				}
			}
			return (Matching: num, Total: num2);
		}
	}

	public static bool Contains<T>(T[] source, T value)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		return Array.IndexOf(source, value) >= 0;
	}

	public static bool Contains<T>(ReadOnlySpan<T> source, T value) where T : IEquatable<T>
	{
		return source.IndexOf(value) >= 0;
	}

	public static bool Contains<T>(Span<T> source, T value) where T : IEquatable<T>
	{
		return Contains((ReadOnlySpan<T>)source, value);
	}

	public static List<T> PartitionToList<T>(IEnumerable<T> source, Func<T, bool> predicate)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(predicate, "predicate");
		ScratchBuffer<T> buffer = default;
		ScratchBuffer<T> buffer2 = default;
		PooledArrayBuilder<T> pooledArrayBuilder = new PooledArrayBuilder<T>(buffer);
		PooledArrayBuilder<T> pooledArrayBuilder2 = new PooledArrayBuilder<T>(buffer2);
		try
		{
			foreach (T item in source)
			{
				if (predicate(item))
				{
					pooledArrayBuilder.Add(item);
				}
				else
				{
					pooledArrayBuilder2.Add(item);
				}
			}
			int num = checked(pooledArrayBuilder2.Count + pooledArrayBuilder.Count);
			List<T> list = new List<T>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<T> result = CollectionsMarshal.AsSpan(list);
			pooledArrayBuilder2.CopyTo(result);
			pooledArrayBuilder.CopyTo(result.Slice(pooledArrayBuilder2.Count));
			return list;
		}
		finally
		{
			pooledArrayBuilder.Dispose();
			pooledArrayBuilder2.Dispose();
		}
	}

	public static List<T> SortToList<T>(IEnumerable<T> source, Comparison<T> comparison)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(comparison, "comparison");
		List<T> list = ToList(source);
		SortStable(list, comparison);
		return list;
	}

	public static List<T> WhereSortToList<T>(IEnumerable<T> source, Func<T, bool> predicate, Comparison<T> comparison)
	{
		ArgumentNullException.ThrowIfNull(comparison, "comparison");
		List<T> list = WhereToList(source, predicate);
		SortStable(list, comparison);
		return list;
	}

	public static List<T> WhereOrderByTakeToList<T, TKey>(IEnumerable<T> source, Func<T, bool> predicate, Func<T, TKey> keySelector, int count)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(predicate, "predicate");
		ArgumentNullException.ThrowIfNull(keySelector, "keySelector");
		if (count <= 0)
		{
			return new List<T>();
		}
		List<RankedItem<T, TKey>> list = new List<RankedItem<T, TKey>>(Math.Min(count, GetCountOrZero(source)));
		Comparer<TKey> comparer = Comparer<TKey>.Default;
		long num = 0L;
		foreach (T item in source)
		{
			if (!predicate(item))
			{
				continue;
			}
			RankedItem<T, TKey> rankedItem = new RankedItem<T, TKey>(item, keySelector(item), num++);
			if (list.Count < count)
			{
				list.Add(rankedItem);
				int num2 = list.Count - 1;
				while (num2 > 0)
				{
					int num3 = (num2 - 1) / 2;
					if (CompareRanked(list[num3], rankedItem, comparer) >= 0)
					{
						break;
					}
					list[num2] = list[num3];
					num2 = num3;
				}
				list[num2] = rankedItem;
			}
			else
			{
				if (CompareRanked(rankedItem, list[0], comparer) >= 0)
				{
					continue;
				}
				int num4 = 0;
				while (num4 < list.Count / 2)
				{
					int num5 = num4 * 2 + 1;
					if (num5 + 1 < list.Count && CompareRanked(list[num5 + 1], list[num5], comparer) > 0)
					{
						num5++;
					}
					if (CompareRanked(rankedItem, list[num5], comparer) >= 0)
					{
						break;
					}
					list[num4] = list[num5];
					num4 = num5;
				}
				list[num4] = rankedItem;
			}
		}
		list.Sort((RankedItem<T, TKey> left, RankedItem<T, TKey> right) => CompareRanked(left, right, comparer));
		return SelectToList(list, (RankedItem<T, TKey> item) => item.Item);
	}

	private static int CompareRanked<T, TKey>(RankedItem<T, TKey> left, RankedItem<T, TKey> right, IComparer<TKey> comparer)
	{
		int num = comparer.Compare(left.Key, right.Key);
		if (num == 0)
		{
			return left.Index.CompareTo(right.Index);
		}
		return num;
	}

	public static List<T> SelectManyToList<T>(IReadOnlyList<List<T>> source)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		int num = 0;
		for (int i = 0; i < source.Count; i++)
		{
			num = checked(num + source[i].Count);
		}
		List<T> list = new List<T>(num);
		for (int j = 0; j < source.Count; j++)
		{
			list.AddRange(source[j]);
		}
		return list;
	}

	public static TOut[] SelectManyToArray<TIn, TOut>(IEnumerable<TIn> source, Func<TIn, IEnumerable<TOut>> selector)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(selector, "selector");
		ScratchBuffer<TOut> buffer = default;
		PooledArrayBuilder<TOut> pooledArrayBuilder = new PooledArrayBuilder<TOut>(buffer);
		try
		{
			foreach (TIn item in source)
			{
				foreach (TOut item2 in selector(item))
				{
					pooledArrayBuilder.Add(item2);
				}
			}
			return pooledArrayBuilder.ToArray();
		}
		finally
		{
			pooledArrayBuilder.Dispose();
		}
	}

	public static IEnumerable<T> OrderBy<T, TKey>(IEnumerable<T> source, Func<T, TKey> keySelector)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(keySelector, "keySelector");
		return new OrderedQuery<T, TKey>(source, keySelector);
	}

	public static List<T> OrderByToList<T, TKey>(IEnumerable<T> source, Func<T, TKey> keySelector)
	{
		return OrderByToList(source, keySelector, null);
	}

	public static List<T> OrderByToList<T, TKey>(IEnumerable<T> source, Func<T, TKey> keySelector, IComparer<TKey>? comparer)
	{
		return StableSort<T, TKey, TKey>(source, keySelector, null, comparer, null);
	}

	public static List<T> OrderByDescendingToList<T, TKey>(IEnumerable<T> source, Func<T, TKey> keySelector)
	{
		return OrderByToList(source, keySelector, DescendingComparer<TKey>.Instance);
	}

	public static List<T> OrderByThenByToList<T, TKey1, TKey2>(IEnumerable<T> source, Func<T, TKey1> key1, Func<T, TKey2> key2)
	{
		return OrderByThenByToList(source, key1, key2, null, null);
	}

	public static List<T> OrderByThenByToList<T, TKey1, TKey2>(IEnumerable<T> source, Func<T, TKey1> key1, Func<T, TKey2> key2, IComparer<TKey1>? comparer1, IComparer<TKey2>? comparer2)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(key1, "key1");
		ArgumentNullException.ThrowIfNull(key2, "key2");
		return StableSort(source, key1, key2, comparer1, comparer2);
	}

	public static List<T> OrderByThenByDescendingToList<T, TKey1, TKey2>(IEnumerable<T> source, Func<T, TKey1> key1, Func<T, TKey2> key2)
	{
		return OrderByThenByToList(source, key1, key2, null, DescendingComparer<TKey2>.Instance);
	}

	public static List<T> OrderByDescendingThenByDescendingToList<T, TKey1, TKey2>(IEnumerable<T> source, Func<T, TKey1> key1, Func<T, TKey2> key2)
	{
		return OrderByThenByToList(source, key1, key2, DescendingComparer<TKey1>.Instance, DescendingComparer<TKey2>.Instance);
	}

	public static T[] OrderByToArray<T, TKey>(IEnumerable<T> source, Func<T, TKey> keySelector)
	{
		int[] sortedOrder = GetSortedOrder<T, TKey, TKey>(source, keySelector, null, null, null, out T[] items);
		if (items.Length <= 1)
		{
			return items;
		}
		T[] array = new T[items.Length];
		for (int i = 0; i < sortedOrder.Length; i++)
		{
			array[i] = items[sortedOrder[i]];
		}
		return array;
	}

	private static List<T> StableSort<T, TKey1, TKey2>(IEnumerable<T> source, Func<T, TKey1> key1, Func<T, TKey2>? key2, IComparer<TKey1>? comparer1, IComparer<TKey2>? comparer2)
	{
		int[] sortedOrder = GetSortedOrder(source, key1, key2, comparer1, comparer2, out T[] items);
		List<T> list = new List<T>(items.Length);
		int[] array = sortedOrder;
		foreach (int num in array)
		{
			list.Add(items[num]);
		}
		return list;
	}

	private static int[] GetSortedOrder<T, TKey1, TKey2>(IEnumerable<T> source, Func<T, TKey1> key1, Func<T, TKey2>? key2, IComparer<TKey1>? comparer1, IComparer<TKey2>? comparer2, out T[] items, bool directMaterialization = true)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(key1, "key1");
		items = ToArray(source);
		int num = items.Length;
		if (num == 0)
		{
			return Array.Empty<int>();
		}
		if (directMaterialization && num == 1)
		{
			return new int[1];
		}
		TKey1[] keys1 = new TKey1[num];
		TKey2[] keys2 = ((key2 == null) ? null : new TKey2[num]);
		int[] array = new int[num];
		for (int i = 0; i < num; i++)
		{
			keys1[i] = key1(items[i]);
			array[i] = i;
		}
		if (key2 != null)
		{
			for (int j = 0; j < num; j++)
			{
				keys2[j] = key2(items[j]);
			}
		}
		IComparer<TKey1> firstComparer = comparer1 ?? Comparer<TKey1>.Default;
		IComparer<TKey2> secondComparer = comparer2 ?? Comparer<TKey2>.Default;
		Array.Sort(array, (int left, int right) =>
		{
			int num2 = firstComparer.Compare(keys1[left], keys1[right]);
			if (num2 == 0 && key2 != null)
			{
				num2 = secondComparer.Compare(keys2[left], keys2[right]);
			}
			if (num2 == 0)
			{
				num2 = left - right;
			}
			return num2;
		});
		return array;
	}

	public static T FirstOrDefault<T>(IEnumerable<T> source)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		bool found;
		return TryGetFirst(source, out found);
	}

	private static T TryGetFirst<T>(IEnumerable<T> source, out bool found)
	{
		if (source is DeferredIterator<T> deferredIterator)
		{
			return deferredIterator.TryGetFirst(out found);
		}
		if (source is IList<T> list)
		{
			if (list.Count > 0)
			{
				found = true;
				return list[0];
			}
		}
		else
		{
			using IEnumerator<T> enumerator = source.GetEnumerator();
			if (enumerator.MoveNext())
			{
				found = true;
				return enumerator.Current;
			}
		}
		found = false;
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static T FirstOrDefault<T>(IEnumerable<T> source, Func<T, bool> predicate)
	{
		if (source == null)
		{
			ThrowQueryArgumentNull("source");
		}
		if (predicate == null)
		{
			ThrowQueryArgumentNull("predicate");
		}
		ReadOnlySpan<T> readOnlySpan;
		if (source.GetType() == typeof(T[]))
		{
			readOnlySpan = Unsafe.As<T[]>(source);
		}
		else
		{
			if (!(source.GetType() == typeof(List<T>)))
			{
				return FirstOrDefaultEnumerable(source, predicate);
			}
			readOnlySpan = CollectionsMarshal.AsSpan(Unsafe.As<List<T>>(source));
		}
		ReadOnlySpan<T> readOnlySpan2 = readOnlySpan;
		for (int i = 0; i < readOnlySpan2.Length; i++)
		{
			T val = readOnlySpan2[i];
			if (predicate(val))
			{
				return val;
			}
		}
		return default;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static T FirstOrDefaultEnumerable<T>(IEnumerable<T> source, Func<T, bool> predicate)
	{
		foreach (T item in source)
		{
			if (predicate(item))
			{
				return item;
			}
		}
		return default;
	}

	public static T First<T>(IEnumerable<T> source, Func<T, bool> predicate)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(predicate, "predicate");
		if (TryGetSpan(source, out var span))
		{
			ReadOnlySpan<T> readOnlySpan = span;
			for (int i = 0; i < readOnlySpan.Length; i++)
			{
				T val = readOnlySpan[i];
				if (predicate(val))
				{
					return val;
				}
			}
		}
		else
		{
			foreach (T item in source)
			{
				if (predicate(item))
				{
					return item;
				}
			}
		}
		throw new InvalidOperationException("Sequence contains no matching element");
	}

	public static T LastOrDefault<T>(IEnumerable<T> source)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		if (source is IList<T> list)
		{
			if (list.Count != 0)
			{
				return list[list.Count - 1];
			}
			return default;
		}
		T result = default;
		foreach (T item in source)
		{
			result = item;
		}
		return result;
	}

	public static char LastOrDefault(string source)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		if (source.Length != 0)
		{
			return source[source.Length - 1];
		}
		return '\0';
	}

	public static bool Contains<T>(IEnumerable<T> source, T value)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		if (source is ICollection<T> collection)
		{
			return collection.Contains(value);
		}
		foreach (T item in source)
		{
			if (EqualityComparer<T>.Default.Equals(item, value))
			{
				return true;
			}
		}
		return false;
	}

	public static bool Any<T>(IEnumerable<T> source)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		if (source is ICollection<T> collection)
		{
			return collection.Count != 0;
		}
		if (source is DeferredIterator<T> deferredIterator)
		{
			int count = deferredIterator.GetCount(onlyIfCheap: true);
			if (count >= 0)
			{
				return count != 0;
			}
			deferredIterator.TryGetFirst(out var found);
			return found;
		}
		if (source is IReadOnlyCollection<T> readOnlyCollection)
		{
			return readOnlyCollection.Count != 0;
		}
		if (source is ICollection collection2)
		{
			return collection2.Count != 0;
		}
		using IEnumerator<T> enumerator = source.GetEnumerator();
		return enumerator.MoveNext();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool Any<T>(IEnumerable<T> source, Func<T, bool> predicate)
	{
		if (source == null)
		{
			ThrowQueryArgumentNull("source");
		}
		if (predicate == null)
		{
			ThrowQueryArgumentNull("predicate");
		}
		ReadOnlySpan<T> readOnlySpan;
		if (source.GetType() == typeof(T[]))
		{
			readOnlySpan = Unsafe.As<T[]>(source);
		}
		else
		{
			if (!(source.GetType() == typeof(List<T>)))
			{
				return AnyEnumerable(source, predicate);
			}
			readOnlySpan = CollectionsMarshal.AsSpan(Unsafe.As<List<T>>(source));
		}
		ReadOnlySpan<T> readOnlySpan2 = readOnlySpan;
		for (int i = 0; i < readOnlySpan2.Length; i++)
		{
			T arg = readOnlySpan2[i];
			if (predicate(arg))
			{
				return true;
			}
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool AnyEnumerable<T>(IEnumerable<T> source, Func<T, bool> predicate)
	{
		foreach (T item in source)
		{
			if (predicate(item))
			{
				return true;
			}
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool All<T>(IEnumerable<T> source, Func<T, bool> predicate)
	{
		if (source == null)
		{
			ThrowQueryArgumentNull("source");
		}
		if (predicate == null)
		{
			ThrowQueryArgumentNull("predicate");
		}
		ReadOnlySpan<T> readOnlySpan;
		if (source.GetType() == typeof(T[]))
		{
			readOnlySpan = Unsafe.As<T[]>(source);
		}
		else
		{
			if (!(source.GetType() == typeof(List<T>)))
			{
				return AllEnumerable(source, predicate);
			}
			readOnlySpan = CollectionsMarshal.AsSpan(Unsafe.As<List<T>>(source));
		}
		ReadOnlySpan<T> readOnlySpan2 = readOnlySpan;
		for (int i = 0; i < readOnlySpan2.Length; i++)
		{
			T arg = readOnlySpan2[i];
			if (!predicate(arg))
			{
				return false;
			}
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool AllEnumerable<T>(IEnumerable<T> source, Func<T, bool> predicate)
	{
		foreach (T item in source)
		{
			if (!predicate(item))
			{
				return false;
			}
		}
		return true;
	}

	public static List<TOut> CastToList<TOut>(IEnumerable source)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		if (source is IEnumerable<TOut> source2)
		{
			return ToList(source2);
		}
		List<TOut> list = new List<TOut>((source is ICollection collection) ? collection.Count : 0);
		foreach (object item in source)
		{
			list.Add((TOut)item);
		}
		return list;
	}

	public static List<T> Repeat<T>(T element, int count)
	{
		List<T> list = new List<T>(count);
		for (int i = 0; i < count; i++)
		{
			list.Add(element);
		}
		return list;
	}

	public static T[] RepeatToArray<T>(T element, int count)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(count, "count");
		if (count == 0)
		{
			return Array.Empty<T>();
		}
		T[] array = new T[count];
		Array.Fill(array, element);
		return array;
	}

	public static int[] OrderToArray(IEnumerable<int> source)
	{
		int[] array = ToArray(source);
		Array.Sort(array);
		return array;
	}

	public static List<T> Prepend<T>(IEnumerable<T> source, T value)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		List<T> list = new List<T>(checked(GetCountOrZero(source) + 1));
		list.Add(value);
		list.AddRange(source);
		return list;
	}

	public static List<TOut> WhereSelectToList<TIn, TOut>(IEnumerable<TIn> source, Func<TIn, bool> predicate, Func<TIn, TOut> selector)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(predicate, "predicate");
		ArgumentNullException.ThrowIfNull(selector, "selector");
		ScratchBuffer<TOut> buffer = default;
		PooledArrayBuilder<TOut> pooledArrayBuilder = new PooledArrayBuilder<TOut>(buffer);
		try
		{
			if (source is TIn[] array)
			{
				TIn[] array2 = array;
				foreach (TIn arg in array2)
				{
					if (predicate(arg))
					{
						pooledArrayBuilder.Add(selector(arg));
					}
				}
			}
			else if (source is List<TIn> list)
			{
				Span<TIn> span = CollectionsMarshal.AsSpan(list);
				for (int i = 0; i < span.Length; i++)
				{
					TIn arg2 = span[i];
					if (predicate(arg2))
					{
						pooledArrayBuilder.Add(selector(arg2));
					}
				}
			}
			else
			{
				foreach (TIn item in source)
				{
					if (predicate(item))
					{
						pooledArrayBuilder.Add(selector(item));
					}
				}
			}
			return pooledArrayBuilder.ToList();
		}
		finally
		{
			pooledArrayBuilder.Dispose();
		}
	}

	public static TOut[] WhereSelectToArray<TIn, TOut>(IEnumerable<TIn> source, Func<TIn, bool> predicate, Func<TIn, TOut> selector)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(predicate, "predicate");
		ArgumentNullException.ThrowIfNull(selector, "selector");
		ScratchBuffer<TOut> buffer = default;
		PooledArrayBuilder<TOut> pooledArrayBuilder = new PooledArrayBuilder<TOut>(buffer);
		try
		{
			if (source is TIn[] array)
			{
				TIn[] array2 = array;
				foreach (TIn arg in array2)
				{
					if (predicate(arg))
					{
						pooledArrayBuilder.Add(selector(arg));
					}
				}
			}
			else if (source is List<TIn> list)
			{
				Span<TIn> span = CollectionsMarshal.AsSpan(list);
				for (int i = 0; i < span.Length; i++)
				{
					TIn arg2 = span[i];
					if (predicate(arg2))
					{
						pooledArrayBuilder.Add(selector(arg2));
					}
				}
			}
			else
			{
				foreach (TIn item in source)
				{
					if (predicate(item))
					{
						pooledArrayBuilder.Add(selector(item));
					}
				}
			}
			return pooledArrayBuilder.ToArray();
		}
		finally
		{
			pooledArrayBuilder.Dispose();
		}
	}

	public static int FindIndex<T>(IReadOnlyList<T> source, Predicate<T> predicate)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(predicate, "predicate");
		for (int i = 0; i < source.Count; i++)
		{
			if (predicate(source[i]))
			{
				return i;
			}
		}
		return -1;
	}

	public static int IndexOf<T>(IReadOnlyList<T> source, T value)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		EqualityComparer<T> equalityComparer = EqualityComparer<T>.Default;
		for (int i = 0; i < source.Count; i++)
		{
			if (equalityComparer.Equals(source[i], value))
			{
				return i;
			}
		}
		return -1;
	}

	public static void SortStable<T>(List<T> source, Comparison<T> comparison)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(comparison, "comparison");
		int count = source.Count;
		if (count < 2)
		{
			return;
		}
		if (count <= 16)
		{
			InsertionSort(source, 0, count, comparison);
			return;
		}
		T[] array = ArrayPool<T>.Shared.Rent(count);
		try
		{
			MergeSort(source, array, 0, count, comparison);
		}
		finally
		{
			if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
			{
				Array.Clear(array, 0, count);
			}
			ArrayPool<T>.Shared.Return(array);
		}
	}

	private static void MergeSort<T>(List<T> source, T[] buffer, int start, int end, Comparison<T> comparison)
	{
		if (end - start <= 16)
		{
			InsertionSort(source, start, end, comparison);
			return;
		}
		int num = start + (end - start) / 2;
		MergeSort(source, buffer, start, num, comparison);
		MergeSort(source, buffer, num, end, comparison);
		if (comparison(source[num], source[num - 1]) < 0)
		{
			int num2 = start;
			int num3 = num;
			int num4 = start;
			while (num2 < num && num3 < end)
			{
				buffer[num4++] = ((comparison(source[num3], source[num2]) < 0) ? source[num3++] : source[num2++]);
			}
			while (num2 < num)
			{
				buffer[num4++] = source[num2++];
			}
			while (num3 < end)
			{
				buffer[num4++] = source[num3++];
			}
			for (int i = start; i < end; i++)
			{
				source[i] = buffer[i];
			}
		}
	}

	private static void InsertionSort<T>(List<T> source, int start, int end, Comparison<T> comparison)
	{
		for (int i = start + 1; i < end; i++)
		{
			T val = source[i];
			int num = i - 1;
			while (num >= start && comparison(val, source[num]) < 0)
			{
				source[num + 1] = source[num];
				num--;
			}
			source[num + 1] = val;
		}
	}

	public static Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(keySelector, "keySelector");
		ArgumentNullException.ThrowIfNull(elementSelector, "elementSelector");
		Dictionary<TKey, TElement> dictionary = new Dictionary<TKey, TElement>(GetCountOrZero(source));
		if (source is TSource[] array)
		{
			TSource[] array2 = array;
			foreach (TSource arg in array2)
			{
				dictionary.Add(keySelector(arg), elementSelector(arg));
			}
		}
		else if (source is List<TSource> list)
		{
			foreach (TSource item in list)
			{
				dictionary.Add(keySelector(item), elementSelector(item));
			}
		}
		else
		{
			foreach (TSource item2 in source)
			{
				dictionary.Add(keySelector(item2), elementSelector(item2));
			}
		}
		return dictionary;
	}

	private static int GetCountOrZero<T>(IEnumerable<T> source)
	{
		if (source is ICollection<T> collection)
		{
			return collection.Count;
		}
		if (!(source is IReadOnlyCollection<T> readOnlyCollection))
		{
			return 0;
		}
		return readOnlyCollection.Count;
	}
}
