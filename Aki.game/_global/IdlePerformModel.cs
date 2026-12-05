using System;
using System.Collections.Generic;

[Model(0)]
public class IdlePerformModel : ModelBase
{
	private float IdleTimeInternal;

	private Dictionary<int, IdleGazeAwarenessData> GazeAwarenessDataMap = new Dictionary<int, IdleGazeAwarenessData>();

	private Dictionary<int, AiNoMoveData> AiNoMoveDataMap = new Dictionary<int, AiNoMoveData>();

	private Dictionary<int, AiSearchWanderPointData> AiSearchWanderPointDataMap = new Dictionary<int, AiSearchWanderPointData>();

	private static IdlePerformModel? _Instance;

	public static IdlePerformModel Instance => _Instance;

	public void AccumulateIdleTime(float delta)
	{
		if (!(delta <= 0f))
		{
			IdleTimeInternal += delta;
		}
	}

	public void ResetIdleTime()
	{
		IdleTimeInternal = 0f;
	}

	public float GetIdleTime()
	{
		return IdleTimeInternal;
	}

	public bool IsIdle()
	{
		return IdleTimeInternal > 0f;
	}

	protected override bool OnInit()
	{
		IdleTimeInternal = 0f;
		GazeAwarenessDataMap.Clear();
		AiNoMoveDataMap.Clear();
		AiSearchWanderPointDataMap.Clear();
		return true;
	}

	protected override bool OnClear()
	{
		IdleTimeInternal = 0f;
		GazeAwarenessDataMap.Clear();
		AiNoMoveDataMap.Clear();
		AiSearchWanderPointDataMap.Clear();
		return true;
	}

	public void OnTick(float delta)
	{
		if (!(delta <= 0f))
		{
			AccumulateIdleTime(delta);
			AccumulatePlayerGazeTime(delta);
			TickAiNoMoveData();
			TickAiSearchWanderPointData();
		}
	}

	public void StartGazeAwarenessCheckByEntityId(int entityId, float awarenessAngle, float awarenessDistance, float awarenessHeight, float playerGazeAngle, bool enableDebugDraw = false)
	{
		if (GazeAwarenessDataMap.ContainsKey(entityId))
		{
			Log.Instance.Warn((ELogModule)95, (ELogAuthor)104, $"[IdlePerform] 已经存在 EntityId={entityId} 的注视感知数据，无法重复添加", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			IdleGazeAwarenessData value = new IdleGazeAwarenessData(entityId, awarenessAngle, awarenessDistance, awarenessHeight, playerGazeAngle, enableDebugDraw);
			GazeAwarenessDataMap[entityId] = value;
		}
	}

	public void StopGazeAwarenessCheckByEntityId(int entityId)
	{
		if (!GazeAwarenessDataMap.ContainsKey(entityId))
		{
			Log.Instance.Warn((ELogModule)95, (ELogAuthor)104, $"[IdlePerform] 不存在 EntityId={entityId} 的注视感知数据，无法移除", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			GazeAwarenessDataMap.Remove(entityId);
		}
	}

	public bool CheckGazeAwarenessByEntityId(int entityId, float time)
	{
		if (!GazeAwarenessDataMap.TryGetValue(entityId, out IdleGazeAwarenessData value))
		{
			Log.Instance.Warn((ELogModule)95, (ELogAuthor)104, $"[IdlePerform] 不存在 EntityId={entityId} 的注视感知数据，无法检查", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return value.CheckPlayerGazeTime(time);
	}

	public void AccumulatePlayerGazeTime(float delta)
	{
		if (delta <= 0f)
		{
			return;
		}
		foreach (IdleGazeAwarenessData value in GazeAwarenessDataMap.Values)
		{
			value.Tick(delta);
		}
	}

	public void TickAiNoMoveData()
	{
		List<int> list = null;
		foreach (AiNoMoveData value in AiNoMoveDataMap.Values)
		{
			if (!value.Tick())
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(value.EntityId);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (int item in list)
		{
			AiNoMoveDataMap.Remove(item);
		}
	}

	internal AiNoMoveData GetOrCreateAiNoMoveData(int entityId)
	{
		if (!AiNoMoveDataMap.TryGetValue(entityId, out AiNoMoveData value))
		{
			value = new AiNoMoveData(entityId);
			AiNoMoveDataMap[entityId] = value;
			value.Tick();
		}
		return value;
	}

	public void ResetAiNoMoveTime(int entityId)
	{
		if (!AiNoMoveDataMap.TryGetValue(entityId, out AiNoMoveData value))
		{
			Log.Instance.Warn((ELogModule)95, (ELogAuthor)104, "[IdlePerform] AI无移动数据，无法重置", new ReadOnlySpan<(string, object)>(("EntityId", (object)entityId)));
		}
		else
		{
			value.ResetTime();
		}
	}

	public bool CheckAiNoMoveTime(int entityId, float timeMs, EAiNoMoveResetCondition resetConditionMask = EAiNoMoveResetCondition.None)
	{
		AiNoMoveData orCreateAiNoMoveData = GetOrCreateAiNoMoveData(entityId);
		orCreateAiNoMoveData.UpdateResetConditionMask(resetConditionMask);
		return orCreateAiNoMoveData.GetNoMoveTime() >= (double)timeMs;
	}

	public void TickAiSearchWanderPointData()
	{
		List<int> list = null;
		foreach (int key in AiSearchWanderPointDataMap.Keys)
		{
			Entity val = EntitySystem.Instance.Get(key);
			if (val == null || !((ObjectBase)val).Valid)
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(key);
				Log.Instance.Warn((ELogModule)95, (ELogAuthor)104, "[IdlePerform] AI搜索漫游点数据，实体已失效，移除数据", new ReadOnlySpan<(string, object)>(("EntityId", (object)key)));
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (int item in list)
		{
			AiSearchWanderPointDataMap.Remove(item);
		}
	}

	public void AddAiSearchedWanderPointId(int entityId, int wanderPointId)
	{
		if (!AiSearchWanderPointDataMap.TryGetValue(entityId, out AiSearchWanderPointData value))
		{
			value = new AiSearchWanderPointData();
			AiSearchWanderPointDataMap[entityId] = value;
		}
		value.AddSearchedWanderPointId(wanderPointId);
	}

	public void ClearAiSearchedWanderPointIdSet(int entityId)
	{
		if (!AiSearchWanderPointDataMap.TryGetValue(entityId, out AiSearchWanderPointData value))
		{
			Log.Instance.Warn((ELogModule)95, (ELogAuthor)104, "[IdlePerform] AI搜索漫游点数据，实体不存在，无法清空数据", new ReadOnlySpan<(string, object)>(("EntityId", (object)entityId)));
		}
		else
		{
			value.ClearSearchedWanderPointIdSet();
		}
	}

	public bool HasAiSearchedWanderPointId(int entityId, int wanderPointId)
	{
		if (!AiSearchWanderPointDataMap.TryGetValue(entityId, out AiSearchWanderPointData value))
		{
			return false;
		}
		return value.HasSearchedWanderPointId(wanderPointId);
	}

	public static IdlePerformModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new IdlePerformModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static IdlePerformModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
