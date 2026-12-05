using System;
using System.Collections.Generic;

public class SimplePool<T>
{
	private readonly List<T> UnusedList = new List<T>();

	public T? Get()
	{
		if (UnusedList.Count <= 0)
		{
			return default;
		}
		T result = UnusedList[UnusedList.Count - 1];
		UnusedList.RemoveAt(UnusedList.Count - 1);
		return result;
	}

	public void PreloadAdd(T target)
	{
		if (target == null)
		{
			Log.Instance.Error((ELogModule)15, (ELogAuthor)17, "无效对象", new ReadOnlySpan<(string, object)>(("target", (object)target)));
		}
		UnusedList.Add(target);
	}

	public void Release(T target)
	{
		if (target == null)
		{
			Log.Instance.Error((ELogModule)15, (ELogAuthor)17, "无效对象", new ReadOnlySpan<(string, object)>(("target", (object)target)));
		}
		UnusedList.Add(target);
	}

	public void Clear()
	{
		UnusedList.Clear();
	}
}
