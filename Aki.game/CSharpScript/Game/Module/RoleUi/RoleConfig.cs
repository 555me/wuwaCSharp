using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.World.Model;

namespace CSharpScript.Game.Module.RoleUi;

[Config(0)]
public class RoleConfig : ConfigBase
{
	private readonly Dictionary<int, RoleInfo> RoleInfoMap = new Dictionary<int, RoleInfo>();

	private static RoleConfig? _Instance;

	public static RoleConfig Instance => _Instance;

	public string GetRoleName(string roleNameId)
	{
		return ConfigMultiTextLang.GetLocalTextNew(roleNameId, (string)null);
	}

	public int? LimitStringCount()
	{
		return ConfigCommonParamById.GetIntConfig("character_name_def_limit");
	}

	public string GetRoleResonanceGrowthDescribe(string describeId)
	{
		return ConfigMultiTextLang.GetLocalTextNew(describeId, (string)null);
	}

	public Nullable GetRoleConfig(int id)
	{
		if (id == 0)
		{
			return null;
		}
		return ConfigRoleInfoById.GetConfig(GetBaseRoleId(id), true);
	}

	public string? GetRoleConfigValueByParam(int Id, string? param, string tag)
	{
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = GetRoleConfig(Id);
		if (!roleConfig.HasValue || string.IsNullOrEmpty(param))
		{
			return null;
		}
		RoleInfo value;
		switch (param)
		{
		case "RoleHeadIcon":
			value = roleConfig.Value;
			return value.RoleHeadIcon;
		case "Card":
			value = roleConfig.Value;
			return value.Card;
		case "FormationRoleCard":
			value = roleConfig.Value;
			return value.FormationRoleCard;
		case "RoleStand":
			value = roleConfig.Value;
			return value.RoleStand;
		case "RoleHeadIconBig":
			value = roleConfig.Value;
			return value.RoleHeadIconBig;
		case "RoleHeadIconLarge":
			value = roleConfig.Value;
			return value.RoleHeadIconLarge;
		case "RoleHeadIconCircle":
			value = roleConfig.Value;
			return value.RoleHeadIconCircle;
		default:
			Log.Instance.Error((ELogModule)206, (ELogAuthor)10, "配置的表格字段查询到的资源路径不是字符串类型", new ReadOnlySpan<(string, object)>(("配置的表格字段", (object)tag)));
			return null;
		}
	}

