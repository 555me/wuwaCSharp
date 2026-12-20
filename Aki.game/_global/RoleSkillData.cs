using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;

public class RoleSkillData(int roleId) : RoleModuleDataBase(roleId)
{
	protected Dictionary<int, int> RoleSkillMap = new Dictionary<int, int>();

	protected Dictionary<int, int> RoleUpgradeSkillMap = new Dictionary<int, int>();

	protected Dictionary<ERoleSkillReferenceType, Dictionary<long, int>> RoleSkillReferenceMap = new Dictionary<ERoleSkillReferenceType, Dictionary<long, int>>();

	protected Dictionary<int, SkillNodeDataInfo> SkillNodeDataMap = new Dictionary<int, SkillNodeDataInfo>();

	private readonly Dictionary<int, Skill> SkillConfigMap = new Dictionary<int, Skill>();

	private readonly List<Skill> SkillConfigList = new List<Skill>();

	public int GetSkillNodeLevel(SkillTree config)
	{
		int result = 0;
		ESkillTreeNodeType nodeType = (ESkillTreeNodeType)config.NodeType;
		if (nodeType == ESkillTreeNodeType.InnerSkill || nodeType == ESkillTreeNodeType.InnerPassiveSkill)
		{
			int skillId = config.SkillId;
			result = GetSkillLevel(skillId);
		}
		else if (IsSkillTreeNodeActive(config.Id))
		{
			result = 1;
		}
		return result;
	}

	public int GetSkillLevel(int skillId)
	{
		if (!RoleSkillMap.ContainsKey(skillId))
		{
			return 0;
		}
		return RoleSkillMap[skillId];
	}

