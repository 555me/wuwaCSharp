using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Skin;

public class ViewModelBase<T>
{
	protected readonly Dictionary<T, object> DataMap = new Dictionary<T, object>();

	protected List<Action<T>> CallbackList = new List<Action<T>>();

	protected void SetData(T key, object value, bool notNotify = false)
	{
		DataMap[key] = value;
		if (!notNotify)
		{
			Notify(key);
		}
	}

	protected object? GetData(T key)
	{
		DataMap.TryGetValue(key, out object value);
		return value;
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
		for (int i = 0; i < CallbackList.Count; i++)
		{
			CallbackList[i](key);
		}
	}
}
