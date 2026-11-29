using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.TowerDefenseEvent;
using CSharpScript.Game.Module.TowerDefenseEvent.Model;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.Common;

[Model(0)]
public class GameSplineModel : ModelBase
{
	private const int TIMER_PERIOD = 5000;

	private readonly Dictionary<int, (TsGameSplineActor, USplineComponent, HashSet<ActorId>)> ActorMaps = new Dictionary<int, (TsGameSplineActor, USplineComponent, HashSet<ActorId>)>();

	private TimerHandle? Timer;

	public float CurWindPipelineResistance;

	public float CurWindPipelineSpeedLimit;

	private static GameSplineModel? _Instance;

	public static GameSplineModel Instance => _Instance;

	private void CheckAndReleaseActor(float _)
	{
		foreach (KeyValuePair<int, (TsGameSplineActor, USplineComponent, HashSet<ActorId>)> actorMap in ActorMaps)
		{
			int key = actorMap.Key;
			(TsGameSplineActor, USplineComponent, HashSet<ActorId>) value = actorMap.Value;
			foreach (ActorId item in value.Item3)
			{
				switch (item.Type)
				{
				case EIdType.PbDataId:
					if (CreatureModel.Instance.GetEntityByPbDataId(item.Id) == null)
					{
						value.Item3.Remove(item);
					}
					break;
				case EIdType.EntityId:
					if (EntitySystem.Instance.Get(item.Id) == null)
					{
						value.Item3.Remove(item);
					}
					break;
				case EIdType.SimpleCombatId:
					if (TowerDefenseEventModel.Instance.GetEntity(item.Id) == null)
					{
						KscSubModelBase? curSubModel = KuroSimpleCombatController.Instance.CurSubModel;
						if (curSubModel == null || !curSubModel.IsCreatureIdValid(item.Id))
						{
							value.Item3.Remove(item);
						}
					}
					break;
				case EIdType.SimpleCombatPreviewId:
					if (!TowerDefenseEventController.Instance.IsInPreview())
					{
						value.Item3.Remove(item);
					}
					break;
				}
			}
			if (value.Item3.Count == 0)
			{
				ActorSystem.Instance.Put("GameSplineModel.CheckAndReleaseActor", (AActor)(object)value.Item1, (TClearFunction)null);
				ActorMaps.Remove(key);
			}
		}
		if (ActorMaps.Count == 0 && Timer != null)
		{
			TimerSystem.Instance.Remove(Timer);
			Timer = null;
		}
	}

	public USplineComponent LoadAndGetSplineComponent(int splineId, int id, EIdType idType = EIdType.PbDataId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		(TsGameSplineActor, USplineComponent, HashSet<ActorId>)? tuple;
		if (!ActorMaps.TryGetValue(splineId, out (TsGameSplineActor, USplineComponent, HashSet<ActorId>) value))
		{
			TsGameSplineActor tsGameSplineActor = ActorSystem.Instance.Get(TsGameSplineActor.StaticClass(), new FTransformDouble(), (AActor)null, true) as TsGameSplineActor;
			tuple = (tsGameSplineActor, GameSplineUtils.InitGameSplineBySplineEntity(splineId, tsGameSplineActor), new HashSet<ActorId>());
			ActorMaps[splineId] = tuple.Value;
			if (Timer == null)
			{
				Timer = TimerSystem.Instance.Forever((TTimerAction)CheckAndReleaseActor, 5000f, 1f, (Stat)null, (string)null, true);
			}
		}
		else
		{
			tuple = value;
		}
		tuple.Value.Item3.Add(new ActorId(id, idType));
		return tuple.Value.Item2;
	}

	public TsGameSplineActor? GetSplineActorBySplineId(int splineId)
	{
		if (!ActorMaps.TryGetValue(splineId, out (TsGameSplineActor, USplineComponent, HashSet<ActorId>) value))
		{
			return null;
		}
		return value.Item1;
	}

	public void ReleaseSpline(int splineId, long id, EIdType idType = EIdType.PbDataId)
	{
		if (!ActorMaps.TryGetValue(splineId, out (TsGameSplineActor, USplineComponent, HashSet<ActorId>) value))
		{
			return;
		}
		foreach (ActorId item in value.Item3)
		{
			if (item.Id == id && item.Type == idType)
			{
				value.Item3.Remove(item);
			}
		}
	}

	public static GameSplineModel GetOrCreateInstance()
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
		_Instance = new GameSplineModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GameSplineModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
