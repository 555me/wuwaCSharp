using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class FarmGoldConfig : ConfigBase
{
	private static FarmGoldConfig? _Instance;

	public static FarmGoldConfig Instance => _Instance;

	public FarmGoldMapMark GetFarmGoldMarkByActivityId(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigFarmGoldMapMarkByActivityId.GetConfig(id, true).Value;
	}

	public IReadOnlyList<FarmGoldActivity> GetAllFarmGoldActivity()
	{
		return ConfigFarmGoldActivityAll.GetConfigList(true) ?? new List<FarmGoldActivity>();
	}

	public FarmGoldActivity GetFarmGoldConfigByActivityIdAndInstId(int activityId, int instId)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		return ConfigFarmGoldActivityByActivityIdAndInstanceId.GetConfigList(activityId, instId, true)[0];
	}

	public Nullable GetScoreConfigById(int id)
	{
		return ConfigFarmGoldScoreById.GetConfig(id, true);
	}

	public IReadOnlyList<FarmGoldScore> GetScoreConfigByActivityId(int activityId)
	{
		return ConfigFarmGoldScoreByActivityId.GetConfigList(activityId, true);
	}

	public IReadOnlyList<FarmGoldDifficulty> GetFarmGoldAllDifficult()
	{
		return ConfigFarmGoldDifficultyAll.GetConfigList(true) ?? new List<FarmGoldDifficulty>();
	}

	public IReadOnlyList<FarmGoldDifficulty> GetFarmGoldDifficultList(int activityId, int instId)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		List<FarmGoldDifficulty> list = new List<FarmGoldDifficulty>();
		FarmGoldActivity farmGoldConfigByActivityIdAndInstId = GetFarmGoldConfigByActivityIdAndInstId(activityId, instId);
		foreach (int item in farmGoldConfigByActivityIdAndInstId.DifficultyOptionsIter())
		{
			Nullable config = ConfigFarmGoldDifficultyById.GetConfig(item, true);
			if (config.HasValue)
			{
				list.Add(config.Value);
			}
		}
		return list;
	}

	public FarmGoldDifficulty GetFarmGoldDifficultById(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigFarmGoldDifficultyById.GetConfig(id, true).Value;
	}

	public string GetFarmGoldEntranceName()
	{
		return ConfigCommonParamById.GetStringConfig("FarmGoldEntranceName") ?? "";
	}

	public string GetFarmGoldEntranceSpritePath()
	{
		return ConfigCommonParamById.GetStringConfig("FarmGoldEntranceSpritePath") ?? "";
	}

	public int GetFarmGoldEntranceHelpId()
	{
		return ConfigCommonParamById.GetIntConfig("FarmGoldEntranceHelpId").GetValueOrDefault();
	}

	public static FarmGoldConfig GetOrCreateInstance()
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
		_Instance = new FarmGoldConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FarmGoldConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
