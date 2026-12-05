using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueActorPool
{
	private readonly Dictionary<string, MapUiActorFactory> FactoryMap = new Dictionary<string, MapUiActorFactory>();

	private UUIItem? PoolRootActor;

	private float PeriodDeltaTime;

	private const int TICK_GARBAGE_MAXCOUNT = 10;

	public const int PROCESSING_INTERVAL = 100;

	public void Init()
	{
		PoolRootActor = UiLayer.Instance.GetLayerRootUiItem(ELayerType.Pool);
		if (PoolRootActor == null)
		{
			Log.Instance.Error((ELogModule)15, (ELogAuthor)38, "[MapRogueActorPool] 初始缓存池有问题,挂载根节点为空", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void Tick(float deltaTime)
	{
		PeriodDeltaTime += deltaTime;
		if (PeriodDeltaTime < 100f)
		{
			return;
		}
		PeriodDeltaTime = 0f;
		int num = 0;
		foreach (MapUiActorFactory value in FactoryMap.Values)
		{
			num += value.GarbageCollect(10);
			if (num >= 10)
			{
				break;
			}
		}
	}

	public void Clear()
	{
		foreach (MapUiActorFactory value in FactoryMap.Values)
		{
			value.Clear();
		}
		PoolRootActor = null;
		FactoryMap.Clear();
	}

	public void CancelLoad()
	{
		foreach (MapUiActorFactory value in FactoryMap.Values)
		{
			value.CancelLoad();
		}
	}

	private MapUiActorFactory TryGetFactory(string path)
	{
		if (!FactoryMap.TryGetValue(path, out MapUiActorFactory value))
		{
			value = new MapUiActorFactory(path, PoolRootActor);
			FactoryMap[path] = value;
		}
		return value;
	}

	public UniTask<UiPoolActor?> GetAsync(string path, UUIItem? parent = null)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		return TryGetFactory(path).GetAsync(path, parent);
	}

	public void RecycleAsync(UiPoolActor uiPoolActor, string path)
	{
		TryGetFactory(path).Release(uiPoolActor);
	}
}
