using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Effect;
using CSharpScript.Game.LevelGamePlay.Common;
using CSharpScript.Game.Module.TowerDefenseEvent.Model;
using UnrealEngine;

public class TowerDefenseEventPreviewMonsterSpawner
{
	private static readonly Pool<TowerDefenseEventSplineMonsterSpawner> SplineSpawnerPool;

	private int SpawnedUid = 1;

	private readonly Dictionary<int, TowerDefenseEventSplineMonsterSpawner> SplineMonsterSpawners = new Dictionary<int, TowerDefenseEventSplineMonsterSpawner>();

	private readonly List<int> PreviewSplineIds = new List<int>();

	private readonly Dictionary<int, int> SpawnedSplines = new Dictionary<int, int>();

	static TowerDefenseEventPreviewMonsterSpawner()
	{
		SplineSpawnerPool = new Pool<TowerDefenseEventSplineMonsterSpawner>(10, (Func<TowerDefenseEventSplineMonsterSpawner>)(() => new TowerDefenseEventSplineMonsterSpawner()), (Action<TowerDefenseEventSplineMonsterSpawner>)null);
	}

	public void Init(Dictionary<int, TrapDefenseMonsterPbGroup> data)
	{
		Reset();
		InitPreviewMonsters(data);
		PreviewSplines();
	}

	private void PreviewSplines()
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Invalid comparison between Unknown and I4
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		TowerDefenseEventModel.Instance.GetWaveSplineIds(PreviewSplineIds);
		foreach (int previewSplineId in PreviewSplineIds)
		{
			if (GameSplineModel.Instance.LoadAndGetSplineComponent(previewSplineId, 0, EIdType.SimpleCombatPreviewId) == null)
			{
				GameSplineModel.Instance.ReleaseSpline(previewSplineId, 0L, EIdType.SimpleCombatPreviewId);
				Log.Instance.Error((ELogModule)280, (ELogAuthor)61, "预览怪物组样条线加载失败", new ReadOnlySpan<(string, object)>(("splineId", (object)previewSplineId)));
				continue;
			}
			TsGameSplineActor splineActorBySplineId = GameSplineModel.Instance.GetSplineActorBySplineId(previewSplineId);
			ISplineType? splineData = splineActorBySplineId.SplineData;
			if (splineData == null || (int)splineData.Type != 3)
			{
				GameSplineModel.Instance.ReleaseSpline(previewSplineId, 0L, EIdType.SimpleCombatPreviewId);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("splineId", previewSplineId);
				ref(string, object) reference = ref buffer[1];
				ISplineType? splineData2 = splineActorBySplineId.SplineData;
				reference = ("splineType", (splineData2 != null) ? new Nullable(splineData2.Type) : ((Nullable)null));
				instance.Error((ELogModule)280, (ELogAuthor)61, "预览怪物组样条线类型错误", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				ISplineType? splineData3 = splineActorBySplineId.SplineData;
				IEffectSpline val = (IEffectSpline)(object)((splineData3 is IEffectSpline) ? splineData3 : null);
				int num = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(MathUtils.Instance.DefaultTransformDouble), val.Effect, "TowerDefenseEventPreviewMonsterSpawner.PreviewSplines", new EffectContext(null, (UObject?)(object)splineActorBySplineId));
				if (EffectSystem.Instance.IsValid(num))
				{
					EffectSystem.Instance.GetEffectActor(num).K2_AttachToActor((AActor?)(object)splineActorBySplineId, (Nullable)null, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, bWeldSimulatedBodies: false);
					EffectSystem.Instance.SetEffectIgnoreVisibilityOptimize(num, ignore: true);
				}
				SpawnedSplines[previewSplineId] = num;
			}
		}
	}

	private void ReleaseSplines()
	{
		foreach (KeyValuePair<int, int> spawnedSpline in SpawnedSplines)
		{
			int key = spawnedSpline.Key;
			int value = spawnedSpline.Value;
			GameSplineModel.Instance.ReleaseSpline(key, 0L, EIdType.SimpleCombatPreviewId);
			if (EffectSystem.Instance.IsValid(value))
			{
				EffectSystem.Instance.StopEffectById(value, "TowerDefenseEventPreviewMonsterSpawner.ReleaseSplines", immediately: true);
			}
		}
		SpawnedSplines.Clear();
		PreviewSplineIds.Clear();
	}

	private void InitPreviewMonsters(Dictionary<int, TrapDefenseMonsterPbGroup> data)
	{
		foreach (int key in data.Keys)
		{
			if (data.TryGetValue(key, out TrapDefenseMonsterPbGroup value) && value != null && value.MonsterConfigIds != null && value.MonsterConfigIds.Count != 0)
			{
				int num = key;
				TowerDefenseEventSplineMonsterSpawner towerDefenseEventSplineMonsterSpawner = SplineSpawnerPool.Get();
				if (towerDefenseEventSplineMonsterSpawner == null)
				{
					towerDefenseEventSplineMonsterSpawner = SplineSpawnerPool.Create();
				}
				towerDefenseEventSplineMonsterSpawner.Init(this, num, value);
				SplineMonsterSpawners[num] = towerDefenseEventSplineMonsterSpawner;
			}
		}
	}

	public int GetSpawnUid()
	{
		SpawnedUid += 2;
		return SpawnedUid;
	}

	public void OnTick(float delta)
	{
		if (SplineMonsterSpawners.Count == 0)
		{
			return;
		}
		foreach (TowerDefenseEventSplineMonsterSpawner value in SplineMonsterSpawners.Values)
		{
			value.OnTick(delta);
		}
	}

	private void ReleaseSplineSpawners()
	{
		foreach (TowerDefenseEventSplineMonsterSpawner value in SplineMonsterSpawners.Values)
		{
			value.Reset();
			SplineSpawnerPool.Put(value);
		}
		SplineMonsterSpawners.Clear();
	}

	public void RemovePreviewMonster(long uid)
	{
		foreach (TowerDefenseEventSplineMonsterSpawner value in SplineMonsterSpawners.Values)
		{
			value.RemovePreviewMonster(uid);
		}
	}

	public void Reset()
	{
		SpawnedUid = 1;
		ReleaseSplines();
		ReleaseSplineSpawners();
	}

	public void Clear()
	{
		Reset();
		SplineSpawnerPool.Clear();
	}
}
