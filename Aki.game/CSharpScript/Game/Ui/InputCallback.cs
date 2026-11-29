using System.Collections.Generic;

namespace CSharpScript.Game.Ui;

internal class InputCallback<T>
{
	private InputIdentification? InputIdentification;

	private readonly List<TInputHandle<T>> CallbackList = new List<TInputHandle<T>>();

	private readonly List<TInputHandle<T>> PendingAddCallbackList = new List<TInputHandle<T>>();

	private readonly List<TInputHandle<T>> PendingRemoveCallbackList = new List<TInputHandle<T>>();

	private bool IsCalling;

	public InputCallback(string name)
	{
		InputIdentification = new InputIdentification(name);
	}

	public void Call(T value)
	{
		IsCalling = true;
		foreach (TInputHandle<T> callback in CallbackList)
		{
			callback(InputIdentification.Name, value, InputIdentification);
		}
		TryAddAllPendingCallback();
		TryRemoveAllPendingCallback();
		IsCalling = false;
	}

	public void Add(TInputHandle<T> callback)
	{
		if (IsCalling)
		{
			PendingAddCallbackList.Add(callback);
		}
		else
		{
			CallbackList.Add(callback);
		}
	}

	private void TryAddAllPendingCallback()
	{
		if (PendingAddCallbackList.Count <= 0)
		{
			return;
		}
		foreach (TInputHandle<T> pendingAddCallback in PendingAddCallbackList)
		{
			CallbackList.Add(pendingAddCallback);
		}
		PendingAddCallbackList.Clear();
	}

	public void Remove(TInputHandle<T> callback)
	{
		if (IsCalling)
		{
			PendingRemoveCallbackList.Add(callback);
			return;
		}
		int num = CallbackList.IndexOf(callback);
		if (num >= 0)
		{
			CallbackList.RemoveAt(num);
		}
	}

	private void TryRemoveAllPendingCallback()
	{
		if (PendingRemoveCallbackList.Count <= 0)
		{
			return;
		}
		foreach (TInputHandle<T> pendingRemoveCallback in PendingRemoveCallbackList)
		{
			int num = CallbackList.IndexOf(pendingRemoveCallback);
			if (num >= 0)
			{
				CallbackList.RemoveAt(num);
			}
		}
		PendingRemoveCallbackList.Clear();
	}

	public void Clear()
	{
		InputIdentification = null;
		CallbackList.Clear();
	}

	public int Length()
	{
		return CallbackList.Count;
	}
}
