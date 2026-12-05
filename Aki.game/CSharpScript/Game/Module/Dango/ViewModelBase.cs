using System.Collections.Generic;

namespace CSharpScript.Game.Module.Dango;

public class ViewModelBase<T>
{
	protected readonly Dictionary<T, object?> DataMap = new Dictionary<T, object>();

	protected List<TCallback<T>> CallbackList = new List<TCallback<T>>();

	protected void SetData(T key, object? value, bool notNotify = false)
	{
		DataMap[key] = value;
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

	public void Bind(TCallback<T> callback)
	{
		if (!CallbackList.Contains(callback))
		{
			CallbackList.Add(callback);
		}
	}

	public void UnBind(TCallback<T> callback)
	{
		int num = CallbackList.IndexOf(callback);
		if (num != -1)
		{
			CallbackList.RemoveAt(num);
		}
	}

	public void Clear()
	{
		CallbackList = new List<TCallback<T>>();
	}

	protected void Notify(T key)
	{
		foreach (TCallback<T> callback in CallbackList)
		{
			callback(key);
		}
	}
}
