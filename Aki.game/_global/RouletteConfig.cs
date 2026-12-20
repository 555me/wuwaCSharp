using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class RouletteConfig : ConfigBase
{
	private static RouletteConfig? _Instance;

	public static RouletteConfig Instance => _Instance;

	public Nullable GetCollectiblesDetectionById(int id)
	{
		return ConfigCollectiblesDetectionById.GetConfig(id, true);
	}

	public Nullable GetExploreConfigById(int id)
	{
		return ConfigExploreToolsByPhantomSkillId.GetConfig(id, true);
	}

	public IReadOnlyList<ExploreRoulette> GetExploreRouletteConfig()
	{
		return ConfigExploreRouletteAll.GetConfigList(true) ?? new List<ExploreRoulette>();
	}

	public IReadOnlyList<ExploreRouletteReplace> GetAllReplaceConfig()
	{
		return ConfigExploreRouletteReplaceAll.GetConfigList(true) ?? new List<ExploreRouletteReplace>();
	}

	public Nullable GetReplaceConfigById(int id)
	{
		return ConfigExploreRouletteReplaceById.GetConfig(id, true);
	}

	public Nullable GetFuncConfigById(int id)
	{
		return ConfigFuncMenuWheelByFuncId.GetConfig(id, true);
	}

	public IReadOnlyList<ExploreTools>? GetAllExploreConfig()
	{
		return ConfigExploreToolsAll.GetConfigList(true);
	}

	public IReadOnlyList<FuncMenuWheel>? GetAllFuncConfig()
	{
		return ConfigFuncMenuWheelAll.GetConfigList(true);
	}

	public string GetFuncMenuIconPathByConfig(FuncMenuWheel config)
	{
		if (config.UnlockCondition == 10001)
		{
			return FunctionConfig.Instance.GetRoleFunctionIconPath();
		}
		return config.FuncMenuIconPath;
	}

	public Nullable GetFuncReplaceConfig(int instSubType)
	{
		return ConfigFuncMenuReplaceInstSubType.GetConfig(instSubType, true);
	}

	public Nullable GetFuncReplaceConfigById(int id)
	{
		return ConfigFuncMenuReplaceId.GetConfig(id, true);
	}

	public IReadOnlyList<FuncMenuReplace> GetAllFuncReplaceConfig()
	{
		return ConfigFuncMenuReplaceAll.GetConfigList(true) ?? new List<FuncMenuReplace>();
	}

	public string? GetNameByPhantomSkillId(int phantomSkillId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigExploreToolsByPhantomSkillId.GetConfig(phantomSkillId, true);
		if (!config.HasValue)
		{
			return null;
		}
		ExploreTools value = config.Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
	}

	public Dictionary<int, int>? GetCostByPhantomSkillId(int phantomSkillId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigExploreToolsByPhantomSkillId.GetConfig(phantomSkillId, true);
		if (!config.HasValue)
		{
			return null;
		}
		ExploreTools value = config.Value;
		return value.Cost();
	}

	public Nullable GetExploreRouletteTypeById(int typeId)
	{
		return ConfigExploreRouletteTypeById.GetConfig(typeId, true);
	}

	public IReadOnlyList<ExploreRouletteType> GetAllRouletteTypeConfig()
	{
		return ConfigExploreRouletteTypeAll.GetConfigList(true) ?? new List<ExploreRouletteType>();
	}

	public int GetTreasureBoxDetectorPlaceLimit()
	{
		return ConfigCommonParamById.GetIntConfig("TreasureBoxDetectionMaxNum").GetValueOrDefault();
	}

	public int GetTempTeleporterPlaceLimit()
	{
		return ConfigCommonParamById.GetIntConfig("TemporaryTeleportCountLimit").GetValueOrDefault();
	}

	public int GetSoundBoxPlaceLimit()
	{
		return ConfigCommonParamById.GetIntConfig("SoundBoxUseTimes").GetValueOrDefault();
	}

	public static RouletteConfig GetOrCreateInstance()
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
		_Instance = new RouletteConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RouletteConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
