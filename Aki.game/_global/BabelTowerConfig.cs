using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class BabelTowerConfig : ConfigBase
{
	private static BabelTowerConfig? _Instance;

	public static BabelTowerConfig Instance => _Instance;

	public BabelTowerLevel GetBabelTowerLevelConfig(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigBabelTowerLevelById.GetConfig(id, true).Value;
	}

	public BabelTowerTask GetBabelTowerNormalQuest(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigBabelTowerTaskByTaskId.GetConfig(id, true).Value;
	}

	public BabelTowerDailyTask GetBabelTowerDailyQuest(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigBabelTowerDailyTaskByTaskId.GetConfig(id, true).Value;
	}

	public IReadOnlyList<BabelTowerDailyTask> GetBabelTowerAllDailyQuest()
	{
		return ConfigBabelTowerDailyTaskAll.GetConfigList(true);
	}

	public BabelTowerBuff GetBabelTowerBuff(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigBabelTowerBuffById.GetConfig(id, true).Value;
	}

	public BabelTowerDeTerm GetBabelTowerDeTerm(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigBabelTowerDeTermById.GetConfig(id, true).Value;
	}

	public IReadOnlyList<BabelTowerDeTerm> GetBabelTowerDeTermByGroupId(int id)
	{
		return ConfigBabelTowerDeTermByGroupId.GetConfigList(id, true);
	}

	public BabelTowerDeTermMutex GetBabelTowerDeTermMutual(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigBabelTowerDeTermMutexById.GetConfig(id, true).Value;
	}

	public IReadOnlyList<BabelTowerQuick> GetBabelTowerQuickByInstId(int instId)
	{
		return ConfigBabelTowerQuickByInstId.GetConfigList(instId, true);
	}

	public IReadOnlyList<BabelTowerLevel> GetAllBabelTowerDifficultLevel(int activityId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		List<BabelTowerLevel> list = new List<BabelTowerLevel>();
		foreach (BabelTowerLevel config in ConfigBabelTowerLevelAll.GetConfigList(true))
		{
			BabelTowerLevel current = config;
			if (current.IsDifficult && current.ActivityId == activityId)
			{
				list.Add(current);
			}
		}
		return list;
	}

	public static BabelTowerConfig GetOrCreateInstance()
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
		_Instance = new BabelTowerConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BabelTowerConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
