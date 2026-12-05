using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Kurotato;

[Config(0)]
public class KurotatoConfig : ConfigBase
{
	private static KurotatoConfig? _Instance;

	public static KurotatoConfig Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	public bool IsServerCtrlProperty(int propertyId)
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("KurotatoServerCtrlProperty");
		if (intArrayConfig == null)
		{
			return false;
		}
		for (int i = 0; i < intArrayConfig.Count; i++)
		{
			if (intArrayConfig[i] == propertyId)
			{
				return true;
			}
		}
		return false;
	}

	public Nullable GetItemConfigByItemId(int itemId)
	{
		return ConfigKurotatoItemById.GetConfig(itemId, true);
	}

	public IReadOnlyList<KurotatoItem>? GetItemConfigList()
	{
		return ConfigKurotatoItemAll.GetConfigList(true);
	}

	public Nullable GetQualityByQuality(int quality)
	{
		return ConfigKurotatoQualityById.GetConfig(quality, true);
	}

	public IReadOnlyList<KurotatoQuality>? GetQualityList()
	{
		return ConfigKurotatoQualityAll.GetConfigList(true);
	}

	public int GetMaxQualityByGroupId(int groupId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<KurotatoWeapon> configList = ConfigKurotatoWeaponByGroupId.GetConfigList(groupId, true);
		int num = 0;
		if (configList == null)
		{
			return num;
		}
		foreach (KurotatoWeapon item in configList)
		{
			KurotatoWeapon current = item;
			num = Math.Max(num, current.Quality);
		}
		return num;
	}

	public int GetHelpIdRoleInfo()
	{
		return ConfigCommonParamById.GetIntConfig("KurotatoRoleInfoHelpId").GetValueOrDefault();
	}

	public int GetHelpIdAttrInfo()
	{
		return ConfigCommonParamById.GetIntConfig("KurotatoAttrInfoHelpId").GetValueOrDefault();
	}

	public int GetHelpIdAttrSelect()
	{
		return ConfigCommonParamById.GetIntConfig("KurotatoAttrSelectHelpId").GetValueOrDefault();
	}

	public int GetHelpIdShop()
	{
		return ConfigCommonParamById.GetIntConfig("KurotatoShopHelpId").GetValueOrDefault();
	}

	public Nullable GetFormulaById(int id)
	{
		return ConfigKurotatoFormulaById.GetConfig(id, true);
	}

	public List<KurotatoExp> GetExpList()
	{
		List<KurotatoExp> list = new List<KurotatoExp>(ConfigKurotatoExpAll.GetConfigList(true));
		list.Sort((KurotatoExp a, KurotatoExp b) => a.LevelExp - b.LevelExp);
		return list;
	}

	public int GetExpByLevel(int level, int activityConfigId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigKurotatoExpByLevelAndActivityId.GetConfig(level, activityConfigId, true);
		if (!config.HasValue)
		{
			return 0;
		}
		KurotatoExp valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.LevelExp;
	}

	public int GetMaxLevel(int activityConfigId)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<KurotatoExp> configList = ConfigKurotatoExpAll.GetConfigList(true);
		int num = 1;
		foreach (KurotatoExp item in configList)
		{
			KurotatoExp current = item;
			if (current.ActivityId == activityConfigId)
			{
				num = Math.Max(num, current.RoleLevel);
			}
		}
		return num;
	}

	public Nullable GetLevelConfig(int levelId)
	{
		return ConfigKurotatoLevelById.GetConfig(levelId, true);
	}

	public IReadOnlyList<KurotatoLevel>? GetLevelListByDifficulty(int difficulty)
	{
		return ConfigKurotatoLevelByDifficulty.GetConfigList(difficulty, true);
	}

	public IReadOnlyList<KurotatoLevel>? GetLevelList()
	{
		return ConfigKurotatoLevelAll.GetConfigList(true);
	}

	public Nullable GetLevelGroupConfig(int id)
	{
		return ConfigKurotatoLevelGroupByGroupId.GetConfig(id, true);
	}

	public Nullable GetWeaponBuildById(int buildId)
	{
		return ConfigKurotatoWeaponBuildById.GetConfig(buildId, true);
	}

	public Nullable GetWeaponGroupById(int groupId)
	{
		return ConfigKurotatoWeaponGroupById.GetConfig(groupId, true);
	}

	public Nullable GetWeaponConfigByWeaponId(int weaponId)
	{
		return ConfigKurotatoWeaponById.GetConfig(weaponId, true);
	}

	public IReadOnlyList<KurotatoWeapon>? GetWeaponConfigList()
	{
		return ConfigKurotatoWeaponAll.GetConfigList(true);
	}

	public Nullable GetWeaponGroupConfigByWeaponId(int weaponId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable weaponConfigByWeaponId = GetWeaponConfigByWeaponId(weaponId);
		if (!weaponConfigByWeaponId.HasValue)
		{
			return null;
		}
		KurotatoWeapon value = weaponConfigByWeaponId.Value;
		return GetWeaponGroupById(value.GroupId);
	}

	public Nullable GetEffectById(int effectId)
	{
		return ConfigKurotatoEffectById.GetConfig(effectId, true);
	}

	public Nullable GetPropertyById(int propertyId)
	{
		return ConfigKurotatoPropertyById.GetConfig(propertyId, true);
	}

	public Nullable GetPropertyByName(string propertyName)
	{
		return ConfigKurotatoPropertyByName.GetConfig(propertyName, true);
	}

	public Nullable GetPropertyByPropertyVarName(string propertyVarName)
	{
		return ConfigKurotatoPropertyByPropertyVarName.GetConfig(propertyVarName, true);
	}

	public IReadOnlyList<KurotatoProperty> GetAllProperty()
	{
		return ConfigKurotatoPropertyAll.GetConfigList(true) ?? new List<KurotatoProperty>();
	}

	public Nullable GetCharacterById(int characterId)
	{
		return ConfigKurotatoCharacterById.GetConfig(characterId, true);
	}

	public IReadOnlyList<KurotatoCharacter>? GetCharacterList()
	{
		return ConfigKurotatoCharacterAll.GetConfigList(true);
	}

	public IReadOnlyList<KurotatoCharacter>? GetCharacterListByActivityId(int activityId)
	{
		return ConfigKurotatoCharacterByActivityId.GetConfigList(activityId, true);
	}

	public Nullable GetLevelCharacterByRoleIdAndLevelId(int roleId, int levelId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<KurotatoLevelCharacter> configList = ConfigKurotatoLevelCharacterByCharacterIdAndLevelId.GetConfigList(roleId, levelId, true);
		if (configList == null || configList.Count == 0)
		{
			return null;
		}
		return configList[0];
	}

	public IReadOnlyList<KurotatoWaveLevel>? GetWaveLevelConfigList()
	{
		return ConfigKurotatoWaveLevelAll.GetConfigList(true);
	}

	public Nullable GetActivityConfig(int activityId)
	{
		return ConfigKurotatoActivityConfigByActivityId.GetConfig(activityId, true);
	}

	public IReadOnlyList<KurotatoLevel> GetAllKurotatoLevelConfig()
	{
		return ConfigKurotatoLevelAll.GetConfigList(true) ?? new List<KurotatoLevel>();
	}

	public Nullable GetKurotatoLevelConfig(int levelId)
	{
		return ConfigKurotatoLevelById.GetConfig(levelId, true);
	}

	public IReadOnlyList<KurotatoLevelGroup> GetAllKurotatoLevelGroupConfig()
	{
		return ConfigKurotatoLevelGroupAll.GetConfigList(true) ?? new List<KurotatoLevelGroup>();
	}

	public Nullable GetKurotatoLevelGroupConfig(int groupId)
	{
		return ConfigKurotatoLevelGroupByGroupId.GetConfig(groupId, true);
	}

	public Nullable GetLevelSecondGroupConfig(int id)
	{
		return ConfigKurotatoLevelSecondGroupById.GetConfig(id, true);
	}

	public IReadOnlyList<KurotatoLevel>? GetLevelListBySecondGroup(int secondGroupId)
	{
		return ConfigKurotatoLevelBySecondGroup.GetConfigList(secondGroupId, true);
	}

	public IReadOnlyList<KurotatoWave> GetAllWaveConfig()
	{
		return ConfigKurotatoWaveAll.GetConfigList(true) ?? new List<KurotatoWave>();
	}

	public List<KurotatoWave> GetWaveByLevelId(int levelId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<KurotatoWave> configList = ConfigKurotatoWaveAll.GetConfigList(true);
		if (configList == null)
		{
			return new List<KurotatoWave>();
		}
		List<KurotatoWave> list = new List<KurotatoWave>();
		foreach (KurotatoWave item in configList)
		{
			KurotatoWave current = item;
			if (current.Level == levelId)
			{
				list.Add(current);
			}
		}
		return list;
	}

	public Nullable GetMonsterByLevelIdAndWaveId(int levelId, int waveId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<KurotatoWave> configList = ConfigKurotatoWaveAll.GetConfigList(true);
		if (configList == null)
		{
			return null;
		}
		foreach (KurotatoWave item in configList)
		{
			KurotatoWave current = item;
			if (current.Level == levelId && current.Wave == waveId)
			{
				return current;
			}
		}
		return null;
	}

	public Nullable GetSpawnById(int spawnId)
	{
		return ConfigKurotatoSpawnById.GetConfig(spawnId, true);
	}

	public Nullable GetWaypointsById(int waypointsId)
	{
		return ConfigKurotatoWaypointsById.GetConfig(waypointsId, true);
	}

	public Nullable GetStructureConfigById(int structureId)
	{
		return ConfigKurotatoStructureById.GetConfig(structureId, true);
	}

	public Nullable GetMonsterConfigById(int monsterId)
	{
		return ConfigKurotatoMonsterById.GetConfig(monsterId, true);
	}

	public Nullable GetMonsterTypeById(int monsterId)
	{
		return ConfigKurotatoMonsterTypeById.GetConfig(monsterId, true);
	}

	public bool WaveHasRiskType(KurotatoWave waveConfig, EKurotatoRiskType riskType)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		foreach (int item in waveConfig.MonsterSpawnGroupIter())
		{
			Nullable spawnById = GetSpawnById(item);
			if (!spawnById.HasValue)
			{
				continue;
			}
			KurotatoSpawn value = spawnById.Value;
			foreach (int item2 in value.MonsterIdsIter())
			{
				Nullable monsterConfigById = GetMonsterConfigById(item2);
				if (!monsterConfigById.HasValue)
				{
					continue;
				}
				KurotatoMonster value2 = monsterConfigById.Value;
				Nullable monsterTypeById = GetMonsterTypeById(value2.MonsterType);
				if (monsterTypeById.HasValue)
				{
					KurotatoMonsterType value3 = monsterTypeById.Value;
					if (value3.RiskType == (int)riskType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public IReadOnlyList<KurotatoMonsterTag> GetAllMonsterTagList()
	{
		return ConfigKurotatoMonsterTagAll.GetConfigList(true) ?? new List<KurotatoMonsterTag>();
	}

	public Nullable GetMonsterTagById(int tagId)
	{
		return ConfigKurotatoMonsterTagById.GetConfig(tagId, true);
	}

	public Nullable GetMonsterRiskConfig(int typeId)
	{
		return ConfigKurotatoMonsterRiskById.GetConfig(typeId, true);
	}

	public Nullable GetBodyTypeConfig(int bodyTypeId)
	{
		return ConfigKurotatoMonsterBodyById.GetConfig(bodyTypeId, true);
	}

	public Nullable GetBaseProperty(int id)
	{
		return ConfigKSCBasePropertyById.GetConfig(id, true);
	}

	public Nullable GetMonsterAttribute(int id)
	{
		return ConfigKurotatoMonsterAttributeById.GetConfig(id, true);
	}

	public IReadOnlyList<KurotatoResAward> GetAllNormalRewardConfig()
	{
		return ConfigKurotatoResAwardAll.GetConfigList(true) ?? new List<KurotatoResAward>();
	}

	public Nullable GetNormalRewardConfigById(int rewardId)
	{
		return ConfigKurotatoResAwardById.GetConfig(rewardId, true);
	}

	public IReadOnlyList<KurotatoLimitAward> GetAllLimitRewardConfig()
	{
		return ConfigKurotatoLimitAwardAll.GetConfigList(true) ?? new List<KurotatoLimitAward>();
	}

	public Nullable GetLimitRewardConfigById(int rewardId)
	{
		return ConfigKurotatoLimitAwardById.GetConfig(rewardId, true);
	}

	public IReadOnlyList<KurotatoRewardTab> GetAllRewardTabConfig()
	{
		return ConfigKurotatoRewardTabAll.GetConfigList(true) ?? new List<KurotatoRewardTab>();
	}

	public Nullable GetRewardTabConfigById(int tabId)
	{
		return ConfigKurotatoRewardTabById.GetConfig(tabId, true);
	}

	public IReadOnlyList<KurotatoScoreAward> GetAllKurotatoScoreAwardConfig()
	{
		return ConfigKurotatoScoreAwardAll.GetConfigList(true) ?? new List<KurotatoScoreAward>();
	}

	public Nullable GetKurotatoScoreAwardConfigById(int rewardId)
	{
		return ConfigKurotatoScoreAwardById.GetConfig(rewardId, true);
	}

	public IReadOnlyList<KurotatoHandbook>? GetKurotatoHandBookListByActivityIdAndType(int activityId, EKurotatoHandBookType type)
	{
		return ConfigKurotatoHandbookByActivityIdAndType.GetConfigList(activityId, (int)type, true);
	}

	public int GetMonsterRiskType(int configId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigKurotatoMonsterById.GetConfig(configId, true);
		if (!config.HasValue)
		{
			return 0;
		}
		KurotatoMonster value = config.Value;
		Nullable config2 = ConfigKurotatoMonsterTypeById.GetConfig(value.MonsterType, true);
		if (!config2.HasValue)
		{
			return 0;
		}
		KurotatoMonsterType value2 = config2.Value;
		return value2.RiskType;
	}

	public static KurotatoConfig GetOrCreateInstance()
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
		_Instance = new KurotatoConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static KurotatoConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
