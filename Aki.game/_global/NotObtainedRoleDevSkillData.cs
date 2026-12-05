using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;

public class NotObtainedRoleDevSkillData : RoleDevSkillViewItemDataBase
{
	private List<ISkillSlotExtendData> SkillSlotsInternal = new List<ISkillSlotExtendData>();

	private List<int> SkillGoalUpgradeLevelInternal = new List<int>();

	private List<IRoleDevDetailItemData> DetailItemsInternal = new List<IRoleDevDetailItemData>();

	private List<int> PerfectGoalUpgradeLevelInternal = new List<int>();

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
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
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
			Log.Instance.Error((ELogModule)63, (ELogAuthor)44, "LevelUpSkillNodeIndexList长度与NormalSkillLevel或PrefectSkillLevel长度不一致", default(ReadOnlySpan<(string, object)>));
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
				list3.Add(1);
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
					list3.Add(0);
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
		SkillGoalUpgradeLevelInternal = list4;
		PerfectGoalUpgradeLevelInternal = list5;
		DetailItemsInternal = detailItemsInternal;
		PerfectDetailItemsInternal = perfectDetailItemsInternal;
	}

	protected override bool GetIsRoleOwned()
	{
		return false;
	}

	protected override bool GetIsPerfectPlan()
	{
		return RoleDevViewModelInternal?.GetRoleSkillPlanState(RoleId) ?? false;
	}

	protected override bool GetIsNormalPlanFinished()
	{
		return false;
	}

	protected override bool GetIsPerfectPlanFinished()
	{
		return false;
	}

	protected override List<ISkillSlotExtendData> GetSkillSlots()
	{
		return SkillSlotsInternal;
	}

	protected override List<int> GetSkillGoalUpgradeLevel()
	{
		return SkillGoalUpgradeLevelInternal;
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
		return PerfectGoalUpgradeLevelInternal.Count > 0;
	}

	protected override List<int> GetPerfectGoalUpgradeLevel()
	{
		return PerfectGoalUpgradeLevelInternal;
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
			int normalTargetLevel = SkillGoalUpgradeLevelInternal[item.NodeIndex];
			int perfectTargetLevel = PerfectGoalUpgradeLevelInternal[item.NodeIndex];
			item.NormalTargetLevel = normalTargetLevel;
			item.PerfectTargetLevel = perfectTargetLevel;
		}
	}

	private List<IRoleDevDetailItemData> CreateSkillDetailItemsData(int[] skillNodeIdList, int[] currentLevels, int[] targetLevels, int roleId)
	{
		return RoleDevUtils.CreateSkillDetailItemsData(skillNodeIdList, currentLevels, targetLevels, roleId);
	}
}
