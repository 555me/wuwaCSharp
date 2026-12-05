using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class ExploreProgressConfig : ConfigBase
{
	private static ExploreProgressConfig? _Instance;

	public static ExploreProgressConfig Instance => _Instance;

	public Nullable GetExploreProgressConfigById(int id)
	{
		return ConfigExploreProgressById.GetConfig(id, true);
	}

	public IReadOnlyList<ExploreProgress>? GetExploreProgressConfigListByArea(int areaId)
	{
		return ConfigExploreProgressByArea.GetConfigList(areaId, true);
	}

	public IReadOnlyList<ExploreProgress>? GetAllExploreProgressConfig()
	{
		return ConfigExploreProgressAll.GetConfigList(true);
	}

	public IReadOnlyList<AreaTaskExplore>? GetAreaMissionConfigByAreaId(int areaId)
	{
		return ConfigAreaTaskExploreByAreaId.GetConfigList(areaId, true);
	}

	public Nullable GetStateConfigByStateId(int stateId)
	{
		return ConfigStateByStateId.GetConfig(stateId, true);
	}

	public IReadOnlyList<ExploreProgressReward>? GetAreaStageAwardConfigByAreaId(int areaId)
	{
		return ConfigExploreProgressRewardByArea.GetConfigList(areaId, true);
	}

	public IReadOnlyList<ExploreProgressReward>? GetAreaStageRewardConfigList()
	{
		return ConfigExploreProgressRewardAll.GetConfigList(true);
	}

	public Nullable GetExploreTypeByType(int type)
	{
		return ConfigExploreTypeByType.GetConfig(type, true);
	}

	public static ExploreProgressConfig GetOrCreateInstance()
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
		_Instance = new ExploreProgressConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ExploreProgressConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
