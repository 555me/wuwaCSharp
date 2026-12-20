using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;

public class ObtainedRoleDevSkillData : RoleDevSkillViewItemDataBase
{
	private List<ISkillSlotExtendData> SkillSlotsInternal = new List<ISkillSlotExtendData>();

	private List<int> AllSkillNodeIdListInternal = new List<int>();

	private List<int> NormalTargetSkillLevelInternal = new List<int>();

	private List<IRoleDevDetailItemData> DetailItemsInternal = new List<IRoleDevDetailItemData>();

	private List<int> PerfectTargetSkillLevelInternal = new List<int>();

	private List<IRoleDevDetailItemData> PerfectDetailItemsInternal = new List<IRoleDevDetailItemData>();

	private RoleDevViewModel? RoleDevViewModelInternal;

	protected override void InitByRoleType(int roleId, RoleDevViewModel roleDevViewModel)
	{
		RoleDevViewModelInternal = roleDevViewModel;
		InitSkillData(roleId);
	}

	private void InitSkillData(int roleId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		Nullable cultivateProject = RoleDevUtils.GetCultivateProject(roleId);
		if (!cultivateProject.HasValue)
		{
			return;
		}
		RoleDevCultivateProject value = cultivateProject.Value;
		List<int> list = new List<int>(value.GetNormalSkillLevelArray());
		value = cultivateProject.Value;
		List<int> list2 = new List<int>(value.GetPrefectSkillLevelArray());
		int[] canLevelUpSkillNodeIndexList = RoleDevConfig.Instance.GetCanLevelUpSkillNodeIndexList();
		if (canLevelUpSkillNodeIndexList.Length != list.Count || canLevelUpSkillNodeIndexList.Length != list2.Count)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)44, "LevelUpSkillNodeIndexList长度与NormalSkillLevel或PrefectSkillLevel长度不一致", default(ReadOnlySpan<(string, object)>));
			return;
		}
		List<int> list3 = new List<int>();
		List<int> list4 = new List<int>();
		List<int> list5 = new List<int>();
		List<int> list6 = new List<int>();
		List<int> list7 = new List<int>();
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		RoleInfo value2;
		SkillTree value3;
		for (int i = 0; i < canLevelUpSkillNodeIndexList.Length; i++)
		{
			int nodeIndex = canLevelUpSkillNodeIndexList[i];
			RoleSkillConfig instance = RoleSkillConfig.Instance;
			value2 = roleConfig.Value;
			Nullable skillTreeNodeByGroupIdAndIndex = instance.GetSkillTreeNodeByGroupIdAndIndex(value2.SkillTreeGroupId, nodeIndex);
			if (skillTreeNodeByGroupIdAndIndex.HasValue)
			{
				value3 = skillTreeNodeByGroupIdAndIndex.Value;
				int id = value3.Id;
				list7.Add(id);
				list6.Add(id);
				list3.Add(RoleModel.Instance.GetRoleSkillTreeNodeLevel(roleId, id));
				list4.Add(list[i]);
				list5.Add(list2[i]);
			}
		}
		value = cultivateProject.Value;
		int[] skillTreeConfigArrayArray = value.GetSkillTreeConfigArrayArray();
		if (skillTreeConfigArrayArray != null && skillTreeConfigArrayArray.Length != 0)
		{
			int[] array = skillTreeConfigArrayArray;
			foreach (int nodeIndex2 in array)
			{
				RoleSkillConfig instance2 = RoleSkillConfig.Instance;
				value2 = roleConfig.Value;
				Nullable skillTreeNodeByGroupIdAndIndex2 = instance2.GetSkillTreeNodeByGroupIdAndIndex(value2.SkillTreeGroupId, nodeIndex2);
				if (skillTreeNodeByGroupIdAndIndex2.HasValue)
				{
					value3 = skillTreeNodeByGroupIdAndIndex2.Value;
					int id2 = value3.Id;
					list6.Add(id2);
					list3.Add(RoleModel.Instance.GetRoleSkillTreeNodeLevel(roleId, id2));
					list4.Add(1);
					list5.Add(1);
				}
			}
		}
		List<ISkillSlotExtendData> list8 = new List<ISkillSlotExtendData>();
		for (int k = 0; k < list7.Count; k++)
		{
			SkillSlotExtendData item = new SkillSlotExtendData
			{
				RoleId = roleId,
				SkillNodeId = list7[k],
				IconId = list7[k],
				CurrentLevel = list3[k],
				NormalTargetLevel = list4[k],
				PerfectTargetLevel = list5[k],
				SkillType = (ESkillType)(k + 1),
				NodeIndex = k
			};
			list8.Add(item);
		}
		List<IRoleDevDetailItemData> detailItemsInternal = CreateSkillDetailItemsData(list6.ToArray(), list3.ToArray(), list4.ToArray(), roleId);
		List<IRoleDevDetailItemData> perfectDetailItemsInternal = CreateSkillDetailItemsData(list6.ToArray(), list3.ToArray(), list5.ToArray(), roleId);
		SkillSlotsInternal = list8;
		NormalTargetSkillLevelInternal = list4;
		PerfectTargetSkillLevelInternal = list5;
		DetailItemsInternal = detailItemsInternal;
		PerfectDetailItemsInternal = perfectDetailItemsInternal;
		AllSkillNodeIdListInternal = list6;
		if (RoleDevViewModelInternal != null && !RoleDevViewModelInternal.CheckRoleIdIsCreated(roleId))
		{
			RoleDevViewModelInternal?.SetRoleSkillPlanState(roleId, IsNormalPlanFinished);
		}
	}

	protected override bool GetIsRoleOwned()
	{
		return true;
	}

	protected override bool GetIsPerfectPlan()
	{
		return RoleDevViewModelInternal?.GetRoleSkillPlanState(RoleId) ?? false;
	}

	protected override bool GetIsNormalPlanFinished()
	{
		return CheckPlanFinished(RoleId, AllSkillNodeIdListInternal, NormalTargetSkillLevelInternal);
	}

	protected override bool GetIsPerfectPlanFinished()
	{
		return CheckPlanFinished(RoleId, AllSkillNodeIdListInternal, PerfectTargetSkillLevelInternal);
	}

	protected override List<ISkillSlotExtendData> GetSkillSlots()
	{
		return SkillSlotsInternal;
	}

	protected override List<int> GetSkillGoalUpgradeLevel()
	{
		return NormalTargetSkillLevelInternal;
	}

	protected override List<IRoleDevDetailItemData> GetNormalDetailItems()
	{
		return DetailItemsInternal;
	}

	protected override bool GetIsNormalAllMaterialEnough()
	{
		return RoleDevUtils.CheckAllItemsUp(DetailItemsInternal);
	}

	protected override bool GetIsUnlockedPerfect()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		int? playerLevel = FunctionModel.Instance.GetPlayerLevel();
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(RoleId);
		int? num;
		if (!roleConfig.HasValue)
		{
			num = null;
		}
		else
		{
			RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
			num = valueOrDefault.MaxLevel;
		}
		int? num2 = num;
		if (PerfectTargetSkillLevelInternal.Count > 0 && playerLevel.HasValue && num2.HasValue)
		{
			return playerLevel.Value >= num2.Value;
		}
		return false;
	}

	protected override List<int> GetPerfectGoalUpgradeLevel()
	{
		return PerfectTargetSkillLevelInternal;
	}

	protected override List<IRoleDevDetailItemData> GetPerfectDetailItems()
	{
		return PerfectDetailItemsInternal;
	}

	protected override bool GetIsPerfectMaterialEnough()
	{
		return RoleDevUtils.CheckAllItemsUp(PerfectDetailItemsInternal);
	}

	protected override bool GetIsBreakthroughLevelLow()
	{
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(RoleId);
		if (roleDataById == null)
		{
			return false;
		}
		int breachLevel = roleDataById.GetLevelData().GetBreachLevel();
		for (int i = 0; i < SkillSlotsInternal.Count; i++)
		{
			if (SkillSlotsInternal[i].CurrentLevel >= NormalTargetSkillLevelInternal[i] && breachLevel < 6)
			{
				return true;
			}
		}
		return false;
	}

	protected override bool GetIsHideMaterialList()
	{
		return false;
	}

	protected override bool GetIsForecast()
	{
		return false;
	}

	protected override bool GetShouldForcePerfectPlan()
	{
		return false;
	}

	public override void SwitchPlan()
	{
		bool isPerfectPlan = !GetIsPerfectPlan();
		RoleDevViewModelInternal?.SetRoleSkillPlanState(RoleId, isPerfectPlan);
		UpdateSkillSlots();
	}

	private void UpdateSkillSlots()
	{
		foreach (ISkillSlotExtendData item in SkillSlotsInternal)
		{
			int normalTargetLevel = NormalTargetSkillLevelInternal[item.NodeIndex];
			int perfectTargetLevel = PerfectTargetSkillLevelInternal[item.NodeIndex];
			item.NormalTargetLevel = normalTargetLevel;
			item.PerfectTargetLevel = perfectTargetLevel;
		}
	}

	private static bool CheckPlanFinished(int roleId, List<int> skillNodeIdList, List<int> targetLevels)
	{
		if (targetLevels.Count == 0 || skillNodeIdList.Count != targetLevels.Count)
		{
			return false;
		}
		for (int i = 0; i < skillNodeIdList.Count; i++)
		{
			if (RoleModel.Instance.GetRoleSkillTreeNodeLevel(roleId, skillNodeIdList[i]) < targetLevels[i])
			{
				return false;
			}
		}
		return true;
	}

	private List<IRoleDevDetailItemData> CreateSkillDetailItemsData(int[] skillNodeIdList, int[] currentLevels, int[] targetLevels, int roleId)
	{
		return RoleDevUtils.CreateSkillDetailItemsData(skillNodeIdList, currentLevels, targetLevels, roleId);
	}
}
