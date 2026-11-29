using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class PinballConfig : ConfigBase
{
	private static PinballConfig? _Instance;

	public static PinballConfig Instance => _Instance;

	public Nullable GetPinballActivityConfigByActivityId(int activityId)
	{
		return ConfigPinballActivityByActivityId.GetConfig(activityId, true);
	}

	public Nullable GetPinballRoleConfigById(int id)
	{
		return ConfigPinballRoleConfigById.GetConfig(id, true);
	}

	public int[] GetPinballRoleIdList()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (PinballRoleConfig item in ConfigPinballRoleConfigAll.GetConfigList(true) ?? Array.Empty<PinballRoleConfig>())
		{
			PinballRoleConfig current = item;
			list.Add(current.Id);
		}
		return list.ToArray();
	}

	public Nullable GetPinballChapterConfigById(int chapter)
	{
		return ConfigPinballChapterConfigById.GetConfig(chapter, true);
	}

	public Nullable GetPinballLevelConfigById(int id)
	{
		return ConfigPinballLevelConfigById.GetConfig(id, true);
	}

	public IReadOnlyList<PinballDailyConfig> GetAllPinballDailyConfigList()
	{
		return ConfigPinballDailyConfigAll.GetConfigList(true) ?? Array.Empty<PinballDailyConfig>();
	}

	public Nullable GetPinballLevelTargetConfigById(int targetId)
	{
		return ConfigPinballLevelTargetById.GetConfig(targetId, true);
	}

	public Nullable GetPinballLevelConfigByRoleId(int roleId)
	{
		return ConfigPinballLevelConfigByShowRoleId.GetConfig(roleId, true);
	}

	public string CovertOptionIndexToText(int optionIndex)
	{
		return optionIndex switch
		{
			0 => "A.", 
			1 => "B.", 
			2 => "C.", 
			_ => "", 
		};
	}

	public Nullable GetPinballBuffConfigById(int buffId)
	{
		return ConfigPinballBuffConfigById.GetConfig(buffId, true);
	}

	public int[] GetPinballBroadcastBuffIdAll()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PinballBuffConfig> configList = ConfigPinballBuffConfigAll.GetConfigList(true);
		List<int> list = new List<int>();
		foreach (PinballBuffConfig item in configList)
		{
			PinballBuffConfig current = item;
			list.Add(current.BuffId);
		}
		return list.ToArray();
	}

	public Nullable GetPinballWeaponConfigById(int id)
	{
		return ConfigPinballWeaponConfigById.GetConfig(id, true);
	}

	public Nullable GetPinballMonsterConfigById(int id)
	{
		return ConfigPinballMonsterById.GetConfig(id, true);
	}

	public Nullable GetPinballMonsterTypeConfigById(int id)
	{
		return ConfigPinballMonsterTypeById.GetConfig(id, true);
	}

	public Nullable GetPinballWeaponMainEntryConfigById(int id)
	{
		return ConfigPinballWeaponMainEntryById.GetConfig(id, true);
	}

	public Nullable GetPinballWeaponSubEntryConfigById(int id)
	{
		return ConfigPinballWeaponSubEntryById.GetConfig(id, true);
	}

	public Nullable GetPinballWeaponAttrConfigById(int id)
	{
		return ConfigPinballWeaponAttrById.GetConfig(id, true);
	}

	public Nullable GetPinballWeaponQualityConfigById(int qualityId)
	{
		return ConfigPinballWeaponQualityById.GetConfig(qualityId, true);
	}

	public Nullable GetPinballWeaponTypeConfigById(int typeId)
	{
		return ConfigPinballWeaponTypeById.GetConfig(typeId, true) ?? ((Nullable)null);
	}

	public string? GetPinballWeaponTypeName(int typeId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPinballWeaponTypeById.GetConfig(typeId, true);
		if (!config.HasValue)
		{
			return null;
		}
		PinballWeaponType value = config.Value;
		return value.Name;
	}

	public Nullable GetPinballRoleBdConfigById(int bdId)
	{
		return ConfigPinballBdConfigById.GetConfig(bdId, true);
	}

	public IReadOnlyList<PinballRoleConfig>? GetPinballRoleConfigListByActivityId(int activityId)
	{
		return ConfigPinballRoleConfigByActivityId.GetConfigList(activityId, true);
	}

	public Nullable GetPinballRoleLevelConfigByGroupIdAndLevel(int groupId, int level)
	{
		return ConfigPinballRoleLevelConfigByGroupIdAndLevel.GetConfig(groupId, level, true);
	}

	public IReadOnlyList<PinballRoleLevelConfig>? GetPinballRoleLevelConfigListByGroupId(int groupId)
	{
		return ConfigPinballRoleLevelConfigByGroupId.GetConfigList(groupId, true);
	}

	public Nullable GetPinballRoleAttrConfigById(int id)
	{
		return ConfigPinballAttrById.GetConfig(id, true);
	}

	public Nullable GetPinballPropertyIndexConfigById(int id)
	{
		return ConfigPinballPropertyIndexById.GetConfig(id, true);
	}

	public Nullable GetPinballClassConfigById(int id)
	{
		return ConfigPinballClassConfigById.GetConfig(id, true);
	}

	public Nullable GetPinballSkillDisplayConfigById(int id)
	{
		return ConfigPinballSkillDisplayConfigById.GetConfig(id, true);
	}

	public Nullable GetPinballTaskConfigById(int id)
	{
		return ConfigPinballTaskById.GetConfig(id, true);
	}

	public Nullable GetPinballRankConfigByTower(int towerLevel)
	{
		return ConfigPinballRankByTower.GetConfig(towerLevel, true);
	}

	public Nullable GetPinballRankConfigById(int id)
	{
		return ConfigPinballRankById.GetConfig(id, true);
	}

	public IReadOnlyList<PinballRank>? GetAllPinballRankConfigList()
	{
		return ConfigPinballRankAll.GetConfigList(true);
	}

	public Nullable GetPinballBdConfigById(int id)
	{
		return ConfigPinballBdConfigById.GetConfig(id, true);
	}

	public IReadOnlyList<PinballWaveConfig>? GetPinballWaveConfigListByLevel(int level)
	{
		return ConfigPinballWaveConfigByLevel.GetConfigList(level, true);
	}

	public Nullable GetPinballSpawnConfigById(int id)
	{
		return ConfigPinballSpawnConfigById.GetConfig(id, true);
	}

	public Nullable GetPinballMonsterSkillDisplayConfigById(int id)
	{
		return ConfigPinballMonsterSkillDisplayById.GetConfig(id, true);
	}

	public Nullable GetPinballMonsterRiskTypeConfigById(int riskTypeId)
	{
		return ConfigPinballMonsterRiskTypeById.GetConfig(riskTypeId, true);
	}

	public Nullable GetPinballAvgStyleConfigById(int style)
	{
		return ConfigPinballAvgStyleConfigById.GetConfig(style, true);
	}

	public static PinballConfig GetOrCreateInstance()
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
		_Instance = new PinballConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PinballConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