	public Nullable GetRoleMorphConfig(int roleId, int skinId, EUiModelMorphType morphType)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RoleMorph> configList = ConfigRoleMorphByRoleId.GetConfigList(roleId, true);
		if (configList == null || configList.Count <= 0)
		{
			return null;
		}
		foreach (RoleMorph item in configList)
		{
			RoleMorph current = item;
			if (current.Morph == (int)morphType && current.SkinId == skinId)
			{
				return current;
			}
		}
		return null;
	}

	public List<RoleMorph>? GetRoleMorphConfigList(int roleId, int skinId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RoleMorph> configList = ConfigRoleMorphByRoleId.GetConfigList(roleId, true);
		if (configList == null || configList.Count <= 0)
		{
			return null;
		}
		List<RoleMorph> list = new List<RoleMorph>();
		foreach (RoleMorph item in configList)
		{
			RoleMorph current = item;
			if (current.SkinId == skinId)
			{
				list.Add(current);
			}
		}
		return list;
	}

	public Nullable GetAutoRoleConfig(int id)
	{
		return ConfigAutoRoleById.GetConfig(GetBaseRoleId(id), true);
	}

	public int GetBaseRoleId(int id)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		int result = id;
		if (IsTrialRole(id))
		{
			Nullable val = GetTrialRoleConfigByGroupId(id);
			if (!val.HasValue)
			{
				val = GetTrialRoleConfig(id);
			}
			if (val.HasValue)
			{
				TrialRoleInfo value = val.Value;
				result = value.ParentId;
			}
			else
			{
				result = 0;
			}
		}
		return result;
	}

	public bool IsTrialRole(int id)
	{
		return id > 100000;
	}

	public string GetRoleHeadIcon(int roleId, bool isBig = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = GetRoleConfig(roleId);
		RoleInfo value;
		if (!isBig)
		{
			value = roleConfig.Value;
			return value.RoleHeadIcon;
		}
		value = roleConfig.Value;
		return value.RoleHeadIconBig;
	}

	public Nullable GetRoleTrialGroupId(int groupId)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<TrialRoleInfo> configList = ConfigTrialRoleInfoByGroupId.GetConfigList(groupId, true);
		if (configList == null || configList.Count <= 0)
		{
			return null;
		}
		int curWorldLevel = WorldLevelModel.Instance.CurWorldLevel;
		Nullable result = null;
		TrialRoleInfo val = configList[0];
		int num = curWorldLevel - val.WorldLevel;
		foreach (TrialRoleInfo item in configList)
		{
			TrialRoleInfo current = item;
			if (current.WorldLevel == curWorldLevel)
			{
				return current;
			}
			if (current.WorldLevel <= curWorldLevel)
			{
				int num2 = curWorldLevel - current.WorldLevel;
				if (num2 <= num)
				{
					num = num2;
					result = current;
				}
			}
		}
		return result;
	}

	public Nullable GetGenderRoleTrialByGroupId(int groupId)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<TrialRoleInfo> configList = ConfigTrialRoleInfoByGroupId.GetConfigList(groupId, true);
		if (configList == null || configList.Count <= 0)
		{
			return null;
		}
		int playerGender = GetPlayerGender();
		int curWorldLevel = WorldLevelModel.Instance.CurWorldLevel;
		Nullable result = null;
		TrialRoleInfo val = configList[0];
		int num = curWorldLevel - val.WorldLevel;
		foreach (TrialRoleInfo item in configList)
		{
			TrialRoleInfo current = item;
			int gender = current.Gender;
			if (gender >= 0 && playerGender != gender)
			{
				continue;
			}
			if (current.WorldLevel == curWorldLevel)
			{
				return current;
			}
			if (current.WorldLevel <= curWorldLevel)
			{
				int num2 = curWorldLevel - current.WorldLevel;
				if (num2 <= num)
				{
					num = num2;
					result = current;
				}
			}
		}
		return result;
	}

	public Nullable GetDamageConfig(int damageId)
	{
		return DamageModel.Instance.GetDamageConfigById(damageId);
	}

	public IReadOnlyList<RoleBreach>? GetRoleBreachList(int groupId)
	{
		return ConfigRoleBreachByBreachGroupId.GetConfigList(groupId, true);
	}

	public Nullable GetRoleBreachConfig(int groupId, int level)
	{
		return ConfigRoleBreachByBreachGroupIdAndBreachLevel.GetConfig(groupId, level, true);
	}

	public IReadOnlyList<RoleExpItem>? GetRoleExpItemList()
	{
		return ConfigRoleExpItemAll.GetConfigList(true);
	}

	public int? GetRoleExpItemExp(int itemId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRoleExpItemById.GetConfig(itemId, true);
		if (!config.HasValue)
		{
			return null;
		}
		RoleExpItem valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.BasicExp;
	}

	public float? GetRolePerformanceDelayTime()
	{
		return ConfigCommonParamById.GetFloatConfig("action_stand_show_time");
	}

	public int? GetRoleHuluModelId()
	{
		return ConfigCommonParamById.GetIntConfig("role_panel_using_model");
	}

	public IReadOnlyList<RoleAnimAudio>? GetRoleAudioMap(int roleId)
	{
		return ConfigRoleAnimAudioByRoleId.GetConfigList(roleId, true);
	}

	public IReadOnlyList<RoleInfo>? GetRoleList()
	{
		return ConfigRoleInfoAll.GetConfigList(true);
	}

	public IReadOnlyList<RoleInfo>? GetRoleListByType(ERoleType type)
	{
		return ConfigRoleInfoByRoleType.GetConfigList((int)type, true);
	}

	public int? GetResonAnimationInterval()
	{
		return ConfigCommonParamById.GetIntConfig("role_reson_animation_interval");
	}

	public int? GetRoleLevelUpSuccessDelayTime()
	{
		return ConfigCommonParamById.GetIntConfig("RoleLevelUpSuccessDelayTime");
	}

	public int? GetRoleBreachSuccessDelayTime()
	{
		return ConfigCommonParamById.GetIntConfig("RoleBreachSuccessDelayTime");
	}

	public int? GetWeaponLevelUpSuccessDelayTime()
	{
		return ConfigCommonParamById.GetIntConfig("WeaponLevelUpSuccessDelayTime");
	}

	public int? GetWeaponBreachDaDelayTime()
	{
		return ConfigCommonParamById.GetIntConfig("WeaponBreachChangeDelay");
	}

	public int? GetRoleElementSwitchDelayTime()
	{
		return ConfigCommonParamById.GetIntConfig("RoleElementSwitchDelayTime");
	}

	public int? GetRoleElementTransferFunctionId()
	{
		return ConfigCommonParamById.GetIntConfig("RoleElementTransferFunctionId");
	}

	public int? GetRoleGenderSwitchDelayTime()
	{
		return ConfigCommonParamById.GetIntConfig("RoleGenderSwitchDelayTime");
	}

	public Nullable GetRoleLevelConsume(int levelConsumeId, int level)
	{
		return ConfigRoleLevelConsumeByConsumeGroupIdAndLevel.GetConfig(levelConsumeId, level, true);
	}

	public Nullable GetRoleQualityInfo(int qualityId)
	{
		return ConfigRoleQualityInfoById.GetConfig(qualityId, true);
	}

	public Nullable GetTrialRoleConfig(int id)
	{
		return ConfigTrialRoleInfoById.GetConfig(id, true);
	}

	public Nullable GetTrialRoleConfigByGroupId(int id)
	{
		return GetGenderRoleTrialByGroupId(id);
	}

	public int GetTrialRoleIdConfigByGroupId(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable genderRoleTrialByGroupId = GetGenderRoleTrialByGroupId(id);
		if (!genderRoleTrialByGroupId.HasValue)
		{
			return id;
		}
		TrialRoleInfo value = genderRoleTrialByGroupId.Value;
		return value.Id;
	}

	public Nullable GetRoleTrainingDegreeConfig(int level)
	{
		return ConfigRoleTrainingDegreeByDifficultyLevel.GetConfig(level, true);
	}

	public IReadOnlyList<MainRoleConfig>? GetMainRoleByGender(LoginDefine.ELoginSex gender)
	{
		return ConfigMainRoleConfigByGender.GetConfigList((int)gender, true);
	}

	public Nullable GetMainRoleById(int id)
	{
		return ConfigMainRoleConfigById.GetConfig(id, true);
	}

	public IReadOnlyList<MainRoleConfig>? GetAllMainRoleConfig()
	{
		return ConfigMainRoleConfigAll.GetConfigList(true);
	}

	public Nullable GetRoleTagConfig(int tagId)
	{
		return ConfigRoleTagById.GetConfig(tagId, true);
	}

	public List<int> GetAllRoleTagList()
	{
		List<int> allTagIdList = new List<int>();
		IReadOnlyList<RoleTag> allRoleTagConfig = GetAllRoleTagConfig();
		List<RoleTag> list = new List<RoleTag>();
		if (allRoleTagConfig != null)
		{
			list.AddRange(allRoleTagConfig);
		}
		list.Sort((RoleTag a, RoleTag b) => a.SortId - b.SortId);
		list.ForEach((RoleTag data) =>
		{
			allTagIdList.Add(data.Id);
		});
		return allTagIdList;
	}

	public IReadOnlyList<RoleTag>? GetAllRoleTagConfig()
	{
		return ConfigRoleTagAll.GetConfigList(true);
	}

	protected override bool OnClear()
	{
		RoleInfoMap.Clear();
		return true;
	}

	private int GetPlayerGender()
	{
		return PlayerInfoModel.Instance.GetPlayerGender() switch
		{
			EPlayerGender.Female => 0, 
			EPlayerGender.Male => 1, 
			_ => -1, 
		};
	}

	public Nullable GetRoleBodyConfig(int roleId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo value = GetRoleConfig(roleId).Value;
		return ConfigRoleBodyById.GetConfig(value.RoleBody, true);
	}

	public Nullable GetSkillBranchConfigById(int id)
	{
		return ConfigSkillBranchById.GetConfig(id, true);
	}

	public int[] GetRoleBranchIds(int roleId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		int id = (RoleUtils.IsTrialRole(roleId) ? RoleUtils.GetTrailRoleRealRoleId(roleId) : roleId);
		Nullable roleConfig = GetRoleConfig(id);
		if (!roleConfig.HasValue)
		{
			return new int[0];
		}
		RoleInfo value = roleConfig.Value;
		int skillBranchIdsLength = value.SkillBranchIdsLength;
		int[] array = new int[skillBranchIdsLength];
		for (int i = 0; i < skillBranchIdsLength; i++)
		{
			int num = i;
			value = roleConfig.Value;
			array[num] = value.SkillBranchIds(i);
		}
		return array;
	}

	public List<SkillBranch> GetRoleBranchList(int roleId)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		int[] roleBranchIds = GetRoleBranchIds(roleId);
		List<SkillBranch> list = new List<SkillBranch>();
		int[] array = roleBranchIds;
		foreach (int id in array)
		{
			Nullable skillBranchConfigById = GetSkillBranchConfigById(id);
			if (skillBranchConfigById.HasValue)
			{
				list.Add(skillBranchConfigById.Value);
			}
		}
		return list;
	}

	public int GetRoleDefaultBranch(int roleId)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (RoleUtils.IsTrialRole(roleId))
		{
			Nullable trialRoleConfig = GetTrialRoleConfig(roleId);
			if (trialRoleConfig.HasValue)
			{
				TrialRoleInfo value = trialRoleConfig.Value;
				if (value.DefaultSkillBranchId != 0)
				{
					value = trialRoleConfig.Value;
					return value.DefaultSkillBranchId;
				}
			}
		}
		Nullable roleConfig = GetRoleConfig(roleId);
		if (!roleConfig.HasValue)
		{
			return 0;
		}
		RoleInfo value2 = roleConfig.Value;
		return value2.DefaultSkillBranchId;
	}

	public int[] GetSkillNodeBranchIds(int nodeId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Nullable skillTreeNode = RoleSkillConfig.Instance.GetSkillTreeNode(nodeId);
		if (!skillTreeNode.HasValue)
		{
			return new int[0];
		}
		SkillTree value = skillTreeNode.Value;
		int skillBranchIdsLength = value.SkillBranchIdsLength;
		int[] array = new int[skillBranchIdsLength];
		for (int i = 0; i < skillBranchIdsLength; i++)
		{
			int num = i;
			value = skillTreeNode.Value;
			array[num] = value.SkillBranchIds(i);
		}
		return array;
	}

	public string GetSkillBranchActivatedDescKey()
	{
		return ConfigCommonParamById.GetStringConfig("SkillBranchActivatedDescKey") ?? "";
	}

	public string GetSkillBranchSwitchSuccessKey()
	{
		return ConfigCommonParamById.GetStringConfig("SkillBranchSwitchSuccessTipsKey") ?? "";
	}

	public List<SkillBranch> GetSkillNodeBranchList(int nodeId)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		int[] skillNodeBranchIds = GetSkillNodeBranchIds(nodeId);
		List<SkillBranch> list = new List<SkillBranch>();
		int[] array = skillNodeBranchIds;
		foreach (int id in array)
		{
			Nullable skillBranchConfigById = GetSkillBranchConfigById(id);
			if (skillBranchConfigById.HasValue)
			{
				list.Add(skillBranchConfigById.Value);
			}
		}
		return list;
	}

	public Nullable GetOrnamentConfig(int id)
	{
		Nullable config = ConfigOrnamentById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)328, (ELogAuthor)98, "饰品配置为空", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		}
		return config;
	}

	public IReadOnlyList<Ornament> GetAllOrnamentConfig()
	{
		IReadOnlyList<Ornament> configList = ConfigOrnamentAll.GetConfigList(true);
		return configList ?? Array.Empty<Ornament>();
	}

	public string GetRoleLangStateGroup(int roleId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRoleInfoLangByRoleId.GetConfig(roleId, true);
		if (!config.HasValue)
		{
			return "";
		}
		RoleInfoLang value = config.Value;
		return value.StateGroupName;
	}

	public static RoleConfig GetOrCreateInstance()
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
		_Instance = new RoleConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoleConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
