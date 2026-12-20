using System;
using UnrealEngine;

internal sealed class LguiPrefabLoader
{
	private readonly EResourceLoadPriority Priority;

	private readonly string MemoryTag;

	private Action<LguiPrefabLoader>? OnFinish;

	private LguiPrefabTexturePreloader? Preloader;

	private int LoadingId = -1;

	private bool IsPrefabCallbackInvoked;

	private bool IsFinished;

	private bool IsReleased;

	public string Path { get; }

	public UPrefabAsset? Prefab { get; private set; }

	public LguiPrefabLoader(string path, EResourceLoadPriority priority, string memoryTag, Action<LguiPrefabLoader> onFinish)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Path = path;
		Priority = priority;
		MemoryTag = memoryTag;
		OnFinish = onFinish;
	}

	public void Start()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		int loadingId = ResourceSystem.Instance.LoadAsync<UPrefabAsset>(Path, (Action<UPrefabAsset, string>)OnPrefabLoaded, Priority, MemoryTag);
		if (!IsPrefabCallbackInvoked)
		{
			LoadingId = loadingId;
		}
	}

	public void Release()
	{
		if (!IsReleased)
		{
			IsReleased = true;
			OnFinish = null;
			if (LoadingId != -1)
			{
				ResourceSystem.Instance.CancelAsyncLoad(LoadingId);
				LoadingId = -1;
			}
			Preloader?.Release();
			Preloader = null;
			Prefab = null;
		}
	}

	private void OnPrefabLoaded(UPrefabAsset? prefab, string _)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected I4, but got Unknown
		IsPrefabCallbackInvoked = true;
		LoadingId = -1;
		if (IsReleased)
		{
			return;
		}
		if (prefab == null || !((UnrealObject)prefab).IsValid())
		{
			Log.Instance.Error((ELogModule)168, (ELogAuthor)44, "资源加载失败,资源不存在", new ReadOnlySpan<(string, object)>(("path", (object)Path)));
			Finish();
			return;
		}
		Prefab = prefab;
		LguiPrefabTexturePreloader lguiPrefabTexturePreloader = LguiPrefabTexturePreloader.Preload(prefab, OnTexturesFinish, (int)Priority, MemoryTag);
		if (IsReleased)
		{
			lguiPrefabTexturePreloader.Release();
		}
		else
		{
			Preloader = lguiPrefabTexturePreloader;
		}
	}

	private void OnTexturesFinish(LguiPrefabTexturePreloader finishedPreloader)
	{
		if (IsReleased)
		{
			finishedPreloader.Release();
			return;
		}
		Preloader = finishedPreloader;
		Finish();
	}

	private void Finish()
	{
		if (!IsFinished && !IsReleased)
		{
			IsFinished = true;
			Action<LguiPrefabLoader>? onFinish = OnFinish;
			OnFinish = null;
			onFinish?.Invoke(this);
		}
	}
}
