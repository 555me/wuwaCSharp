using System;
using System.Collections.Generic;

public class PhantomManageViewModelBase<T> where T : Enum
{
	protected readonly Dictionary<T, object> DataMap = new Dictionary<T, object>();

	protected List<Action<T>> CallbackList = new List<Action<T>>();

	protected void SetData(T key, object value, bool notNotify = false)
	{
		if (DataMap.ContainsKey(key))
		{
			DataMap[key] = value;
		}
		else
		{
			DataMap.Add(key, value);
		}
		if (!notNotify)
		{
			Notify(key);
		}
	}

	protected object? GetData(T key)
	{
		if (DataMap.TryGetValue(key, out object value))
		{
			return value;
		}
		return null;
	}

	public void Bind(Action<T> callback)
	{
		if (!CallbackList.Contains(callback))
		{
			CallbackList.Add(callback);
		}
	}

	public void UnBind(Action<T> callback)
	{
		int num = CallbackList.IndexOf(callback);
		if (num != -1)
		{
			CallbackList.RemoveAt(num);
		}
	}

	public void Clear()
	{
		CallbackList = new List<Action<T>>();
	}

	protected void Notify(T key)
	{
		foreach (Action<T> callback in CallbackList)
		{
			callback(key);
		}
	}
}
