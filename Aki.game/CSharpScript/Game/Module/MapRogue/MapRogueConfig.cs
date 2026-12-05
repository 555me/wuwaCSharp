using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.MapRogue;

[Config(0)]
public class MapRogueConfig : ConfigBase
{
	private static MapRogueConfig? _Instance;

	public static MapRogueConfig Instance => _Instance;

	public Nullable GetGridMapTypeConfigById(int typeId)
	{
		return ConfigRogueResGridMapTypeById.GetConfig(typeId, true);
	}

	public Nullable GetGridEventConfigById(int id)
	{
		return ConfigRogueResGridEventById.GetConfig(id, true);
	}

	public Nullable GetInsGridConfigByInstId(int instId)
	{
		return ConfigRogueResInstGridById.GetConfig(instId, true);
	}

	public Nullable GetRogueResEventCueByType(string type)
	{
		return ConfigRogueResEventCueByType.GetConfig(type, true);
	}

	public Nullable GetRogueEffectById(int id)
	{
		return ConfigRogueResEffectById.GetConfig(id, true);
	}

	public Nullable GetRogueEffectTagById(int id)
	{
		return ConfigRogueResEffectTagById.GetConfig(id, true);
	}

	public Nullable GetRogueEventStepById(int id)
	{
		return ConfigRogueResEventStepById.GetConfig(id, true);
	}

	public Nullable GetRogueEventPlotById(int plotId)
	{
		return ConfigRogueResEventPlotByPlotId.GetConfig(plotId, true);
	}

	public Nullable GetMoodRuleById(int id)
	{
		return ConfigRogueResMoodRuleById.GetConfig(id, true);
	}

	public Nullable GetEventBgById(int id)
	{
		return ConfigRogueResEventBgById.GetConfig(id, true);
	}

	public Nullable GetEventBgmById(int id)
	{
		return ConfigRogueResEventBgmById.GetConfig(id, true);
	}

	public Nullable GetExploreByInstId(int instId)
	{
		return ConfigRogueResGridExploreByInstId.GetConfig(instId, true);
	}

	public Nullable GetGlobalParamConfig()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RogueResGlobalParam> configList = ConfigRogueResGlobalParamAll.GetConfigList(true);
		if (configList != null && configList.Count > 0)
		{
			return configList[0];
		}
		return null;
	}

	public static MapRogueConfig GetOrCreateInstance()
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
		_Instance = new MapRogueConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MapRogueConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