	public void SetSkillLevel(int key, int level)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		RoleSkillMap[key] = level;
		if (level > 0)
		{
			Skill value = RoleSkillConfig.Instance.GetSkillConfigById(key).Value;
			int upgradeSkillId = value.UpgradeSkillId;
			if (upgradeSkillId > 0)
			{
				RoleUpgradeSkillMap[upgradeSkillId] = key;
			}
		}
	}

	public int[] GetAllSkillLevel()
	{
		int[] array = new int[RoleSkillMap.Values.Count];
		RoleSkillMap.Values.CopyTo(array, 0);
		return array;
	}

	public Skill[] GetSkillList()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (SkillConfigList.Count > 0)
		{
			return SkillConfigList.ToArray();
		}
		RoleInfo roleConfig = GetRoleConfig();
		int skillId = roleConfig.SkillId;
		List<Skill> list = ConfigCommon.ToList<Skill>(RoleSkillConfig.Instance.GetSkillList(skillId));
		list.Sort((Skill aSkill, Skill bSkill) => aSkill.SortIndex - bSkill.SortIndex);
		InitSkillConfigCache(list);
		return list.ToArray();
	}

	private void InitSkillConfigCache(IReadOnlyList<Skill> skillConfigs)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		int count = skillConfigs.Count;
		for (int i = 0; i < count; i++)
		{
			Skill val = skillConfigs[i];
			SkillConfigList.Add(val);
			SkillConfigMap[val.Id] = val;
		}
	}

	public Nullable GetSkillConfigFromCache(int id)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (SkillConfigMap.Count == 0)
		{
			GetSkillList();
		}
		if (!SkillConfigMap.ContainsKey(id))
		{
			return null;
		}
		return SkillConfigMap[id];
	}

	public bool IsHasSkill(int id)
	{
		return RoleSkillMap.ContainsKey(id);
	}

	protected IList<long> GetReferenceList(int skillId, ERoleSkillReferenceType type)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		Nullable skillConfigById = RoleSkillConfig.Instance.GetSkillConfigById(skillId);
		Skill value;
		switch (type)
		{
		case ERoleSkillReferenceType.SkillInfo:
		{
			IList<long> list = new List<long>();
			value = skillConfigById.Value;
			{
				foreach (int item in value.SkillInfoListIter())
				{
					list.Add(item);
				}
				return list;
			}
		}
		case ERoleSkillReferenceType.Buff:
			value = skillConfigById.Value;
			return value.GetBuffListArray();
		case ERoleSkillReferenceType.Damage:
			value = skillConfigById.Value;
			return value.GetDamageListArray();
		default:
			return new List<long>();
		}
	}

	protected int GetDefaultSkillLevel(ERoleSkillReferenceType type)
	{
		return type switch
		{
			ERoleSkillReferenceType.SkillInfo => 1, 
			ERoleSkillReferenceType.Buff => -1, 
			ERoleSkillReferenceType.Damage => -1, 
			_ => -1, 
		};
	}

	public void SetSkillReferenceMapBySkillId(int skillId)
	{
		ERoleSkillReferenceType[] values = Enum.GetValues<ERoleSkillReferenceType>();
		foreach (ERoleSkillReferenceType eRoleSkillReferenceType in values)
		{
			if (!RoleSkillReferenceMap.ContainsKey(eRoleSkillReferenceType))
			{
				RoleSkillReferenceMap[eRoleSkillReferenceType] = new Dictionary<long, int>();
			}
			Dictionary<long, int> dictionary = RoleSkillReferenceMap[eRoleSkillReferenceType];
			foreach (long reference in GetReferenceList(skillId, eRoleSkillReferenceType))
			{
				if (!dictionary.ContainsKey(reference))
				{
					dictionary[reference] = skillId;
				}
				else if (dictionary[reference] != skillId)
				{
					Log.Instance.Error((ELogModule)65, (ELogAuthor)44, "技能表里的这个ID不能对应多个技能", new ReadOnlySpan<(string, object)>(("ID", (object)reference)));
				}
			}
		}
	}

	public int GetReferencedSkillLevel(long id, ERoleSkillReferenceType type, Entity? entity = null)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (RoleSkillReferenceMap.ContainsKey(type) && RoleSkillReferenceMap[type].ContainsKey(id))
		{
			int num = RoleSkillReferenceMap[type][id];
			int skillLevel = GetSkillLevel(num);
			Nullable skillConfigFromCache = GetSkillConfigFromCache(num);
			if (entity != null && skillConfigFromCache.HasValue)
			{
				return AddSkillLevelEffect.ApplyEffects(entity, skillConfigFromCache.Value, skillLevel);
			}
			return skillLevel;
		}
		return GetDefaultSkillLevel(type);
	}

	public void SetSkillNodeStateData(Dictionary<int, SkillNodeDataInfo> skillNodeState)
	{
		SkillNodeDataMap = skillNodeState;
		EventSystem.Instance.Emit(EEventName.SkillTreeRefresh);
	}

	public Dictionary<int, SkillNodeDataInfo> GetSkillNodeStateData()
	{
		return SkillNodeDataMap;
	}

	public ESkillTreeNodeState GetSkillTreeNodeState(SkillTree skillTree, int roleId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (skillTree.SkillId > 0 && skillTree.NodeType != 3)
		{
			return GetSkillTreeSkillNodeState(skillTree, roleId);
		}
		return GetSkillTreeAttributeNodeState(skillTree, roleId);
	}

	public ESkillTreeNodeState GetSkillTreeSkillNodeState(SkillTree skillTree, int roleId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		int skillId = skillTree.SkillId;
		Skill value = RoleSkillConfig.Instance.GetSkillConfigById(skillId).Value;
		int skillLevel = GetSkillLevel(skillId);
		int maxSkillLevel = value.MaxSkillLevel;
		if (skillLevel == maxSkillLevel)
		{
			return ESkillTreeNodeState.Active;
		}
		if (GetSkillTreeUnsatisfiedCondition(skillTree).HasValue)
		{
			return ESkillTreeNodeState.Lock;
		}
		int roleSkillTreeNodeUnlockConditionId = GetRoleSkillTreeNodeUnlockConditionId(skillTree);
		if (!LevelGeneralController.Instance.CheckCondition(roleSkillTreeNodeUnlockConditionId.ToString(), null, true, roleId))
		{
			return ESkillTreeNodeState.Lock;
		}
		return ESkillTreeNodeState.Inactive;
	}

	public ESkillTreeNodeState GetSkillTreeAttributeNodeState(SkillTree skillTree, int roleId)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (IsSkillTreeNodeActive(skillTree.Id))
		{
			return ESkillTreeNodeState.Active;
		}
		if (GetSkillTreeUnsatisfiedCondition(skillTree).HasValue)
		{
			return ESkillTreeNodeState.Lock;
		}
		int roleSkillTreeNodeUnlockConditionId = GetRoleSkillTreeNodeUnlockConditionId(skillTree);
		if (roleSkillTreeNodeUnlockConditionId > 0 && !LevelGeneralController.Instance.CheckCondition(roleSkillTreeNodeUnlockConditionId.ToString(), null, true, roleId))
		{
			return ESkillTreeNodeState.Lock;
		}
		return ESkillTreeNodeState.Inactive;
	}

	public string? GetUnlockConditionTextId(SkillTree skillTree)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable skillTreeUnsatisfiedCondition = GetSkillTreeUnsatisfiedCondition(skillTree);
		if (skillTreeUnsatisfiedCondition.HasValue)
		{
			SkillCondition value = skillTreeUnsatisfiedCondition.Value;
			return value.Description;
		}
		int roleSkillTreeNodeUnlockConditionId = GetRoleSkillTreeNodeUnlockConditionId(skillTree);
		if (roleSkillTreeNodeUnlockConditionId > 0)
		{
			return LevelGeneralCommons.GetConditionGroupHintText(roleSkillTreeNodeUnlockConditionId);
		}
		return null;
	}

	public int GetRoleSkillTreeNodeUnlockConditionId(SkillTree skillTree)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		int skillId = skillTree.SkillId;
		if (skillId > 0)
		{
			Nullable skillConfigById = RoleSkillConfig.Instance.GetSkillConfigById(skillId);
			int skillLevel = GetSkillLevel(skillId);
			RoleSkillConfig instance = RoleSkillConfig.Instance;
			Skill value = skillConfigById.Value;
			SkillLevel value2 = instance.GetSkillLevelConfigByGroupIdAndLevel(value.SkillLevelGroupId, skillLevel + 1).Value;
			return value2.Condition;
		}
		return skillTree.UnLockCondition;
	}

	public bool IsSkillTreeNodeActive(int id)
	{
		return GetSkillNodeStateData().GetValueOrDefault(id)?.IsActive ?? false;
	}

	public Nullable GetSkillTreeUnsatisfiedCondition(SkillTree skillTree)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		foreach (int item in skillTree.ConditionIter())
		{
			Nullable skillConditionById = RoleSkillConfig.Instance.GetSkillConditionById(item);
			int nodeGroup = skillTree.NodeGroup;
			if (!skillConditionById.HasValue)
			{
				continue;
			}
			SkillCondition value = skillConditionById.Value;
			if (value.ConditionType == 1)
			{
				value = skillConditionById.Value;
				foreach (DicIntInt item2 in value.ConditionParamIter())
				{
					DicIntInt current2 = item2;
					int key = current2.Key;
					int value2 = current2.Value;
					if (GetSkillNodeLevel(RoleSkillConfig.Instance.GetSkillTreeNodeByGroupIdAndIndex(nodeGroup, key).Value) < value2)
					{
						return skillConditionById;
					}
				}
				continue;
			}
			value = skillConditionById.Value;
			if (value.ConditionType != 2)
			{
				continue;
			}
			int parentNodesLength = skillTree.ParentNodesLength;
			for (int i = 0; i < parentNodesLength; i++)
			{
				int nodeIndex = skillTree.ParentNodes()[i];
				if (GetSkillNodeLevel(RoleSkillConfig.Instance.GetSkillTreeNodeByGroupIdAndIndex(nodeGroup, nodeIndex).Value) == 0)
				{
					return skillConditionById;
				}
			}
		}
		return null;
	}

	public bool IsSkillTreeNodeConsumeSatisfied(int nodeId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		int skillNodeLevel = GetSkillNodeLevel(RoleSkillConfig.Instance.GetSkillTreeNode(nodeId).Value);
		IEnumerable<Nullable> roleSkillTreeConsume = RoleSkillConfig.Instance.GetRoleSkillTreeConsume(nodeId, skillNodeLevel + 1);
		if (roleSkillTreeConsume != null)
		{
			foreach (Nullable item in roleSkillTreeConsume)
			{
				DicIntInt value = item.Value;
				int key = value.Key;
				value = item.Value;
				int value2 = value.Value;
				if (InventoryModel.Instance.GetItemCountByConfigId(key) < value2)
				{
					return false;
				}
			}
		}
		return true;
	}

	public int GetSkillIdAfterUpgrade(int skillIdBeforeUpgrade)
	{
		if (!RoleUpgradeSkillMap.ContainsKey(skillIdBeforeUpgrade))
		{
			return 0;
		}
		return RoleUpgradeSkillMap[skillIdBeforeUpgrade];
	}

	public bool HasAnySkillUpgrade()
	{
		return RoleUpgradeSkillMap.Count > 0;
	}

	public ESkillShowTagType GetSkillShowTagType(int skillId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable skillConfigById = RoleSkillConfig.Instance.GetSkillConfigById(skillId);
		if (skillConfigById.HasValue)
		{
			Skill value = skillConfigById.Value;
			return (ESkillShowTagType)value.SkillShowTagType;
		}
		return ESkillShowTagType.None;
	}
}
