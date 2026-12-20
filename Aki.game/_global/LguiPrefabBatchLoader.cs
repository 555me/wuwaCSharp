using System;
using System.Collections.Generic;
using UnrealEngine;

internal sealed class LguiPrefabBatchLoader
{
	private readonly IReadOnlyList<string> Paths;

	private readonly EResourceLoadPriority Priority;

	private readonly string MemoryTag;

	private readonly LguiPrefabLoader[] Loaders;

	private Action<LguiPrefabBatchLoader>? OnFinish;

	private int FinishedCount;

	private bool IsFinished;

	private bool IsReleased;

	public int Count { get; }

	public LguiPrefabBatchLoader(IReadOnlyList<string> paths, EResourceLoadPriority priority, string memoryTag, Action<LguiPrefabBatchLoader> onFinish)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Paths = paths;
		Priority = priority;
		MemoryTag = memoryTag;
		OnFinish = onFinish;
		Count = paths.Count;
		Loaders = new LguiPrefabLoader[Count];
	}

	public UPrefabAsset? GetPrefab(int index)
	{
		return Loaders[index]?.Prefab;
	}

	public void Start()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (IsReleased)
		{
			return;
		}
		if (Count == 0)
		{
			Finish();
			return;
		}
		for (int i = 0; i < Count; i++)
		{
			Loaders[i] = new LguiPrefabLoader(Paths[i], Priority, MemoryTag, OnItemFinish);
		}
		LguiPrefabLoader[] loaders = Loaders;
		for (int j = 0; j < loaders.Length; j++)
		{
			loaders[j].Start();
		}
	}

	public void Release()
	{
		if (!IsReleased)
		{
			IsReleased = true;
			OnFinish = null;
			LguiPrefabLoader[] loaders = Loaders;
			for (int i = 0; i < loaders.Length; i++)
			{
				loaders[i]?.Release();
			}
		}
	}

	private void OnItemFinish(LguiPrefabLoader _)
	{
		FinishedCount++;
		if (FinishedCount >= Count)
		{
			Finish();
		}
	}

	private void Finish()
	{
		if (!IsFinished && !IsReleased)
		{
			IsFinished = true;
			Action<LguiPrefabBatchLoader>? onFinish = OnFinish;
			OnFinish = null;
			onFinish?.Invoke(this);
		}
	}
}
