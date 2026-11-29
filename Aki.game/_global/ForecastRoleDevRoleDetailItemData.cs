using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleDev;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;

public class ForecastRoleDevRoleDetailItemData
{
	private List<IRoleDevDetailItemData> DetailItemsInternal = new List<IRoleDevDetailItemData>();

	public List<IRoleDevDetailItemData> DetailItems => DetailItemsInternal;

	public void InitByRoleId(int roleId)
	{
		DetailItemsInternal.Clear();
		AddExpItemDetails(roleId);
		AddBreachItemDetails(roleId);
	}

	private void AddExpItemDetails(int roleId)
	{
		IRoleDevDetailItemData roleDevDetailItemData = CreateForecastRoleExpItemDetailData(roleId);
		if (roleDevDetailItemData != null)
		{
			DetailItemsInternal.Add(roleDevDetailItemData);
		}
	}

	private void AddBreachItemDetails(int roleId)
	{
		List<IRoleDevDetailItemData> list = CreateForecastRoleBreachItemDetailData(roleId);
		if (list == null)
		{
			return;
		}
		foreach (IRoleDevDetailItemData item in list)
		{
			DetailItemsInternal.Add(item);
		}
	}

	private IRoleDevDetailItemData? CreateForecastRoleExpItemDetailData(int roleId)
	{
		IRoleDevProsProjectConfig roleDevProsProjectConfig = GetRoleDevProsProjectConfig(roleId);
		if (roleDevProsProjectConfig == null)
		{
			return null;
		}
		int roleExperience = roleDevProsProjectConfig.RoleExperience;
		if (roleExperience <= 0)
		{
			return null;
		}
		List<(int, int)> sortedExpItemList = GetSortedExpItemList();
		List<IItemMaterial> list = CalcRoleExpMaterials(sortedExpItemList, roleExperience);
		if (list.Count == 0)
		{
			return null;
		}
		return BuildExpItemDetailData(roleId, list);
	}

	private List<IRoleDevDetailItemData>? CreateForecastRoleBreachItemDetailData(int roleId)
	{
		IRoleDevProsProjectConfig roleDevProsProjectConfig = GetRoleDevProsProjectConfig(roleId);
		if (roleDevProsProjectConfig == null)
		{
			return null;
		}
		List<RoleDevProsRoleItem> roleItemGroups = GetRoleItemGroups(roleDevProsProjectConfig);
		if (roleItemGroups.Count == 0)
		{
			return null;
		}
		return BuildBreachDetailItems(roleId, roleItemGroups);
	}

	private List<IItemMaterial> CalcRoleExpMaterials(List<(int ItemId, int Count)> expItemList, int totalNeedExp)
	{
		List<IItemMaterial> list = new List<IItemMaterial>();
		int accumulatedExp = 0;
		accumulatedExp = UseExistingItems(expItemList, totalNeedExp, list, accumulatedExp);
		AddHighestQualityItemsIfNeeded(expItemList, totalNeedExp, list, accumulatedExp);
		return list;
	}

	private IRoleDevProsProjectConfig? GetRoleDevProsProjectConfig(int roleId)
	{
		return RoleDevConfig.Instance.GetRoleDevProsProjectConfig(roleId);
	}

