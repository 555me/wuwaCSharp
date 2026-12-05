using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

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
		return DataMap.GetValueOrDefault(key);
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
		CallbackList.Remove(callback);
	}

	public void Clear()
	{
		CallbackList.Clear();
	}

	protected void Notify(T key)
	{
		foreach (Action<T> callback in CallbackList)
		{
			callback(key);
		}
	}
}
