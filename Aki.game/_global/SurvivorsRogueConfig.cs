using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class SurvivorsRogueConfig : ConfigBase
{
	private static SurvivorsRogueConfig? _Instance;

	public static SurvivorsRogueConfig Instance => _Instance;

	public Nullable GetSurvivorsActivityConfigByActivityId(int activityId)
	{
		return ConfigSurvivorsActivityConfigByActivityId.GetConfig(activityId, true);
	}

	public IReadOnlyList<SurvivorsLevel> GetAllSurvivorsLevelByActId(int actId)
	{
		IReadOnlyList<SurvivorsLevel> configList = ConfigSurvivorsLevelByActivityId.GetConfigList(actId, true);
		if (configList != null)
		{
			return configList;
		}
		return new List<SurvivorsLevel>();
	}

	public Nullable GetSurvivorsLevel(int levelId)
	{
		return ConfigSurvivorsLevelById.GetConfig(levelId, true);
	}

	public int GetMaxWaveNumByLevelId(int levelId)
	{
		return ConfigSurvivorsWaveByLevel.GetConfigList(levelId, true)?.Count ?? 0;
	}

	public int GetWaveDuration(int levelId, int waveId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SurvivorsWave> configList = ConfigSurvivorsWaveByLevel.GetConfigList(levelId, true);
		if (configList == null)
		{
			return 0;
		}
		for (int i = 0; i < configList.Count; i++)
		{
			SurvivorsWave val = configList[i];
			if (val.Wave == waveId)
			{
				return val.WaveTime;
			}
		}
		return 0;
	}

	public int GetWaveType(int levelId, int waveId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SurvivorsWave> configList = ConfigSurvivorsWaveByLevel.GetConfigList(levelId, true);
		if (configList == null)
		{
			return 0;
		}
		for (int i = 0; i < configList.Count; i++)
		{
			SurvivorsWave val = configList[i];
			if (val.Wave == waveId)
			{
				return val.WaveType;
			}
		}
		return 0;
	}

	public bool IsBonusWave(int levelId, int waveId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SurvivorsWave> configList = ConfigSurvivorsWaveByLevel.GetConfigList(levelId, true);
		if (configList == null)
		{
			return false;
		}
		for (int i = 0; i < configList.Count; i++)
		{
			SurvivorsWave val = configList[i];
			if (val.Wave == waveId)
			{
				return val.TreasurePoolLength > 0;
			}
		}
		return false;
	}

	public bool IsBoss(int templateId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSurvivorsMonsterTypeByTemplateId.GetConfig(templateId, true);
		if (!config.HasValue)
		{
			return false;
		}
		SurvivorsMonsterType value = config.Value;
		return value.RiskType == 3;
	}

	public IReadOnlyList<SurvivorsRole> GetAllSurvivorsRoleByActId(int actId)
	{
		IReadOnlyList<SurvivorsRole> configList = ConfigSurvivorsRoleByActivityId.GetConfigList(actId, true);
		if (configList != null)
		{
			return configList;
		}
		return new List<SurvivorsRole>();
	}

	public Nullable GetSurvivorsRole(int roleId)
	{
		return ConfigSurvivorsRoleById.GetConfig(roleId, true);
	}

	public Nullable GetSurvivorsRoleLv(int lvId)
	{
		return ConfigSurvivorsRoleLvById.GetConfig(lvId, true);
	}

	public IReadOnlyList<SurvivorsRoleLv> GetSurvivorsRoleLvListByRoleId(int roleId)
	{
		IReadOnlyList<SurvivorsRoleLv> configList = ConfigSurvivorsRoleLvByRoleId.GetConfigList(roleId, true);
		if (configList != null)
		{
			return configList;
		}
		return new List<SurvivorsRoleLv>();
	}

	public Nullable GetSurvivorsRoleEvolve(int evolveId)
	{
		return ConfigSurvivorsRoleEvolveById.GetConfig(evolveId, true);
	}

	public Nullable GetSurvivorsRoleDefaultEvolve(int roleId)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		Nullable survivorsRole = GetSurvivorsRole(roleId);
		if (!survivorsRole.HasValue)
		{
			return null;
		}
		int num = 0;
		int num2 = int.MaxValue;
		int num3 = 0;
		while (true)
		{
			int num4 = num3;
			SurvivorsRole value = survivorsRole.Value;
			if (num4 >= value.EvolveIdsLength)
			{
				break;
			}
			value = survivorsRole.Value;
			Nullable val = value.EvolveIds(num3);
			if (val.HasValue)
			{
				DicIntInt value2 = val.Value;
				if (value2.Value <= num2)
				{
					value2 = val.Value;
					num2 = value2.Value;
					value2 = val.Value;
					num = value2.Key;
				}
			}
			num3++;
		}
		if (num == 0)
		{
			return null;
		}
		return GetSurvivorsRoleEvolve(num);
	}

	public IReadOnlyList<SurvivorsWeapon> GetAllSurvivorsWeaponByActId(int actId)
	{
		IReadOnlyList<SurvivorsWeapon> configList = ConfigSurvivorsWeaponByActivityId.GetConfigList(actId, true);
		if (configList != null)
		{
			return configList;
		}
		return new List<SurvivorsWeapon>();
	}

	public Nullable GetSurvivorsWeapon(int weaponId)
	{
		return ConfigSurvivorsWeaponById.GetConfig(weaponId, true);
	}

	public Nullable GetSurvivorsWeaponDefaultEvolve(int weaponId)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		Nullable survivorsWeapon = GetSurvivorsWeapon(weaponId);
		if (!survivorsWeapon.HasValue)
		{
			return null;
		}
		int num = 0;
		int num2 = int.MaxValue;
		int num3 = 0;
		while (true)
		{
			int num4 = num3;
			SurvivorsWeapon value = survivorsWeapon.Value;
			if (num4 >= value.EvolveIdsLength)
			{
				break;
			}
			value = survivorsWeapon.Value;
			Nullable val = value.EvolveIds(num3);
			if (val.HasValue)
			{
				DicIntInt value2 = val.Value;
				if (value2.Value <= num2)
				{
					value2 = val.Value;
					num2 = value2.Value;
					value2 = val.Value;
					num = value2.Key;
				}
			}
			num3++;
		}
		if (num == 0)
		{
			return null;
		}
		return GetSurvivorsWeaponEvolve(num);
	}

	public Nullable GetSurvivorsWeaponLv(int lvId)
	{
		return ConfigSurvivorsWeaponLvById.GetConfig(lvId, true);
	}

	public IReadOnlyList<SurvivorsWeaponLv> GetSurvivorsWeaponLvListByWeaponId(int weaponId)
	{
		IReadOnlyList<SurvivorsWeaponLv> configList = ConfigSurvivorsWeaponLvByWeaponId.GetConfigList(weaponId, true);
		if (configList != null)
		{
			return configList;
		}
		return new List<SurvivorsWeaponLv>();
	}

	public Nullable GetSurvivorsWeaponEvolve(int evolveId)
	{
		return ConfigSurvivorsWeaponEvolveById.GetConfig(evolveId, true);
	}

	public IReadOnlyList<SurvivorsTalentTree> GetAllTalentTreeNodeByActId(int actId)
	{
		IReadOnlyList<SurvivorsTalentTree> configList = ConfigSurvivorsTalentTreeByActivityId.GetConfigList(actId, true);
		if (configList != null)
		{
			return configList;
		}
		return new List<SurvivorsTalentTree>();
	}

	public Nullable GetTalentTreeNode(int nodeId)
	{
		return ConfigSurvivorsTalentTreeById.GetConfig(nodeId, true);
	}

	public Nullable GetTalentTreeEffect(int effectId)
	{
		return ConfigSurvivorsTalentEffectById.GetConfig(effectId, true);
	}

	public IReadOnlyList<SurvivorsItem> GetAllSurvivorsItemByActId(int actId)
	{
		IReadOnlyList<SurvivorsItem> configList = ConfigSurvivorsItemByActivityId.GetConfigList(actId, true);
		if (configList != null)
		{
			return configList;
		}
		return new List<SurvivorsItem>();
	}

	public Nullable GetSurvivorsItem(int weaponId)
	{
		return ConfigSurvivorsItemById.GetConfig(weaponId, true);
	}

	public Nullable GetQualityConfig(int qualityId)
	{
		return ConfigSurvivorsQualityById.GetConfig(qualityId, true);
	}

	public Nullable GetPropertyConfig(int propertyId)
	{
		return ConfigSurvivorsPropertyById.GetConfig(propertyId, true);
	}

	public IReadOnlyList<SkillGameplayButton>? GetSkillButtonConfigByType(int type)
	{
		return ConfigSkillGameplayButtonByGameplayType.GetConfigList(type, true);
	}

	public Nullable GetComboConfig(int levelId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable survivorsLevel = GetSurvivorsLevel(levelId);
		if (!survivorsLevel.HasValue)
		{
			return null;
		}
		SurvivorsLevel value = survivorsLevel.Value;
		return ConfigSurvivorsComboById.GetConfig(value.ComboCfgId, true);
	}

	public Nullable GetSurvivorsTask(int taskId)
	{
		return ConfigSurvivorsTaskById.GetConfig(taskId, true);
	}

	public IReadOnlyList<SurvivorsTask> GetSurvivorsTaskByActId(int actId)
	{
		IReadOnlyList<SurvivorsTask> configList = ConfigSurvivorsTaskByActivityId.GetConfigList(actId, true);
		if (configList != null)
		{
			return configList;
		}
		return new List<SurvivorsTask>();
	}

	public IReadOnlyList<SurvivorsScoreReward> GetAllSurvivorsScoreRewardByActId(int actId)
	{
		IReadOnlyList<SurvivorsScoreReward> configList = ConfigSurvivorsScoreRewardByActivity.GetConfigList(actId, true);
		if (configList != null)
		{
			return configList;
		}
		return new List<SurvivorsScoreReward>();
	}

	public static SurvivorsRogueConfig GetOrCreateInstance()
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
		_Instance = new SurvivorsRogueConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SurvivorsRogueConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