	private List<(int ItemId, int Count)> GetSortedExpItemList()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		List<(int, int)> list = new List<(int, int)>();
		ItemInfo[] roleCostExpList = RoleModel.Instance.GetRoleCostExpList();
		for (int i = 0; i < roleCostExpList.Length; i++)
		{
			ItemInfo val = roleCostExpList[i];
			int commonItemCount = InventoryModel.Instance.GetCommonItemCount(val.Id);
			list.Add((val.Id, commonItemCount));
		}
		return SortExpItemsByQuality(list);
	}

	private List<(int ItemId, int Count)> SortExpItemsByQuality(List<(int ItemId, int Count)> expItemList)
	{
		expItemList.Sort(((int ItemId, int Count) a, (int ItemId, int Count) b) =>
		{
			ItemConfig? itemConfigData = InventoryConfig.Instance.GetItemConfigData(a.ItemId);
			ItemConfig itemConfigData2 = InventoryConfig.Instance.GetItemConfigData(b.ItemId);
			int num = itemConfigData?.QualityId ?? 0;
			int num2 = itemConfigData2?.QualityId ?? 0;
			return num - num2;
		});
		return expItemList;
	}

	private IRoleDevDetailItemData BuildExpItemDetailData(int roleId, List<IItemMaterial> totalMaterials)
	{
		List<IMaterialGroup> materialGroups = RoleDevUtils.GroupMaterialsByType(totalMaterials);
		return RoleDevUtils.BuildDetailItemData(roleId, materialGroups, ERoleDevMainPage.Role)[0];
	}

	private int UseExistingItems(List<(int ItemId, int Count)> expItemList, int totalNeedExp, List<IItemMaterial> totalMaterials, int accumulatedExp)
	{
		int num = accumulatedExp;
		foreach (var expItem in expItemList)
		{
			if (num >= totalNeedExp)
			{
				break;
			}
			int? roleExpItemExp = RoleModel.Instance.GetRoleExpItemExp(expItem.ItemId);
			if (roleExpItemExp.HasValue)
			{
				int value = roleExpItemExp.Value;
				int num2 = Math.Min((int)Math.Ceiling((double)(totalNeedExp - num) / (double)value), expItem.Count);
				if (num2 > 0)
				{
					totalMaterials.Add(new ItemMaterial
					{
						ItemId = expItem.ItemId,
						RequiredCount = num2
					});
					num += num2 * value;
				}
			}
		}
		return num;
	}

	private void AddHighestQualityItemsIfNeeded(List<(int ItemId, int Count)> expItemList, int totalNeedExp, List<IItemMaterial> totalMaterials, int accumulatedExp)
	{
		if (accumulatedExp < totalNeedExp && expItemList.Count != 0)
		{
			(int, int) tuple = expItemList[expItemList.Count - 1];
			int? roleExpItemExp = RoleModel.Instance.GetRoleExpItemExp(tuple.Item1);
			if (roleExpItemExp.HasValue)
			{
				int value = roleExpItemExp.Value;
				int requiredCount = (int)Math.Ceiling((double)(totalNeedExp - accumulatedExp) / (double)value);
				totalMaterials.Add(new ItemMaterial
				{
					ItemId = tuple.Item1,
					RequiredCount = requiredCount
				});
			}
		}
	}

	private List<RoleDevProsRoleItem> GetRoleItemGroups(IRoleDevProsProjectConfig roleDevProsListConfig)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		List<RoleDevProsRoleItem> list = new List<RoleDevProsRoleItem>();
		foreach (int item in roleDevProsListConfig.RoleItemGroup)
		{
			Nullable roleDevProsRoleItemConfig = RoleDevConfig.Instance.GetRoleDevProsRoleItemConfig(item);
			if (roleDevProsRoleItemConfig.HasValue)
			{
				list.Add(roleDevProsRoleItemConfig.Value);
			}
		}
		return list;
	}

	private List<IRoleDevDetailItemData>? BuildBreachDetailItems(int roleId, List<RoleDevProsRoleItem> roleItemGroups)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		List<IRoleDevDetailItemData> list = new List<IRoleDevDetailItemData>();
		foreach (RoleDevProsRoleItem roleItemGroup in roleItemGroups)
		{
			List<IItemMaterial> list2 = ConvertGroupToMaterials(roleItemGroup);
			if (list2.Count <= 0)
			{
				continue;
			}
			foreach (IRoleDevDetailItemData item in BuildGroupDetailItems(roleId, roleItemGroup, list2))
			{
				list.Add(item);
			}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return list;
	}

	private List<IItemMaterial> ConvertGroupToMaterials(RoleDevProsRoleItem group)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		List<IItemMaterial> list = new List<IItemMaterial>();
		int itemGroupLength = group.ItemGroupLength;
		for (int i = 0; i < itemGroupLength; i++)
		{
			Nullable val = group.ItemGroup(i);
			if (val.HasValue)
			{
				IntPair value = val.Value;
				int item = value.Item1;
				value = val.Value;
				int item2 = value.Item2;
				list.Add(new ItemMaterial
				{
					ItemId = item,
					RequiredCount = item2
				});
			}
		}
		return list;
	}

	private List<IRoleDevDetailItemData> BuildGroupDetailItems(int roleId, RoleDevProsRoleItem group, List<IItemMaterial> materials)
	{
		List<IMaterialGroup> list = new List<IMaterialGroup>();
		list.Add(new MaterialGroup
		{
			Type = group.ItemTypeId,
			Materials = materials
		});
		return RoleDevUtils.BuildDetailItemData(roleId, list, ERoleDevMainPage.Role);
	}
}
