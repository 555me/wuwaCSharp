using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;

public class RoleDevelopProjectProspectData : RoleDevelopProjectBaseData
{
	public RoleDevelopProjectProspectData(int id, RoleDevelopRoleBaseData developRoleData)
		: base(id, developRoleData)
	{
	}

	public override ERoleDevelopRoleType GetRoleType()
	{
		return ERoleDevelopRoleType.Prospect;
	}

	public IRoleDevProsProjectConfig GetProsProjectConfig()
	{
		return RoleDevConfig.Instance.GetRoleDevProsProjectConfig(Id);
	}

	public override int GetRoleTargetLevel()
	{
		return GetProsProjectConfig().RoleGoalLevel;
	}

	public override int GetRoleUpgradeExp()
	{
		return GetProsProjectConfig().RoleExperience;
	}

	public override List<RoleDevelopNeedItem> GetRoleUpgradeNeedItems()
	{
		List<RoleDevelopNeedItem> list = new List<RoleDevelopNeedItem>();
		foreach (ISelectedData sortedRoleExpItem in GetSortedRoleExpItemList())
		{
			list.Add(new RoleDevelopNeedItem
			{
				ItemId = sortedRoleExpItem.ItemId,
				Count = sortedRoleExpItem.Count
			});
		}
		return RoleDevelopUtil.CalcUpgradeNeedItems(GetRoleUpgradeExp(), list, (int itemId) => RoleModel.Instance.GetRoleExpItemExp(itemId) ?? 0);
	}

