using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.TrapDefense;

namespace CSharpScript.Game.Module.TowerDefenseEvent.Model;

[Model(0)]
public class TowerDefenseEventModel : ModelBase
{
	private readonly List<TrapDefenseWave> Waves = new List<TrapDefenseWave>();

	private readonly Dictionary<long, ITowerDefenseEventCombatInfo> AllEntities = new Dictionary<long, ITowerDefenseEventCombatInfo>();

	private readonly Dictionary<long, ITowerDefenseEventTrapInfo> TrapEntities = new Dictionary<long, ITowerDefenseEventTrapInfo>();

	private static TowerDefenseEventModel? _Instance;

	public int CurrentTrapCount => TrapEntities.Count;

	public static TowerDefenseEventModel Instance => _Instance;

	public void InitInstance(Nullable config)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Waves.Clear();
		if (!config.HasValue)
		{
			return;
		}
		TrapDefenseActivity value = config.Value;
		IReadOnlyList<TrapDefenseWave> configList = ConfigTrapDefenseWaveByTrapDefenseLevelId.GetConfigList(value.Id, true);
		if (configList == null || configList.Count <= 0)
		{
			return;
		}
		foreach (TrapDefenseWave item in configList)
		{
			Waves.Add(item);
		}
		Waves.Sort((TrapDefenseWave a, TrapDefenseWave b) => a.WaveId - b.WaveId);
	}

	public bool HasPlaceToBuildTrap()
	{
		long maxTrapCount = TrapDefenseModel.Instance.BattleData.GetMaxTrapCount();
		return CurrentTrapCount < maxTrapCount;
	}

	public void GetWaveSplineIds(List<int> splineIds)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		splineIds.Clear();
		int batch = TrapDefenseModel.Instance.BattleData.GetBatch();
		if (batch >= 1 && batch <= Waves.Count)
		{
			TrapDefenseWave val = Waves[batch - 1];
			splineIds.AddRange(val.GetSplineListBytes());
		}
	}

	public bool IsEnoughGoldToBuildTrap(ITowerDefenseEventTrapBaseInfo baseInfo)
	{
		long goldNum = TrapDefenseModel.Instance.BattleData.GetGoldNum();
		TrapDefenseModel.Instance.ViewModelBuildingDevelop.InBuildingDataMap.TryGetValue(baseInfo.TrapId, out TrapDefenseBuildingDevelopItemData value);
		if (value == null)
		{
			return false;
		}
		return value.GetBuildingCost(isDynamic: true) <= goldNum;
	}

	public bool ValidateBuildTrap(ITowerDefenseEventTrapBaseInfo baseInfo)
	{
		if (!HasPlaceToBuildTrap())
		{
			return false;
		}
		return IsEnoughGoldToBuildTrap(baseInfo);
	}

	public string? TryAddEntity(ITowerDefenseEventCombatInfo entityModel)
	{
		if (entityModel == null || !entityModel.IsValid())
		{
			return "实体数据无效";
		}
		long uid = entityModel.Uid;
		if (!AllEntities.TryAdd(uid, entityModel))
		{
			return "实体数据已存在";
		}
		if (entityModel is ITowerDefenseEventTrapInfo value)
		{
			TrapEntities[uid] = value;
		}
		return null;
	}

	public ITowerDefenseEventCombatInfo? GetEntity(long uid)
	{
		AllEntities.TryGetValue(uid, out ITowerDefenseEventCombatInfo value);
		return value;
	}

	public void GetAllEntities(List<ITowerDefenseEventCombatInfo> entities)
	{
		entities.Clear();
		foreach (ITowerDefenseEventCombatInfo value in AllEntities.Values)
		{
			entities.Add(value);
		}
	}

	public bool HasAnyTrapByType(int type)
	{
		foreach (ITowerDefenseEventTrapInfo value in TrapEntities.Values)
		{
			if (value.TrapId == type)
			{
				return true;
			}
		}
		return false;
	}

	public ITowerDefenseEventCombatInfo? RemoveEntity(long uid)
	{
		AllEntities.TryGetValue(uid, out ITowerDefenseEventCombatInfo value);
		if (value != null)
		{
			AllEntities.Remove(uid);
			TrapEntities.Remove(uid, out ITowerDefenseEventTrapInfo _);
		}
		return value;
	}

	public bool HasEntity(int uid)
	{
		return AllEntities.ContainsKey(uid);
	}

	public int? GetMachineIdByIndex(int index)
	{
		List<TrapDefenseBuildingSlotData> slotData = TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetSlotData();
		if (index < 0 || index >= slotData.Count)
		{
			return null;
		}
		return slotData[index].GetSlotData()?.Id;
	}

	public static TowerDefenseEventModel GetOrCreateInstance()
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
		_Instance = new TowerDefenseEventModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TowerDefenseEventModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
