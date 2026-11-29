using System;
using System.Collections.Generic;
using Aki.Config;

public class RoleSkillConfig : ConfigBase
{
	private static RoleSkillConfig? _Instance;

	public static RoleSkillConfig Instance => _Instance;

	public Nullable GetSkillConfigById(int skillId)
	{
		Nullable config = ConfigSkillById.GetConfig(skillId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)10, "当前选中的技能配置为空", new ReadOnlySpan<(string, object)>(("id", (object)skillId)));
		}
		return config;
	}

	public Nullable GetSkillLevelConfigByGroupIdAndLevel(int skillLevelGroupId, int level)
	{
		Nullable config = ConfigSkillLevelBySkillLevelGroupIdAndSkillId.GetConfig(skillLevelGroupId, level, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("skillLevelGroupId", skillLevelGroupId);
			buffer[1] = ("level", level);
			instance.Error((ELogModule)65, (ELogAuthor)10, "技能配置为空", (ReadOnlySpan<(string, object)>)buffer);
		}
		return config;
	}

	public IReadOnlyList<SkillLevel>? GetSkillLevelConfigList(int skillId)
	{
		return ConfigSkillLevelBySkillLevelGroupId.GetConfigList(skillId, true);
	}

	public string? GetSkillTypeNameLocalText(int skillTypeId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSkillTypeById.GetConfig(skillTypeId, true);
		if (config.HasValue)
		{
			SkillType value = config.Value;
			return ConfigMultiTextLang.GetLocalTextNew(value.TypeName, (string)null);
		}
		return null;
	}

	public IReadOnlyList<Skill>? GetSkillList(int skillGroupId)
	{
		return ConfigSkillBySkillGroupId.GetConfigList(skillGroupId, true);
	}

	public Nullable GetSkillTreeNode(int nodeId)
	{
		Nullable config = ConfigSkillTreeById.GetConfig(nodeId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)44, "技能树配置为空，Id = ", new ReadOnlySpan<(string, object)>(("nodeId", (object)nodeId)));
		}
		return config;
	}

	public IReadOnlyList<SkillTree>? GetSkillTreeNodeListByGroupId(int nodeGroupId)
	{
		return ConfigSkillTreeByNodeGroup.GetConfigList(nodeGroupId, true);
	}

	public Nullable GetSkillTreeNodeByGroupIdAndIndex(int nodeGroupId, int nodeIndex)
	{
		Nullable config = ConfigSkillTreeByNodeGroupAndNodeIndex.GetConfig(nodeGroupId, nodeIndex, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)44, "技能树配置为空，NodeGroup = " + nodeGroupId + ", NodeIndex = " + nodeIndex, default(ReadOnlySpan<(string, object)>));
		}
		return config;
	}

	public Nullable GetSkillTreeNodeByGroupIdAndSkillId(int nodeGroupId, int skillId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SkillTree> skillTreeNodeListByGroupId = GetSkillTreeNodeListByGroupId(nodeGroupId);
		if (skillTreeNodeListByGroupId == null)
		{
			return null;
		}
		foreach (SkillTree item in skillTreeNodeListByGroupId)
		{
			SkillTree current = item;
			if (current.SkillId == skillId)
			{
				return current;
			}
		}
		return null;
	}

	public Nullable GetSkillConditionById(int skillConditionId)
	{
		Nullable config = ConfigSkillConditionById.GetConfig(skillConditionId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)44, "技能条件配置为空，Id = ", new ReadOnlySpan<(string, object)>(("skillConditionId", (object)skillConditionId)));
		}
		return config;
	}

	public IEnumerable<Nullable> GetRoleSkillTreeConsume(int skillNodeId, int level)
	{
		Nullable skillTreeConfig = GetSkillTreeNode(skillNodeId);
		if (!skillTreeConfig.HasValue)
		{
			yield break;
		}
		SkillTree value = skillTreeConfig.Value;
		int skillId = value.SkillId;
		int i;
		if (skillId == 0)
		{
			i = 0;
			while (true)
			{
				int num = i;
				value = skillTreeConfig.Value;
				if (num < value.ConsumeLength)
				{
					value = skillTreeConfig.Value;
					yield return value.Consume(i);
					int num2 = i + 1;
					i = num2;
					continue;
				}
				break;
			}
			yield break;
		}
		Nullable skillConfigById = GetSkillConfigById(skillId);
		if (!skillConfigById.HasValue)
		{
			yield break;
		}
		Skill value2 = skillConfigById.Value;
		int skillLevelGroupId = value2.SkillLevelGroupId;
		if (skillLevelGroupId == 0)
		{
			yield break;
		}
		Nullable levelConfig = GetSkillLevelConfigByGroupIdAndLevel(skillLevelGroupId, level);
		if (!levelConfig.HasValue)
		{
			yield break;
		}
		i = 0;
		while (true)
		{
			int num3 = i;
			SkillLevel value3 = levelConfig.Value;
			if (num3 < value3.ConsumeLength)
			{
				value3 = levelConfig.Value;
				yield return value3.Consume(i);
				int num2 = i + 1;
				i = num2;
				continue;
			}
			break;
		}
	}

	public Nullable GetRoleSkillDescriptionConfigById(int id)
	{
		Nullable config = ConfigSkillDescriptionById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)44, "技能描述配置为空，Id = ", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public IReadOnlyList<SkillDescription>? GetAllRoleSkillDescConfigByGroupId(int groupId)
	{
		IReadOnlyList<SkillDescription> configList = ConfigSkillDescriptionBySkillLevelGroupId.GetConfigList(groupId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)38, "技能描述配置为空", new ReadOnlySpan<(string, object)>(("GroupId", (object)groupId)));
		}
		return configList;
	}

	public Nullable GetSkillInputConfigById(int skillInputId)
	{
		Nullable config = ConfigSkillInputById.GetConfig(skillInputId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)44, "技能出招表配置为空，Id = ", new ReadOnlySpan<(string, object)>(("skillInputId", (object)skillInputId)));
		}
		return config;
	}

	public Nullable GetRoleSkillInputConfigById(int roleId)
	{
		return ConfigRoleSkillInputById.GetConfig(roleId, true);
	}

	public int? GetRoleSkillMaxLevelBySkillNodeId(int skillNodeId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		SkillTree value = GetSkillTreeNode(skillNodeId).Value;
		int skillId = value.SkillId;
		if (skillId > 0)
		{
			Nullable skillConfigById = GetSkillConfigById(skillId);
			if (!skillConfigById.HasValue)
			{
				return null;
			}
			Skill valueOrDefault = skillConfigById.GetValueOrDefault();
			return valueOrDefault.MaxSkillLevel;
		}
		return null;
	}

	public RoleSkillFightTrick[]? GetRoleSkillFightTrickList(int roleId)
	{
		IReadOnlyList<RoleSkillFightTrick> configList = ConfigRoleSkillFightTrickByRoleId.GetConfigList(roleId, true);
		if (configList.Count == 0)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)44, "没有找到任意的战斗技巧表数据", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
		}
		return NoLinq.ToArray<RoleSkillFightTrick>((IEnumerable<RoleSkillFightTrick>)configList);
	}

	public static RoleSkillConfig GetOrCreateInstance()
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
		_Instance = new RoleSkillConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoleSkillConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