	public override List<RoleDevelopNeedItem> GetRoleBreachNeedItems()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		List<RoleDevelopNeedItem> list = new List<RoleDevelopNeedItem>();
		foreach (int item3 in GetProsProjectConfig().RoleItemGroup)
		{
			Nullable roleDevProsRoleItemConfig = RoleDevConfig.Instance.GetRoleDevProsRoleItemConfig(item3);
			RoleDevProsRoleItem value = roleDevProsRoleItemConfig.Value;
			EItemMaterialType itemTypeId = (EItemMaterialType)value.ItemTypeId;
			value = roleDevProsRoleItemConfig.Value;
			foreach (IntPair item4 in value.ItemGroupIter())
			{
				IntPair current2 = item4;
				int item = current2.Item1;
				int item2 = current2.Item2;
				list.Add(new RoleDevelopNeedItem
				{
					ItemId = item,
					Count = item2,
					Type = itemTypeId
				});
			}
		}
		return list;
	}

	public override List<RoleDevelopNeedItem> GetRoleDevelopNeedItems()
	{
		Dictionary<int, RoleDevelopNeedItem> dictionary = new Dictionary<int, RoleDevelopNeedItem>();
		List<RoleDevelopNeedItem> roleUpgradeNeedItems = GetRoleUpgradeNeedItems();
		List<RoleDevelopNeedItem> roleBreachNeedItems = GetRoleBreachNeedItems();
		foreach (RoleDevelopNeedItem item in roleUpgradeNeedItems)
		{
			if (dictionary.TryGetValue(item.ItemId, out var value))
			{
				value.Count += item.Count;
				continue;
			}
			dictionary[item.ItemId] = new RoleDevelopNeedItem
			{
				ItemId = item.ItemId,
				Count = item.Count,
				Type = item.Type
			};
		}
		foreach (RoleDevelopNeedItem item2 in roleBreachNeedItems)
		{
			if (dictionary.TryGetValue(item2.ItemId, out var value2))
			{
				value2.Count += item2.Count;
				continue;
			}
			dictionary[item2.ItemId] = new RoleDevelopNeedItem
			{
				ItemId = item2.ItemId,
				Count = item2.Count,
				Type = item2.Type
			};
		}
		return new List<RoleDevelopNeedItem>(dictionary.Values);
	}

	public override List<RoleDevelopProjectMaterialItemData> GetRoleDevelopProjectViewItems()
	{
		List<RoleDevelopProjectMaterialItemData> list = new List<RoleDevelopProjectMaterialItemData>();
		List<RoleDevelopNeedItem> list2 = new List<RoleDevelopNeedItem>();
		list2.AddRange(GetRoleUpgradeNeedItems());
		list2.AddRange(GetRoleBreachNeedItems());
		foreach (RoleDevelopItemGroup item in RoleDevelopUtil.BuildGroupItemDataByNeedItems(list2))
		{
			list.Add(new RoleDevelopProjectMaterialItemData
			{
				GroupItem = item,
				JumpCallback = HandleItemJumpCallback
			});
		}
		return list;
	}

	public override int GetWeaponType()
	{
		return GetProsProjectConfig().WeaponType;
	}

	public override int GetWeaponTargetLevel()
	{
		return GetProsProjectConfig().WeaponGoalLevel;
	}

	public override int GetWeaponUpgradeExp()
	{
		return GetProsProjectConfig().WeaponExperience;
	}

	public override List<RoleDevelopNeedItem> GetWeaponUpgradeNeedItems()
	{
		List<RoleDevelopNeedItem> list = new List<RoleDevelopNeedItem>();
		foreach (ISelectedData sortedWeaponExpItem in GetSortedWeaponExpItemList())
		{
			list.Add(new RoleDevelopNeedItem
			{
				ItemId = sortedWeaponExpItem.ItemId,
				Count = sortedWeaponExpItem.Count
			});
		}
		return RoleDevelopUtil.CalcUpgradeNeedItems(GetWeaponUpgradeExp(), list, (int itemId) => WeaponModel.Instance.GetWeaponItemExp(0, itemId));
	}

	public override List<RoleDevelopNeedItem> GetWeaponBreachNeedItems()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		IRoleDevProsProjectConfig prosProjectConfig = GetProsProjectConfig();
		List<RoleDevelopNeedItem> list = new List<RoleDevelopNeedItem>();
		foreach (int item3 in prosProjectConfig.WeaponBreachItemGroup)
		{
			Nullable roleDevProsRoleItemConfig = RoleDevConfig.Instance.GetRoleDevProsRoleItemConfig(item3);
			if (!roleDevProsRoleItemConfig.HasValue)
			{
				continue;
			}
			RoleDevProsRoleItem value = roleDevProsRoleItemConfig.Value;
			EItemMaterialType itemTypeId = (EItemMaterialType)value.ItemTypeId;
			value = roleDevProsRoleItemConfig.Value;
			foreach (IntPair item4 in value.ItemGroupIter())
			{
				IntPair current2 = item4;
				int item = current2.Item1;
				int item2 = current2.Item2;
				list.Add(new RoleDevelopNeedItem
				{
					ItemId = item,
					Count = item2,
					Type = itemTypeId
				});
			}
		}
		return list;
	}

	public override List<RoleDevelopProjectMaterialItemData> GetWeaponDevelopProjectViewItems()
	{
		List<RoleDevelopProjectMaterialItemData> list = new List<RoleDevelopProjectMaterialItemData>();
		List<RoleDevelopNeedItem> list2 = new List<RoleDevelopNeedItem>();
		list2.AddRange(GetWeaponUpgradeNeedItems());
		list2.AddRange(GetWeaponBreachNeedItems());
		foreach (RoleDevelopItemGroup item in RoleDevelopUtil.BuildGroupItemDataByNeedItems(list2))
		{
			list.Add(new RoleDevelopProjectMaterialItemData
			{
				GroupItem = item,
				JumpCallback = HandleItemJumpCallback
			});
		}
		return list;
	}

	public override List<RoleDevelopSkillData> GetSkillDevelopData()
	{
		int[] canLevelUpSkillNodeIndexList = RoleDevConfig.Instance.GetCanLevelUpSkillNodeIndexList();
		List<RoleDevelopSkillData> list = new List<RoleDevelopSkillData>();
		for (int i = 0; i < canLevelUpSkillNodeIndexList.Length; i++)
		{
			RoleDevelopSkillData item = new RoleDevelopSkillData
			{
				RoleId = Id,
				SkillNodeId = 0,
				CurrentLevel = 1,
				TargetLevel = 10,
				Index = i
			};
			list.Add(item);
		}
		return list;
	}

	public override bool IsSkillPlanFinished()
	{
		return false;
	}

	public override List<RoleDevelopNeedItem> GetSkillPlanNeedItems()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		IRoleDevProsProjectConfig prosProjectConfig = GetProsProjectConfig();
		List<RoleDevelopNeedItem> list = new List<RoleDevelopNeedItem>();
		foreach (int item3 in prosProjectConfig.SkillItemGroup)
		{
			Nullable roleDevProsRoleItemConfig = RoleDevConfig.Instance.GetRoleDevProsRoleItemConfig(item3);
			if (!roleDevProsRoleItemConfig.HasValue)
			{
				continue;
			}
			RoleDevProsRoleItem value = roleDevProsRoleItemConfig.Value;
			EItemMaterialType itemTypeId = (EItemMaterialType)value.ItemTypeId;
			value = roleDevProsRoleItemConfig.Value;
			foreach (IntPair item4 in value.ItemGroupIter())
			{
				IntPair current2 = item4;
				int item = current2.Item1;
				int item2 = current2.Item2;
				list.Add(new RoleDevelopNeedItem
				{
					ItemId = item,
					Count = item2,
					Type = itemTypeId
				});
			}
		}
		return list;
	}

	public override List<RoleDevelopProjectMaterialItemData> GetSkillDevelopProjectViewItems()
	{
		List<RoleDevelopProjectMaterialItemData> list = new List<RoleDevelopProjectMaterialItemData>();
		foreach (RoleDevelopItemGroup item in RoleDevelopUtil.BuildGroupItemDataByNeedItems(GetSkillPlanNeedItems()))
		{
			list.Add(new RoleDevelopProjectMaterialItemData
			{
				GroupItem = item,
				JumpCallback = HandleItemJumpCallback
			});
		}
		return list;
	}

	public override bool IsShowUpgradeHint(ERoleDevelopCategoryType categoryType)
	{
		return false;
	}

	public override bool IsShowFinishHint(ERoleDevelopCategoryType categoryType)
	{
		return false;
	}

	public override bool IsShowCanImproveHint(ERoleDevelopCategoryType categoryType)
	{
		return false;
	}

	public override bool IsRoleDevelopFinished()
	{
		return false;
	}

	public override bool IsWeaponDevelopFinished()
	{
		return false;
	}

	public override bool IsRoleReachTargetLevel()
	{
		return false;
	}

	public override bool IsRoleReachBreachLevel()
	{
		return false;
	}

	public override bool IsWeaponReachTargetLevel()
	{
		return false;
	}

	public override bool IsWeaponReachBreachLevel()
	{
		return false;
	}
}
