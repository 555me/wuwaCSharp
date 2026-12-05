using System;
using System.Collections.Generic;

public class ImmutableArray<T> : List<T>
{
	public int length
	{
		get
		{
			return Count;
		}
		set
		{
			LogError("set length");
		}
	}

	public new void Add(T item)
	{
		LogError("Add");
	}

	public new void AddRange(IEnumerable<T> collection)
	{
		LogError("AddRange");
	}

	public new void Clear()
	{
		LogError("Clear");
	}

	public new void Insert(int index, T item)
	{
		LogError("Insert");
	}

	public new void InsertRange(int index, IEnumerable<T> collection)
	{
		LogError("InsertRange");
	}

	public new bool Remove(T item)
	{
		LogError("Remove");
		return false;
	}

	public new int RemoveAll(Predicate<T> match)
	{
		LogError("RemoveAll");
		return 0;
	}

	public new void RemoveAt(int index)
	{
		LogError("RemoveAt");
	}

	public new void RemoveRange(int index, int count)
	{
		LogError("RemoveRange");
	}

	public new void Reverse()
	{
		LogError("Reverse");
	}

	public new void Reverse(int index, int count)
	{
		LogError("Reverse");
	}

	public new void Sort()
	{
		LogError("Sort");
	}

	public new void Sort(Comparison<T> comparison)
	{
		LogError("Sort");
	}

	public new void Sort(IComparer<T> comparer)
	{
		LogError("Sort");
	}

	public new void Sort(int index, int count, IComparer<T> comparer)
	{
		LogError("Sort");
	}

	public int push(params T[] items)
	{
		LogError("push");
		return 0;
	}

	public T? pop()
	{
		LogError("pop");
		return default;
	}

	public T? shift()
	{
		LogError("shift");
		return default;
	}

	public int unshift(params T[] items)
	{
		LogError("unshift");
		return 0;
	}

	public T[] splice(int start, int? deleteCount = null, params T[] items)
	{
		LogError("splice");
		return new T[0];
	}

	public ImmutableArray<T> fill(T value, int? start = null, int? end = null)
	{
		LogError("fill");
		return this;
	}

	public ImmutableArray<T> copyWithin(int target, int start, int? end = null)
	{
		LogError("copyWithin");
		return this;
	}

	public List<T> concat(params T[][] items)
	{
		List<T> list = new List<T>(this);
		foreach (T[] collection in items)
		{
			list.AddRange(collection);
		}
		return list;
	}

	public List<U> map<U>(Func<T, int, IList<T>, U> callbackfn)
	{
		List<U> list = new List<U>(Count);
		for (int i = 0; i < Count; i++)
		{
			list.Add(callbackfn(base[i], i, this));
		}
		return list;
	}

	public List<T> slice(int? start = null, int? end = null)
	{
		int num = start.GetValueOrDefault();
		int num2 = end ?? Count;
		if (num < 0)
		{
			num = Count + num;
		}
		if (num2 < 0)
		{
			num2 = Count + num2;
		}
		num = Math.Max(0, Math.Min(num, Count));
		num2 = Math.Max(0, Math.Min(num2, Count));
		int num3 = Math.Max(0, num2 - num);
		if (num3 == 0 || num >= Count)
		{
			return new List<T>();
		}
		return GetRange(num, num3);
	}

	public List<T> filter(Func<T, int, IList<T>, bool> predicate)
	{
		List<T> list = new List<T>();
		for (int i = 0; i < Count; i++)
		{
			if (predicate(base[i], i, this))
			{
				list.Add(base[i]);
			}
		}
		return list;
	}

	private void LogError(string funcName)
	{
		Log.Instance.Error((ELogModule)8, (ELogAuthor)63, "ImmutableArray 不允许修改", ("函数名", (object)funcName));
	}
}
