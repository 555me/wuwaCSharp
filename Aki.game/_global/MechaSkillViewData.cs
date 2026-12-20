using System;
using System.Collections.Generic;
using Aki.Config;

public class MechaSkillViewData
{
	private readonly struct MechaSkillAttributeEntry(string nameTextId, SkillAttributeValue? value)
	{
		public readonly string NameTextId = nameTextId;

		public readonly SkillAttributeValue? Value = value;
	}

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

	public IReadOnlyList<int> ConsumeItemIds { get; private set; } = Array.Empty<int>();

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
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		CurLevel = 0;
		MaxLevel = 0;
		RequiredMechaLevel = 0;
		NextLevelConfig = null;
		ConsumeSatisfied = false;
		ConsumeItemIds = Array.Empty<int>();
		UpgradeConditionSatisfied = false;
		SkillConfig = MechaSystemConfig.Instance.GetMechaSkillConfig(SkillId);
		if (SkillConfig.HasValue)
		{
			CurLevel = MechaSystemModel.Instance.GetMechaSkillLevel(ModelId, SkillId);
			Skill value = SkillConfig.Value;
			MaxLevel = value.MaxSkillLevel;
			ifShowLevel = MaxLevel != 1;
			ifShowToggle = MaxLevel != 1;
			bool flag = IsMaxLevel();
			Nullable nextLevelConfig;
			if (!flag)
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
			ConsumeItemIds = BuildConsumeItemIds(flag ? GetCurrentLevelConfig() : NextLevelConfig);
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

	private List<int> BuildConsumeItemIds(Nullable levelConfig)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		if (levelConfig.HasValue)
		{
			SkillLevel valueOrDefault = levelConfig.GetValueOrDefault();
			{
				foreach (DicIntInt item in valueOrDefault.ConsumeIter())
				{
					DicIntInt current = item;
					if (current.Key != 0 && !list.Contains(current.Key))
					{
						list.Add(current.Key);
					}
				}
				return list;
			}
		}
		return list;
	}

	private Nullable GetCurrentLevelConfig()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (CurLevel > 0)
		{
			Nullable skillConfig = SkillConfig;
			if (skillConfig.HasValue)
			{
				Skill valueOrDefault = skillConfig.GetValueOrDefault();
				return MechaSystemConfig.Instance.GetMechaSkillLevelConfig(valueOrDefault.SkillLevelGroupId, CurLevel);
			}
		}
		return null;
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

	public List<MechaSkillAttributeRowData> GetAttributeRowList()
	{
		List<MechaSkillAttributeEntry> list = BuildAttributeEntries(CurLevel);
		Dictionary<string, SkillAttributeValue?> dictionary = new Dictionary<string, SkillAttributeValue?>();
		if (!IsMaxLevel())
		{
			foreach (MechaSkillAttributeEntry item in BuildAttributeEntries(CurLevel + 1))
			{
				dictionary[item.NameTextId] = item.Value;
			}
		}
		List<MechaSkillAttributeRowData> list2 = new List<MechaSkillAttributeRowData>(list.Count);
		foreach (MechaSkillAttributeEntry item2 in list)
		{
			dictionary.TryGetValue(item2.NameTextId, out var value);
			list2.Add(new MechaSkillAttributeRowData
			{
				AttributeNameTextId = item2.NameTextId,
				CurrentValue = item2.Value,
				NextValue = value
			});
		}
		return list2;
	}

	public List<CommonAttributeData> GetLevelAttributeList(int level)
	{
		List<MechaSkillAttributeEntry> list = BuildAttributeEntries(level);
		List<CommonAttributeData> list2 = new List<CommonAttributeData>(list.Count);
		foreach (MechaSkillAttributeEntry item in list)
		{
			list2.Add(new CommonAttributeData
			{
				AttrNameText = item.NameTextId,
				AttrBaseValue = FormatAttributeValue(item.Value)
			});
		}
		return list2;
	}

	private List<MechaSkillAttributeEntry> BuildAttributeEntries(int level)
	{
		List<MechaSkillAttributeEntry> list = new List<MechaSkillAttributeEntry>();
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
		foreach (OneSkillEffect item in list2)
		{
			string skillAttributeNameByOneSkillEffect = RoleModel.Instance.GetSkillAttributeNameByOneSkillEffect(item);
			list.Add(new MechaSkillAttributeEntry(skillAttributeNameByOneSkillEffect, RoleModel.Instance.TryGetSkillAttributeValue(item)));
		}
		return list;
	}

	private string FormatAttributeValue(SkillAttributeValue? value)
	{
		if (value.HasValue)
		{
			SkillAttributeValue valueOrDefault = value.GetValueOrDefault();
			if (string.IsNullOrEmpty(valueOrDefault.TextKey))
			{
				return string.Concat(valueOrDefault.Args);
			}
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(valueOrDefault.TextKey, (string)null);
			if (string.IsNullOrEmpty(localTextNew))
			{
				return string.Empty;
			}
			if (valueOrDefault.Args.Count == 0)
			{
				return localTextNew;
			}
			string[] array = new string[valueOrDefault.Args.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = valueOrDefault.Args[i];
			}
			return StringUtils.Format(localTextNew, array);
		}
		return string.Empty;
	}
}
