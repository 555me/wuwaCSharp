using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.KuroSimpleCombat;
using CSharpScript.Game.LevelGamePlay.Common;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseMapModel
{
	private int MapIdInner;

	private bool MapChanged;

	private Dictionary<int, TrapDefenseMarkItem> DynamicMarks = new Dictionary<int, TrapDefenseMarkItem>();

	private Dictionary<TrapDefenseDefine.ETrapDefenseMarkType, List<TrapDefenseMarkItem>> MarksByType = new Dictionary<TrapDefenseDefine.ETrapDefenseMarkType, List<TrapDefenseMarkItem>>();

	public Dictionary<int, List<Vector>> PhantomRoutes = new Dictionary<int, List<Vector>>();

	public Dictionary<int, USplineComponent> SplineComMap = new Dictionary<int, USplineComponent>();

	private Dictionary<int, int> SplineUidMap = new Dictionary<int, int>();

	private int SplineUid;

	public int MapId
	{
		get
		{
			return MapIdInner;
		}
		set
		{
			MapIdInner = value;
		}
	}

	public Vector CampPosition
	{
		get
		{
			if (PhantomRoutes.Count == 0)
			{
				return Vector.Create(0.0, 0.0, 0.0);
			}
			List<Vector> list = null;
			using (Dictionary<int, List<Vector>>.ValueCollection.Enumerator enumerator = PhantomRoutes.Values.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					list = enumerator.Current;
				}
			}
			if (list == null || list.Count == 0)
			{
				return Vector.Create(0.0, 0.0, 0.0);
			}
			return list[list.Count - 1];
		}
	}

	public static TrapDefenseMapModel Create()
	{
		return new TrapDefenseMapModel();
	}

	public TrapDefenseMarkItem GetDynamicMarkInfoByMarkId(int markId)
	{
		DynamicMarks.TryGetValue(markId, out TrapDefenseMarkItem value);
		return value;
	}

	public List<T> GetDynamicMarksByMarkType<T>(TrapDefenseDefine.ETrapDefenseMarkType markType) where T : TrapDefenseMarkItem
	{
		if (MarksByType.TryGetValue(markType, out List<TrapDefenseMarkItem> value))
		{
			List<T> list = new List<T>();
			{
				foreach (TrapDefenseMarkItem item in value)
				{
					list.Add((T)item);
				}
				return list;
			}
		}
		return new List<T>();
	}

	public Dictionary<int, TrapDefenseMarkItem> GetAllDynamicMarkInfo()
	{
		return DynamicMarks;
	}

	public void SetDynamicMarkInfoByMarkId(TrapDefenseMarkItem info)
	{
		DynamicMarks[info.MarkId] = info;
		if (!MarksByType.ContainsKey(info.MarkType))
		{
			MarksByType[info.MarkType] = new List<TrapDefenseMarkItem>();
		}
		MarksByType[info.MarkType].Add(info);
	}

	public void RemoveDynamicMarkInfoByMarkId(int markId)
	{
		if (DynamicMarks.TryGetValue(markId, out TrapDefenseMarkItem value))
		{
			DynamicMarks.Remove(markId);
			if (MarksByType.TryGetValue(value.MarkType, out List<TrapDefenseMarkItem> value2))
			{
				value2.Remove(value);
			}
			EventSystem.Instance.Emit(EEventName.TrapDefenseMapMarkRemoved, markId);
		}
	}

	public void ClearDynamicMarks()
	{
		DynamicMarks.Clear();
		MarksByType.Clear();
	}

	public void AddMark(ITrapDefenseMarkInfo createInfo)
	{
		if (!DynamicMarks.TryGetValue(createInfo.MarkId, out TrapDefenseMarkItem value))
		{
			switch (createInfo.MarkType)
			{
			default:
				return;
			case TrapDefenseDefine.ETrapDefenseMarkType.Player:
				value = new TrapDefensePlayerMarkItem(createInfo.MarkId, createInfo.ExtraParam);
				break;
			case TrapDefenseDefine.ETrapDefenseMarkType.PhantomPoint:
				value = new TrapDefensePhantomPointMarkItem(createInfo.MarkId, createInfo.ExtraParam);
				break;
			case TrapDefenseDefine.ETrapDefenseMarkType.Phantom:
				value = new TrapDefenseMonsterMarkItem(createInfo.MarkId, createInfo.ExtraParam);
				break;
			case TrapDefenseDefine.ETrapDefenseMarkType.Camp:
				value = new TrapDefenseCampMarkItem(createInfo.MarkId, createInfo.ExtraParam);
				break;
			}
			DynamicMarks[createInfo.MarkId] = value;
			if (!MarksByType.ContainsKey(createInfo.MarkType))
			{
				MarksByType[createInfo.MarkType] = new List<TrapDefenseMarkItem>();
			}
			MarksByType[createInfo.MarkType].Add(value);
		}
	}

	public void CreateMarks()
	{
		List<ITrapDefenseMarkInfo> list = new List<ITrapDefenseMarkInfo>();
		list.Add(new TrapDefenseMarkInfo
		{
			MarkId = 0,
			MarkType = TrapDefenseDefine.ETrapDefenseMarkType.Player
		});
		list.Add(new TrapDefenseMarkInfo
		{
			MarkId = 1,
			MarkType = TrapDefenseDefine.ETrapDefenseMarkType.Camp
		});
		foreach (KeyValuePair<int, List<Vector>> phantomRoute in PhantomRoutes)
		{
			int key = phantomRoute.Key;
			List<Vector> value = phantomRoute.Value;
			list.Add(new TrapDefenseMarkInfo
			{
				MarkId = key + 10000,
				MarkType = TrapDefenseDefine.ETrapDefenseMarkType.PhantomPoint,
				ExtraParam = new object[2] { key, value }
			});
		}
		foreach (ITrapDefenseMarkInfo item in list)
		{
			AddMark(item);
		}
	}

	public void InitMapData()
	{
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		TrapDefenseLevelData curInstToLevelData = TrapDefenseModel.Instance.GetCurInstToLevelData();
		if (curInstToLevelData == null)
		{
			return;
		}
		if (curInstToLevelData.Config.WorldKillZ != 0)
		{
			if (KscEnv.Instance.KscWorld != null)
			{
				KscEnv.Instance.KscWorld.SetWorldAttr((EKSC_WorldAttrType)1, curInstToLevelData.Config.WorldKillZ);
			}
			else
			{
				KscEnv.Instance.CacheWorldKillZ(curInstToLevelData.Config.WorldKillZ);
			}
		}
		if (curInstToLevelData.Config.ObstacleSegments() != null)
		{
			TArray<FKSC_Segment> val = new TArray<FKSC_Segment>();
			foreach (IntArray item in curInstToLevelData.Config.ObstacleSegmentsIter())
			{
				IntArray current = item;
				if (current.ArrayInt() != null && current.ArrayIntLength == 4)
				{
					val.Add(new FKSC_Segment
					{
						PointA = new FVector((float)current.ArrayInt(0), (float)current.ArrayInt(1), 0f),
						PointB = new FVector((float)current.ArrayInt(2), (float)current.ArrayInt(3), 0f)
					});
				}
				else
				{
					Log.Instance.Warn((ELogModule)175, (ELogAuthor)39, "[塔防地图] 初始化障碍物配置错误", new ReadOnlySpan<(string, object)>(("Name", (object)curInstToLevelData.Config.Name)));
				}
			}
			if (KscEnv.Instance.KscWorld != null)
			{
				KscEnv.Instance.KscWorld.SetObstacleSegments(val);
			}
			else
			{
				KscEnv.Instance.CacheObstacleSegments(val);
			}
		}
		InitSplineData();
		if (!MapChanged)
		{
			Nullable currentBatchData = TrapDefenseModel.Instance.GetCurrentBatchData();
			TrapDefenseWave value = currentBatchData.Value;
			MapId = value.MapId;
		}
		ClearDynamicMarks();
		CreateMarks();
	}

	public void ChangeMap(int mapId)
	{
		MapId = mapId;
		MapChanged = true;
	}

	public void InitSplineData()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		TrapDefenseLevelData? curInstToLevelData = TrapDefenseModel.Instance.GetCurInstToLevelData();
		int[] obj = ((curInstToLevelData != null) ? curInstToLevelData.Config.SplineList() : null) ?? Array.Empty<int>();
		PhantomRoutes.Clear();
		ClearAllSpline();
		int[] array = obj;
		foreach (int num in array)
		{
			USplineComponent splineComponent = GetSplineComponent(num);
			List<Vector> list = new List<Vector>();
			float splineLength = splineComponent.GetSplineLength();
			FVectorDouble val = splineComponent.D_GetLocationAtDistanceAlongSpline(0f, (ESplineCoordinateSpace)1);
			FVectorDouble val2 = splineComponent.D_GetLocationAtDistanceAlongSpline(splineLength, (ESplineCoordinateSpace)1);
			list.Add(Vector.Create(val.X, val.Y, val.Z));
			list.Add(Vector.Create(val2.X, val2.Y, val2.Z));
			PhantomRoutes[num] = list;
		}
	}

	public void UpdateEnemyPositions(List<FKSC_MiniMapContext> positions)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		List<TrapDefenseMonsterMarkItem> dynamicMarksByMarkType = GetDynamicMarksByMarkType<TrapDefenseMonsterMarkItem>(TrapDefenseDefine.ETrapDefenseMarkType.Phantom);
		for (int i = 0; i < positions.Count; i++)
		{
			if (i < dynamicMarksByMarkType.Count)
			{
				FVectorDouble location = positions[i].Location;
				dynamicMarksByMarkType[i].SetWorldPosition((float)location.X, (float)location.Y, (float)location.Z);
				dynamicMarksByMarkType[i].EnemyType = (ETrapDefenseEnemyType)positions[i].EnemyType;
			}
			else
			{
				AddMark(new TrapDefenseMarkInfo
				{
					MarkId = DynamicMarks.Count + 20000,
					MarkType = TrapDefenseDefine.ETrapDefenseMarkType.Phantom,
					ExtraParam = positions[i].EnemyType
				});
			}
		}
		List<TrapDefenseMonsterMarkItem> list = new List<TrapDefenseMonsterMarkItem>();
		for (int j = positions.Count; j < dynamicMarksByMarkType.Count; j++)
		{
			list.Add(dynamicMarksByMarkType[j]);
		}
		foreach (TrapDefenseMonsterMarkItem item in list)
		{
			RemoveDynamicMarkInfoByMarkId(item.MarkId);
		}
	}

	public USplineComponent GetSplineComponent(int splineId)
	{
		if (SplineComMap.ContainsKey(splineId))
		{
			return SplineComMap[splineId];
		}
		LoadSplineComponent(splineId);
		return SplineComMap[splineId];
	}

	public Dictionary<int, USplineComponent> GetAllSplineComponent()
	{
		return SplineComMap;
	}

	private void LoadSplineComponent(int splineId)
	{
		if (!SplineComMap.ContainsKey(splineId))
		{
			USplineComponent value = GameSplineModel.Instance.LoadAndGetSplineComponent(splineId, SplineUid, EIdType.SimpleCombatPreviewId);
			SplineComMap[splineId] = value;
			SplineUidMap[splineId] = SplineUid;
			SplineUid++;
		}
	}

	public void ClearAllSpline()
	{
		foreach (KeyValuePair<int, USplineComponent> item in SplineComMap)
		{
			_ = item.Value;
			int key = item.Key;
			SplineUidMap.TryGetValue(key, out var value);
			GameSplineModel.Instance.ReleaseSpline(key, value, EIdType.SimpleCombatPreviewId);
		}
		SplineComMap.Clear();
		SplineUidMap.Clear();
		SplineUid = 0;
	}

	public void ClearMapChanged()
	{
		MapChanged = false;
	}
}
