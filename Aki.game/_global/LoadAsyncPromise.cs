using System;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class LoadAsyncPromise<T> where T : UObject
{
	private int HandleIdInternal = -1;

	private readonly CustomPromise<T> CustomPromiseObject;

	public CustomPromise<T> CustomPromise => CustomPromiseObject;

	public UniTask<T> Promise
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return CustomPromise.Promise;
		}
	}

	public int HandleId => HandleIdInternal;

	public LoadAsyncPromise(string path, EResourceLoadPriority priority = (EResourceLoadPriority)100)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		CustomPromiseObject = new CustomPromise<T>();
		LoadAsync(path, priority);
	}

	private void LoadAsync(string path, EResourceLoadPriority priority = (EResourceLoadPriority)100)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected I4, but got Unknown
		HandleIdInternal = ResourceSystem.Instance.LoadAsync<T>(path, (Action<T, string>)((T asset, string text) =>
		{
			CustomPromise.SetResult(asset);
		}), (int)priority, "Ui.LoadAsync");
	}

	public void CancelAsyncLoad()
	{
		if (HandleId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(HandleId);
			HandleIdInternal = -1;
			CustomPromiseObject.SetResult(default(T));
		}
	}
}
