using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

[Config(0)]
public class RoverlikeConfig : ConfigBase
{
	private static RoverlikeConfig? _Instance;

	public static RoverlikeConfig Instance => _Instance;

	public Nullable GetActivityParamConfig(int activityId)
	{
		return ConfigRoverRogueActivityById.GetConfig(activityId, true);
	}

	public Nullable GetRoleConfig(int id)
	{
		return ConfigRoverRogueRoleById.GetConfig(id, true);
	}

	public Nullable GetInsConfig(int instId)
	{
		return ConfigRoverRogueInsByInstId.GetConfig(instId, true);
	}

	public IReadOnlyList<RoverRogueIns> GetInsConfigList()
	{
		return ConfigRoverRogueInsAll.GetConfigList(true) ?? new List<RoverRogueIns>();
	}

	public Nullable GetBlessConfig(int id)
	{
		return ConfigRoverRogueBlessById.GetConfig(id, true);
	}

	public IReadOnlyList<RoverRogueBless> GetBlessConfigList()
	{
		return ConfigRoverRogueBlessAll.GetConfigList(true) ?? new List<RoverRogueBless>();
	}

	public Nullable GetBlessGroupConfig(int id)
	{
		return ConfigRoverRogueBlessGroupById.GetConfig(id, true);
	}

	public Nullable GetBlessRoleConfig(int id)
	{
		return ConfigRoverRogueBlessRoleById.GetConfig(id, true);
	}

	public IReadOnlyList<RoverRogueBlessRole> GetBlessRoleConfigListByUnlockInsId(int unlockInsId)
	{
		return ConfigRoverRogueBlessRoleByUnlockInsId.GetConfigList(unlockInsId, true) ?? new List<RoverRogueBlessRole>();
	}

	public IReadOnlyList<RoverRogueBlessRole> GetBlessRoleConfigList()
	{
		return ConfigRoverRogueBlessRoleAll.GetConfigList(true) ?? new List<RoverRogueBlessRole>();
	}

	public IReadOnlyList<RoverRogueRoleType> GetRoleTypeConfigList()
	{
		List<RoverRogueRoleType> list = new List<RoverRogueRoleType>(ConfigRoverRogueRoleTypeAll.GetConfigList(true) ?? new List<RoverRogueRoleType>());
		list.Sort((RoverRogueRoleType a, RoverRogueRoleType b) => a.Id - b.Id);
		return list;
	}

	public Nullable GetRoleTypeConfig(int id)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		foreach (RoverRogueRoleType roleTypeConfig in GetRoleTypeConfigList())
		{
			RoverRogueRoleType current = roleTypeConfig;
			if (current.Id == id)
			{
				return current;
			}
		}
		return null;
	}

	public Nullable GetRoleEnhanceConfig(int id)
	{
		return ConfigRoverRogueRoleEnhanceById.GetConfig(id, true);
	}

	public IReadOnlyList<RoverRogueRoleEnhance> GetRoleEnhanceConfigList()
	{
		return ConfigRoverRogueRoleEnhanceAll.GetConfigList(true) ?? new List<RoverRogueRoleEnhance>();
	}

	public Nullable GetTalentTreeConfig(int id)
	{
		return ConfigRoverRogueTalentTreeById.GetConfig(id, true);
	}

	public Nullable GetItemConfig(int id)
	{
		return ConfigRoverRogueItemById.GetConfig(id, true);
	}

	public IReadOnlyList<RoverRogueItem> GetItemConfigList()
	{
		return ConfigRoverRogueItemAll.GetConfigList(true) ?? new List<RoverRogueItem>();
	}

	public Nullable GetLootConfig(int id)
	{
		return ConfigRoverRogueLootById.GetConfig(id, true);
	}

	public IReadOnlyList<RoverRogueLoot> GetLootConfigListByActivityId(int activityId)
	{
		return ConfigRoverRogueLootByActivityId.GetConfigList(activityId, true) ?? new List<RoverRogueLoot>();
	}

	public Nullable GetEffectConfig(int id)
	{
		return ConfigRoverRogueEffectById.GetConfig(id, true);
	}

	public Nullable GetQualityConfig(int id)
	{
		return ConfigRoverRogueQualityById.GetConfig(id, true);
	}

	public IReadOnlyList<RoverRogueQuality> GetQualityConfigList()
	{
		List<RoverRogueQuality> list = new List<RoverRogueQuality>(ConfigRoverRogueQualityAll.GetConfigList(true) ?? new List<RoverRogueQuality>());
		list.Sort((RoverRogueQuality a, RoverRogueQuality b) => a.Id - b.Id);
		return list;
	}

	public Nullable GetRewardConfig(int id)
	{
		return ConfigRoverRogueRewardById.GetConfig(id, true);
	}

	public Nullable GetEventChoiceConfig(int id)
	{
		return ConfigRoverRogueEventChoiceById.GetConfig(id, true);
	}

	public Nullable GetRoomConfig(int id)
	{
		return ConfigRoverRogueRoomById.GetConfig(id, true);
	}

	public Nullable GetRoomTypeConfig(int id)
	{
		return ConfigRoverRogueRoomTypeById.GetConfig(id, true);
	}

	public IReadOnlyList<RoverRogueTalentTree> GetTalentTreeConfigList()
	{
		return ConfigRoverRogueTalentTreeAll.GetConfigList(true) ?? new List<RoverRogueTalentTree>();
	}

	public List<RoverRogueIns> GetAllLevelById(int activityId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		List<RoverRogueIns> list = new List<RoverRogueIns>();
		IReadOnlyList<RoverRogueIns> obj = GetInsConfigList() ?? new List<RoverRogueIns>();
		bool flag = activityId > 0;
		foreach (RoverRogueIns item in obj)
		{
			RoverRogueIns current = item;
			if (!flag || current.ActivityId == activityId)
			{
				list.Add(current);
			}
		}
		return list;
	}

	public IReadOnlyList<RoverRogueRoad> GetRoadByRoadType(int roadType)
	{
		return ConfigRoverRogueRoadByRoadType.GetConfigList(roadType, true) ?? new List<RoverRogueRoad>();
	}

	public Nullable GetCurrencyConfig(int id)
	{
		return ConfigRoverRogueCurrencyById.GetConfig(id, true);
	}

	public static RoverlikeConfig GetOrCreateInstance()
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
		_Instance = new RoverlikeConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoverlikeConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
