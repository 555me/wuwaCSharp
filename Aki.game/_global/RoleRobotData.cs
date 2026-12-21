using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using UnrealEngine;

public class RoleRobotData : RoleDataBase
{
	private WeaponTrialData? WeaponTrialData;

	public RoleRobotData(int id)
		: base(id)
	{
		SetDefaultData();
	}

	protected void SetDefaultData()
	{
		SetLevelData();
		SetSkillData();
		SetResonanceData();
		SetWeaponData();
		SetPhantomData();
		SetSkinData();
	}

	private void SetLevelData()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		Nullable trialRoleConfig = RoleConfig.Instance.GetTrialRoleConfig(Id);
		if (!trialRoleConfig.HasValue)
		{
			return;
		}
		RoleLevelData levelData = GetLevelData();
		TrialRoleInfo value = trialRoleConfig.Value;
		levelData.SetLevel(value.Level);
		RoleInfo roleConfig = GetRoleConfig();
		IReadOnlyList<RoleBreach> roleBreachList = RoleConfig.Instance.GetRoleBreachList(roleConfig.BreachId);
		if (roleBreachList == null)
		{
			return;
		}
		foreach (RoleBreach item in roleBreachList)
		{
			RoleBreach current = item;
			value = trialRoleConfig.Value;
			if (value.Level <= current.MaxLevel)
			{
				levelData.SetBreachLevel(current.BreachLevel);
				break;
			}
		}
	}

	private void SetSkillData()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		Nullable trialRoleConfig = RoleConfig.Instance.GetTrialRoleConfig(Id);
		if (!trialRoleConfig.HasValue)
		{
			return;
		}
		RoleSkillData skillData = GetSkillData();
		RoleInfo roleConfig = GetRoleConfig();
		int skillId = roleConfig.SkillId;
		int roleId = GetRoleId();
		bool flag = RoleModel.Instance.ClientCheckRoleIsUpgradeLightMainRole(roleId);
		Skill[] skillList = skillData.GetSkillList();
		TrialRoleInfo value;
		for (int i = 0; i < skillList.Length; i++)
		{
			Skill val = skillList[i];
			int trialSkillLevel = GetTrialSkillLevel(val.Id);
			value = trialRoleConfig.Value;
			int num;
			if (trialSkillLevel >= value.UnlockSkillLevel)
			{
				value = trialRoleConfig.Value;
				num = value.UnlockSkillLevel;
			}
			else
			{
				num = trialSkillLevel;
			}
			int level = num;
			Nullable skillTreeNodeByGroupIdAndSkillId = RoleSkillConfig.Instance.GetSkillTreeNodeByGroupIdAndSkillId(skillId, val.Id);
			if (!skillTreeNodeByGroupIdAndSkillId.HasValue && !flag)
			{
				continue;
			}
			if (skillTreeNodeByGroupIdAndSkillId.HasValue)
			{
				SkillTree value2 = skillTreeNodeByGroupIdAndSkillId.Value;
				if (value2.NodeType == 3)
				{
					skillData.SetSkillLevel(val.Id, 0);
					goto IL_00f7;
				}
			}
			skillData.SetSkillLevel(val.Id, level);
			goto IL_00f7;
			IL_00f7:
			skillData.SetSkillReferenceMapBySkillId(val.Id);
		}
		new List<SkillNodeDataInfo>();
		Dictionary<int, SkillNodeDataInfo> dictionary = new Dictionary<int, SkillNodeDataInfo>();
		if (roleConfig.RoleType == 7 || ListExtensions.IndexOf<int>((IReadOnlyList<int>)roleConfig.GetRoleSubTypeArray(), 7) >= 0)
		{
			skillData.SetSkillNodeStateData(dictionary);
			return;
		}
		value = trialRoleConfig.Value;
		int[] array = value.UnlockSkillNodeList();
		foreach (int nodeIndex in array)
		{
			AddSkillNodeData(skillId, nodeIndex, dictionary);
		}
		AddSkillNodeData(skillId, 8, dictionary);
		AddSkillNodeData(skillId, 17, dictionary);
		skillData.SetSkillNodeStateData(dictionary);
	}

	private void AddSkillNodeData(int skillGroupId, int nodeIndex, Dictionary<int, SkillNodeDataInfo> skillNodeDataMap)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		Nullable skillTreeNodeByGroupIdAndIndex = RoleSkillConfig.Instance.GetSkillTreeNodeByGroupIdAndIndex(skillGroupId, nodeIndex);
		int? num;
		SkillTree val;
		if (!skillTreeNodeByGroupIdAndIndex.HasValue)
		{
			num = null;
		}
		else
		{
			val = skillTreeNodeByGroupIdAndIndex.GetValueOrDefault();
			num = val.NodeType;
		}
		int? num2 = num;
		if (num2 == 4 || num2 == 3)
		{
			val = skillTreeNodeByGroupIdAndIndex.Value;
			int id = val.Id;
			val = skillTreeNodeByGroupIdAndIndex.Value;
			SkillNodeDataInfo value = new SkillNodeDataInfo(id, isActive: true, val.SkillId);
			skillNodeDataMap[id] = value;
		}
	}

	private int GetTrialSkillLevel(int skillId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SkillLevel> skillLevelConfigList = RoleSkillConfig.Instance.GetSkillLevelConfigList(skillId);
		if (skillLevelConfigList == null || skillLevelConfigList.Count == 0)
		{
			return 0;
		}
		SkillLevel val = skillLevelConfigList[0];
		for (int i = 1; i < skillLevelConfigList.Count; i++)
		{
			SkillLevel val2 = skillLevelConfigList[i];
			if (val2.Id >= val.Id)
			{
				val = skillLevelConfigList[i];
			}
		}
		return val.SkillId;
	}

	private void SetResonanceData()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable trialRoleConfig = RoleConfig.Instance.GetTrialRoleConfig(Id);
		if (trialRoleConfig.HasValue)
		{
			RoleResonanceData resonanceData = GetResonanceData();
			TrialRoleInfo value = trialRoleConfig.Value;
			resonanceData.SetResonantChainGroupIndex(value.ResonanceLevel);
		}
	}

	private void SetWeaponData()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Nullable trialRoleConfig = RoleConfig.Instance.GetTrialRoleConfig(Id);
		if (trialRoleConfig.HasValue)
		{
			WeaponTrialData = new WeaponTrialData();
			WeaponTrialData? weaponTrialData = WeaponTrialData;
			TrialRoleInfo value = trialRoleConfig.Value;
			weaponTrialData.SetTrialId(value.TrailWeapon);
			WeaponTrialData.SetRoleId(Id);
		}
	}

	private void SetPhantomData()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		RolePhantomData phantomData = GetPhantomData();
		phantomData.SetIsTrial(isTrial: true);
		Nullable trialRoleConfig = RoleConfig.Instance.GetTrialRoleConfig(Id);
		if (!trialRoleConfig.HasValue)
		{
			return;
		}
		int i = 0;
		TrialRoleInfo value = trialRoleConfig.Value;
		for (int num = value.PhantomEquipList().Length; i < num; i++)
		{
			value = trialRoleConfig.Value;
			IntPair val = value.PhantomEquipList()[i];
			Nullable trialPhantomPropConfig = PhantomBattleConfig.Instance.GetTrialPhantomPropConfig(val.Item2);
			if (trialPhantomPropConfig.HasValue)
			{
				PhantomTrialBattleData phantomTrialBattleData = new PhantomTrialBattleData();
				phantomTrialBattleData.SetIncId(PhantomDataBase.GenerateLocalUniqueId(GetRoleId(), i));
				phantomTrialBattleData.SetConfigId(val.Item1);
				TrailPhantomProp value2 = trialPhantomPropConfig.Value;
				phantomTrialBattleData.SetPhantomLevel(value2.Level);
				phantomTrialBattleData.SetSlotIndex(i);
				value2 = trialPhantomPropConfig.Value;
				phantomTrialBattleData.SetFetterGroupId(value2.FetterGroupId);
				value2 = trialPhantomPropConfig.Value;
				int[] array = value2.MainProps();
				foreach (int id in array)
				{
					ConfigPropValue trailPhantomPropItemById = PhantomBattleConfig.Instance.GetTrailPhantomPropItemById(id);
					PhantomBattleConfig instance = PhantomBattleConfig.Instance;
					value2 = trialPhantomPropConfig.Value;
					int mainPropGrowth = value2.MainPropGrowth;
					value2 = trialPhantomPropConfig.Value;
					int phantomGrowthValueByGrowthIdAndLevel = instance.GetPhantomGrowthValueByGrowthIdAndLevel(mainPropGrowth, value2.Level);
					double attributeValue = TipsDataTool.GetAttributeValue(trailPhantomPropItemById.Value, phantomGrowthValueByGrowthIdAndLevel, isRatio: false);
					phantomTrialBattleData.SetMainPropValue(trailPhantomPropItemById.Id, attributeValue, trailPhantomPropItemById.IsRatio);
				}
				value2 = trialPhantomPropConfig.Value;
				array = value2.SubPropList();
				foreach (int id2 in array)
				{
					ConfigPropValue trailPhantomPropItemById2 = PhantomBattleConfig.Instance.GetTrailPhantomPropItemById(id2);
					phantomTrialBattleData.SetSubPropValue(trailPhantomPropItemById2.Id, trailPhantomPropItemById2.Value, trailPhantomPropItemById2.IsRatio);
				}
				phantomData.SetDataMap(i, phantomTrialBattleData);
				PhantomBattleModel.Instance.SetRobotPhantomData(phantomTrialBattleData.GetIncrId(), phantomTrialBattleData);
			}
		}
	}

	private void SetSkinData()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Nullable trialRoleConfig = RoleConfig.Instance.GetTrialRoleConfig(Id);
		if (trialRoleConfig.HasValue)
		{
			TrialRoleInfo value = trialRoleConfig.Value;
			if (value.RoleSkin > 0)
			{
				value = trialRoleConfig.Value;
				SetRoleSkinId(value.RoleSkin);
			}
		}
	}

	public override int GetRoleId()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable trialRoleConfig = RoleConfig.Instance.GetTrialRoleConfig(Id);
		if (!trialRoleConfig.HasValue)
		{
			return 0;
		}
		TrialRoleInfo value = trialRoleConfig.Value;
		return value.ParentId;
	}

	public override bool IsTrialRole()
	{
		return true;
	}

	public override string GetName(int? playerId = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		RoleConfig instance = RoleConfig.Instance;
		RoleInfo roleConfig = GetRoleConfig();
		return instance.GetRoleName(roleConfig.Name);
	}

	public void SetName(string name)
	{
		Name = name;
	}

	public override bool CanChangeName()
	{
		return false;
	}

	public WeaponTrialData? GetWeaponData()
	{
		return WeaponTrialData;
	}

	public override bool IsOnlineRole()
	{
		return false;
	}

	public override int GetRoleCreateTime()
	{
		return 0;
	}

	public override bool GetIsNew()
	{
		return false;
	}

	public virtual bool CanEditInFormation()
	{
		return false;
	}

	public virtual bool IsVisibleInFormation()
	{
		return false;
	}

	public int GetTrialRoleId()
	{
		return Id;
	}
}
