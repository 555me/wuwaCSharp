using System;
using System.Collections.Generic;
using Aki.Config;

public class MechaSkillViewData
{
	public bool ifShowLevel = true;

	public bool ifShowToggle = true;

	public int ModelId { get; private set; }

	public int RoleId { get; private set; }

	public int SkillId { get; private set; }

	public int CurLevel { get; private set; }

	public int MaxLevel { get; private set; }

	public int RequiredMechaLevel { get; private set; }

	public bool ConsumeSatisfied { get; private set; }

	public bool UpgradeConditionSatisfied { get; private set; }

	public Nullable SkillConfig { get; private set; }

	public Nullable NextLevelConfig { get; private set; }

	public MechaSkillViewData(int modelId, int skillId)
	{
		SetTarget(modelId, skillId);
	}

	public void SetTarget(int modelId, int skillId)
	{
		bool flag = ModelId != modelId;
		ModelId = modelId;
		SkillId = skillId;
		if (flag || RoleId == 0)
		{
			RoleId = MechaSystemConfig.Instance.GetBindRoleId(MechaSystemModel.Instance.GetMechaData(modelId).GetModelId());
		}
		Refresh();
	}

	public void Refresh()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		CurLevel = 0;
		MaxLevel = 0;
		RequiredMechaLevel = 0;
		NextLevelConfig = null;
		ConsumeSatisfied = false;
		UpgradeConditionSatisfied = false;
		SkillConfig = MechaSystemConfig.Instance.GetMechaSkillConfig(SkillId);
		if (SkillConfig.HasValue)
		{
			CurLevel = MechaSystemModel.Instance.GetMechaSkillLevel(ModelId, SkillId);
			Skill value = SkillConfig.Value;
			MaxLevel = value.MaxSkillLevel;
			ifShowLevel = MaxLevel != 1;
			ifShowToggle = MaxLevel != 1;
			Nullable nextLevelConfig;
			if (!IsMaxLevel())
			{
				MechaSystemConfig instance = MechaSystemConfig.Instance;
				value = SkillConfig.Value;
				nextLevelConfig = instance.GetMechaSkillLevelConfig(value.SkillLevelGroupId, CurLevel + 1);
			}
			else
			{
				nextLevelConfig = null;
			}
			NextLevelConfig = nextLevelConfig;
			ConsumeSatisfied = CheckConsumeSatisfied();
			Nullable nextLevelConfig2 = NextLevelConfig;
			if (nextLevelConfig2.HasValue)
			{
				SkillLevel valueOrDefault = nextLevelConfig2.GetValueOrDefault();
				UpgradeConditionSatisfied = MechaSystemModel.Instance.IsMechaSkillUpgradeConditionSatisfied(ModelId, valueOrDefault, out var requiredLevel);
				RequiredMechaLevel = requiredLevel;
			}
		}
	}

	private bool CheckConsumeSatisfied()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (NextLevelConfig.HasValue)
		{
			return MechaSystemModel.Instance.IsMechaSkillConsumeSatisfied(NextLevelConfig.Value);
		}
		return false;
	}

	public bool IsMaxLevel()
	{
		if (MaxLevel > 0)
		{
			return CurLevel >= MaxLevel;
		}
		return false;
	}

	public bool CanUpgrade()
	{
		if (!IsMaxLevel() && UpgradeConditionSatisfied && ConsumeSatisfied)
		{
			return !RoleController.Instance.CheckCharacterInBattleTagAndShowTips();
		}
		return false;
	}

	public EMechaSkillUpgradeState GetUpgradeState()
	{
		if (MaxLevel <= 1)
		{
			return EMechaSkillUpgradeState.Activated;
		}
		if (IsMaxLevel())
		{
			return EMechaSkillUpgradeState.MaxLevel;
		}
		if (!UpgradeConditionSatisfied)
		{
			return EMechaSkillUpgradeState.Locked;
		}
		if (!ConsumeSatisfied)
		{
			return EMechaSkillUpgradeState.CanUpgradeNotEnough;
		}
		return EMechaSkillUpgradeState.CanUpgradeEnough;
	}

	public string? GetSkillTypeName()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		RoleSkillConfig instance = RoleSkillConfig.Instance;
		Skill value = SkillConfig.Value;
		return instance.GetSkillTypeNameLocalText(value.SkillType);
	}

	public string? GetSkillIcon()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable skillConfig = SkillConfig;
		if (!skillConfig.HasValue)
		{
			return null;
		}
		Skill valueOrDefault = skillConfig.GetValueOrDefault();
		return valueOrDefault.Icon;
	}

	public string? GetSkillDescribe()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable skillConfig = SkillConfig;
		if (!skillConfig.HasValue)
		{
			return null;
		}
		Skill valueOrDefault = skillConfig.GetValueOrDefault();
		return valueOrDefault.SkillDescribe;
	}

	public int GetSkillLevelGroupId()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable skillConfig = SkillConfig;
		if (!skillConfig.HasValue)
		{
			return 0;
		}
		Skill valueOrDefault = skillConfig.GetValueOrDefault();
		return valueOrDefault.SkillLevelGroupId;
	}

	public List<MechaSkillAttributeRowData> GetAttributeRowList(bool showNextLevel)
	{
		List<CommonAttributeData> curLevelAttributeList = GetCurLevelAttributeList();
		Dictionary<string, CommonAttributeData> dictionary = new Dictionary<string, CommonAttributeData>();
		if (showNextLevel)
		{
			foreach (CommonAttributeData nextLevelAttribute in GetNextLevelAttributeList())
			{
				dictionary[nextLevelAttribute.AttrNameText] = nextLevelAttribute;
			}
		}
		List<MechaSkillAttributeRowData> list = new List<MechaSkillAttributeRowData>(curLevelAttributeList.Count);
		foreach (CommonAttributeData item in curLevelAttributeList)
		{
			dictionary.TryGetValue(item.AttrNameText, out var value);
			list.Add(new MechaSkillAttributeRowData
			{
				AttributeNameTextId = item.AttrNameText,
				CurrentValue = item.AttrBaseValue,
				NextValue = value?.AttrBaseValue
			});
		}
		return list;
	}

	public List<CommonAttributeData> GetLevelAttributeList(int level)
	{
		return BuildAttributeList(level);
	}

	public List<CommonAttributeData> GetCurLevelAttributeList()
	{
		return GetLevelAttributeList(CurLevel);
	}

	public List<CommonAttributeData> GetNextLevelAttributeList()
	{
		int level = (IsMaxLevel() ? CurLevel : (CurLevel + 1));
		return GetLevelAttributeList(level);
	}

	private List<CommonAttributeData> BuildAttributeList(int level)
	{
		List<CommonAttributeData> list = new List<CommonAttributeData>();
		int skillLevelGroupId = GetSkillLevelGroupId();
		if (skillLevelGroupId == 0)
		{
			return list;
		}
		List<OneSkillEffect> list2 = RoleModel.Instance.GetRoleSkillEffect(skillLevelGroupId, level)?.EffectDescList;
		if (list2 == null)
		{
			return list;
		}
		for (int i = 0; i < list2.Count; i++)
		{
			OneSkillEffect effect = list2[i];
			string skillAttributeNameByOneSkillEffect = RoleModel.Instance.GetSkillAttributeNameByOneSkillEffect(effect);
			list.Add(new CommonAttributeData
			{
				AttrNameText = skillAttributeNameByOneSkillEffect,
				AttrBaseValue = RoleModel.Instance.GetSkillAttributeDescriptionByOneSkillEffect(effect)
			});
		}
		return list;
	}
}
