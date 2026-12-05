using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.LevelGamePlay.Common;
using CSharpScript.Game.Module.TowerDefenseEvent;
using CSharpScript.Game.Module.TowerDefenseEvent.Define;
using CSharpScript.Game.Module.TowerDefenseEvent.Model;
using UnrealEngine;

internal class TowerDefenseEventSplineMonsterSpawner
{
	private TowerDefenseEventPreviewMonsterSpawner? Owner;

	private int SplineId;

	private double SpawnDelay;

	private double SpawnInterval;

	private readonly List<ITowerDefenseEventMonsterInfo> PreviewMonsters = new List<ITowerDefenseEventMonsterInfo>();

	private readonly Dictionary<long, ITowerDefenseEventMonsterInfo> SpawnedMonsters = new Dictionary<long, ITowerDefenseEventMonsterInfo>();

	private double SpawnTimestamp;

	private int SpawnIndex;

	public void Init(TowerDefenseEventPreviewMonsterSpawner owner, int splineId, TrapDefenseMonsterPbGroup group)
	{
		Owner = owner;
		SplineId = splineId;
		SpawnDelay = TimeUtil.Instance.SetTimeMillisecond(group.PreviewDelayTime);
		SpawnInterval = TimeUtil.Instance.SetTimeMillisecond(group.PreviewIntervalTime);
		SpawnTimestamp = SpawnDelay;
		SpawnIndex = 0;
		foreach (int monsterConfigId in group.MonsterConfigIds)
		{
			TowerDefenseEventMonsterModel towerDefenseEventMonsterModel = TowerDefenseEventMonsterModel.InitFromConfigId(monsterConfigId);
			string text = TowerDefenseEventConfig.FillUpModelInfo(towerDefenseEventMonsterModel);
			if (text != null)
			{
				Log instance = Log.Instance;
				string text2 = "初始化预览怪物失败: " + text;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("configId", towerDefenseEventMonsterModel.ConfigId);
				buffer[1] = ("templateId", towerDefenseEventMonsterModel.TemplateId);
				buffer[2] = ("combatId", towerDefenseEventMonsterModel.CombatId);
				buffer[3] = ("subTypeId", towerDefenseEventMonsterModel.SubTypeId);
				instance.Error((ELogModule)280, (ELogAuthor)61, text2, (ReadOnlySpan<(string, object)>)buffer);
				towerDefenseEventMonsterModel.Release();
			}
			else
			{
				PreviewMonsters.Add(towerDefenseEventMonsterModel);
			}
		}
	}

	public void OnTick(float delta)
	{
		if (PreviewMonsters.Count != 0 && !(delta > 1000f))
		{
			SpawnTimestamp -= delta;
			if (!(SpawnTimestamp > 0.0))
			{
				SpawnIndex %= PreviewMonsters.Count;
				SpawnPreviewMonster();
				SpawnTimestamp = SpawnTimestamp % SpawnInterval + SpawnInterval;
				SpawnIndex++;
			}
		}
	}

	private void SpawnPreviewMonster()
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		ITowerDefenseEventMonsterInfo towerDefenseEventMonsterInfo = PreviewMonsters[SpawnIndex];
		if (towerDefenseEventMonsterInfo == null)
		{
			return;
		}
		int spawnUid = Owner.GetSpawnUid();
		USplineComponent val = null;
		if (SplineId != 0)
		{
			val = GameSplineModel.Instance.LoadAndGetSplineComponent(SplineId, spawnUid, EIdType.SimpleCombatPreviewId);
			if (val == null)
			{
				GameSplineModel.Instance.ReleaseSpline(SplineId, spawnUid, EIdType.SimpleCombatPreviewId);
			}
		}
		if (val == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("configId", towerDefenseEventMonsterInfo.ConfigId);
			buffer[1] = ("splineId", SplineId);
			instance.Error((ELogModule)280, (ELogAuthor)61, "预览怪物生成失败，样条线组件未找到", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		FVectorDouble val2 = val.D_GetLocationAtSplinePoint(0, (ESplineCoordinateSpace)1);
		FRotator rotationAtSplinePoint = val.GetRotationAtSplinePoint(0, (ESplineCoordinateSpace)1);
		FVector val3 = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
		FTransformDouble transform = new FTransformDouble(ref rotationAtSplinePoint, ref val2, ref val3);
		KuroSimpleCombatController.Instance.AsyncAddEntity(new KscEntityParam
		{
			CreatureId = spawnUid,
			SimpleCombatId = towerDefenseEventMonsterInfo.CombatId,
			AssetPath = towerDefenseEventMonsterInfo.AssetPath,
			PropertyId = towerDefenseEventMonsterInfo.PropertyId,
			Transform = transform,
			Spline = val,
			IsPreview = true
		});
		SpawnedMonsters[spawnUid] = towerDefenseEventMonsterInfo;
	}

	public void RemovePreviewMonster(long uid)
	{
		if (SpawnedMonsters.TryGetValue(uid, out ITowerDefenseEventMonsterInfo value))
		{
			if (value.SplineId.HasValue && value.SplineId != 0)
			{
				GameSplineModel.Instance.ReleaseSpline(value.SplineId.Value, uid, EIdType.SimpleCombatPreviewId);
			}
			SpawnedMonsters.Remove(uid);
		}
	}

	private void ReleasePreviewMonsters()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<long, ITowerDefenseEventMonsterInfo> spawnedMonster in SpawnedMonsters)
		{
			long key = spawnedMonster.Key;
			ITowerDefenseEventMonsterInfo value = spawnedMonster.Value;
			KuroSimpleCombatController.Instance.RemoveEntity(key, TowerDefenseEventRemoveReason.Preview);
			if (value.SplineId.HasValue && value.SplineId.Value != 0)
			{
				GameSplineModel.Instance.ReleaseSpline(value.SplineId.Value, key, EIdType.SimpleCombatPreviewId);
			}
		}
		SpawnedMonsters.Clear();
		foreach (ITowerDefenseEventMonsterInfo previewMonster in PreviewMonsters)
		{
			previewMonster.Release();
		}
		PreviewMonsters.Clear();
	}

	public void Reset()
	{
		ReleasePreviewMonsters();
	}
}
