using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleDev;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;

public class ForecastRoleDevSkillData : RoleDevSkillViewItemDataBase
{
	private List<ISkillSlotExtendData> SkillSlotsInternal = new List<ISkillSlotExtendData>();

	private List<IRoleDevDetailItemData> DetailItemsInternal = new List<IRoleDevDetailItemData>();

	private List<IRoleDevDetailItemData> PerfectDetailItemsInternal = new List<IRoleDevDetailItemData>();

	private RoleDevViewModel? RoleDevViewModelInternal;

	protected override void InitByRoleType(int roleId, RoleDevViewModel roleDevViewModel)
	{
		RoleDevViewModelInternal = roleDevViewModel;
		InitSkillData(roleId);
	}

	private void InitSkillData(int roleId)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		IRoleDevProsProjectConfig roleDevProsProjectConfig = RoleDevConfig.Instance.GetRoleDevProsProjectConfig(roleId);
		if (roleDevProsProjectConfig == null)
		{
			return;
		}
		List<ISkillSlotExtendData> list = new List<ISkillSlotExtendData>();
		for (int i = 0; i < 5; i++)
		{
			list.Add(new SkillSlotExtendData
			{
				RoleId = roleId,
				SkillNodeId = 0,
				IconId = 0,
				CurrentLevel = 1,
				NormalTargetLevel = 10,
				PerfectTargetLevel = 10,
				SkillType = (ESkillType)(i + 1),
				NodeIndex = i
			});
		}
		List<IRoleDevDetailItemData> list2 = new List<IRoleDevDetailItemData>();
		List<int> skillItemGroup = roleDevProsProjectConfig.SkillItemGroup;
		if (skillItemGroup != null && skillItemGroup.Count > 0)
		{
			foreach (int item3 in skillItemGroup)
			{
				Nullable roleDevProsRoleItemConfig = RoleDevConfig.Instance.GetRoleDevProsRoleItemConfig(item3);
				if (!roleDevProsRoleItemConfig.HasValue)
				{
					continue;
				}
				RoleDevProsRoleItem value = roleDevProsRoleItemConfig.Value;
				if (value.ItemGroupLength <= 0)
				{
					continue;
				}
				List<IItemMaterial> list3 = new List<IItemMaterial>();
				value = roleDevProsRoleItemConfig.Value;
				int itemGroupLength = value.ItemGroupLength;
				for (int j = 0; j < itemGroupLength; j++)
				{
					value = roleDevProsRoleItemConfig.Value;
					Nullable val = value.ItemGroup(j);
					if (val.HasValue)
					{
						IntPair value2 = val.Value;
						int item = value2.Item1;
						value2 = val.Value;
						int item2 = value2.Item2;
						list3.Add(new ItemMaterial
						{
							ItemId = item,
							RequiredCount = item2
						});
					}
				}
				if (list3.Count <= 0)
				{
					continue;
				}
				List<IMaterialGroup> list4 = new List<IMaterialGroup>();
				List<IItemMaterial> list5 = new List<IItemMaterial>();
				foreach (IItemMaterial item4 in list3)
				{
					list5.Add(item4);
				}
				MaterialGroup materialGroup = new MaterialGroup();
				value = roleDevProsRoleItemConfig.Value;
				materialGroup.Type = value.ItemTypeId;
				materialGroup.Materials = list5;
				list4.Add(materialGroup);
				List<IRoleDevDetailItemData> collection = RoleDevUtils.BuildDetailItemData(roleId, list4, ERoleDevMainPage.Skill);
				list2.AddRange(collection);
			}
		}
		SkillSlotsInternal = list;
		DetailItemsInternal = list2;
		PerfectDetailItemsInternal = list2;
	}

	protected override bool GetIsRoleOwned()
	{
		return false;
	}

	protected override bool GetIsPerfectPlan()
	{
		return RoleDevViewModelInternal?.GetRoleSkillPlanState(RoleId) ?? true;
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
		return new List<int> { 10, 10, 10, 10, 10 };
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
		return true;
	}

	protected override List<int> GetPerfectGoalUpgradeLevel()
	{
		return new List<int> { 10, 10, 10, 10, 10 };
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
		return true;
	}

	protected override bool GetShouldForcePerfectPlan()
	{
		return true;
	}

	public override void SwitchPlan()
	{
	}
}
