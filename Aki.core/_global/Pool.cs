using System;
using System.Collections.Generic;

public class Pool<T> where T : class
{
	private readonly List<T> UnusedList = new List<T>();

	private readonly WeakSet<T> UsedSet = new WeakSet<T>();

	private int UsedSize;

	private readonly int Capacity;

	private readonly Func<T?>? Creator;

	private readonly Action<T>? Clearer;

	public int Size => UsedSize + UnusedList.Count;

	public Pool(int capacity, Func<T> creator, Action<T>? clearer = null)
	{
		Capacity = capacity;
		Creator = creator;
		Clearer = clearer;
	}

	public T? Create()
	{
		if (Creator == null)
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)1, "创建器不存在", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		T val = Creator();
		if (val == null)
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)1, "创建器创建值为空", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		UsedSize++;
		UsedSet.Add(val);
		return val;
	}

	public T? Get()
	{
		if (UnusedList.Count <= 0)
		{
			return null;
		}
		T val = UnusedList[UnusedList.Count - 1];
		UnusedList.RemoveAt(UnusedList.Count - 1);
		UsedSize++;
		UsedSet.Add(val);
		return val;
	}

	public bool Put(T? value)
	{
		if (value == null)
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)1, "无效对象", ("value", (object)value));
			return false;
		}
		if (!UsedSet.Remove(value))
		{
			Log.Instance.Error((ELogModule)15, (ELogAuthor)1, "非池中对象", ("value", (object)value));
			return false;
		}
		UsedSize--;
		if (Size < Capacity)
		{
			UnusedList.Add(value);
			return true;
		}
		if (Clearer != null)
		{
			Clearer(value);
		}
		return false;
	}

	public void Clear()
	{
		foreach (T unused in UnusedList)
		{
			if (Clearer != null)
			{
				Clearer(unused);
			}
		}
		UnusedList.Clear();
		UsedSize = 0;
		UsedSet.Clear();
	}
}
