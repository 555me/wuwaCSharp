using System;
using System.Collections.Generic;

public class AssetElementBundleBase
{
	public Nullable Promise;

	public List<Action<ELoadResultType>>? Callbacks;

	public EResourceLoadPriority LoadPriority = (EResourceLoadPriority)100;

	protected ELoadResultType LoadStateInternal;

	public bool IsDestroy;

	public ELoadResultType LoadState
	{
		get
		{
			return LoadStateInternal;
		}
		set
		{
			LoadStateInternal = value;
		}
	}

	public void AddCallback(Action<ELoadResultType> callback)
	{
		if (callback != null)
		{
			if (Callbacks == null)
			{
				Callbacks = new List<Action<ELoadResultType>>();
			}
			Callbacks.Add(callback);
		}
	}

	public void DoCallback(ELoadResultType result)
	{
		if (Callbacks == null || Callbacks.Count == 0)
		{
			return;
		}
		foreach (Action<ELoadResultType> callback in Callbacks)
		{
			callback(result);
		}
		Callbacks = null;
	}

	public void ClearCallback()
	{
		Callbacks = null;
	}

	public virtual void Clear()
	{
		if (Callbacks != null)
		{
			DoCallback(ELoadResultType.Destroy);
		}
		Callbacks = null;
		IsDestroy = true;
	}

	public virtual void PrintDebugInfo()
	{
	}

	public AssetElementBundleBase()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
	}
}
