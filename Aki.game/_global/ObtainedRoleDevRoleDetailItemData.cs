using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleDev;
using CSharpScript.Game.Module.RoleUi;

public class ObtainedRoleDevRoleDetailItemData
{
	private List<IRoleDevDetailItemData> DetailItemsInternal = new List<IRoleDevDetailItemData>();

	public List<IRoleDevDetailItemData> DetailItems => DetailItemsInternal;

	public void InitByRoleId(int roleId)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		DetailItemsInternal.Clear();
		RoleDataBase roleData = GetRoleData(roleId);
		if (roleData != null)
		{
			RoleLevelData levelData = roleData.GetLevelData();
			int level = levelData.GetLevel();
			Nullable cultivateProject = RoleDevUtils.GetCultivateProject(roleId);
			if (cultivateProject.HasValue)
			{
				RoleDevCultivateProject value = cultivateProject.Value;
				int roleLevel = value.RoleLevel;
				int breachLevel = levelData.GetBreachLevel();
				value = cultivateProject.Value;
				int roleBreachLevel = value.RoleBreachLevel;
				CollectUpgradeItems(roleId, level, roleLevel);
				CollectBreachItems(roleId, breachLevel, roleBreachLevel);
			}
		}
	}

	private RoleDataBase? GetRoleData(int roleId)
	{
		return RoleModel.Instance.GetRoleDataById(roleId);
	}

	private void CollectUpgradeItems(int roleId, int currentLevel, int targetLevel)
	{
		IRoleDevDetailItemData roleDevDetailItemData = CreateRoleExpItemDetailData(roleId, currentLevel, targetLevel);
		if (roleDevDetailItemData != null)
		{
			DetailItemsInternal.Add(roleDevDetailItemData);
		}
	}

	private void CollectBreachItems(int roleId, int currentBreachLevel, int targetBreachLevel)
	{
		List<IRoleDevDetailItemData> list = CreateRoleBreachItemDetailData(roleId, currentBreachLevel, targetBreachLevel);
		if (list == null)
		{
			return;
		}
		foreach (IRoleDevDetailItemData item in list)
		{
			DetailItemsInternal.Add(item);
		}
	}

	private IRoleDevDetailItemData? CreateRoleExpItemDetailData(int roleId, int currentLevel, int targetLevel)
	{
		if (currentLevel >= targetLevel)
		{
			return null;
		}
		int totalNeedExp = CalculateTotalNeedExp(roleId, currentLevel, targetLevel);
		List<(int, int)> sortedExpItemList = GetSortedExpItemList();
		List<IItemMaterial> totalMaterials = CalcRoleExpMaterials(sortedExpItemList, totalNeedExp);
		return BuildExpItemDetailData(roleId, totalMaterials);
	}

	private int CalculateTotalNeedExp(int roleId, int currentLevel, int targetLevel)
	{
		int num = 0;
		RoleDataBase roleData = GetRoleData(roleId);
		if (roleData == null)
		{
			return 0;
		}
		int exp = roleData.GetLevelData().GetExp();
		for (int i = currentLevel + 1; i <= targetLevel; i++)
		{
			num += RoleModel.Instance.GetRoleLevelUpExp(roleId, i);
		}
		int num2 = CalculateBreachOverflowExp(roleId);
		num += num2;
		return num - exp;
	}

	private int CalculateBreachOverflowExp(int roleId)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		RoleDataBase roleData = GetRoleData(roleId);
		if (roleData == null)
		{
			return 0;
		}
		int breachLevel = roleData.GetLevelData().GetBreachLevel();
		Nullable cultivateProject = RoleDevUtils.GetCultivateProject(roleId);
		if (!cultivateProject.HasValue)
		{
			return 0;
		}
		RoleDevCultivateProject value = cultivateProject.Value;
		int num = value.RoleBreachLevel - breachLevel;
		if (num <= 0)
		{
			return 0;
		}
		Nullable roleDevStaticConfig = RoleDevConfig.Instance.GetRoleDevStaticConfig();
		int num2;
		if (!roleDevStaticConfig.HasValue)
		{
			num2 = 1;
		}
		else
		{
			RoleDevCulProjectConfig valueOrDefault = roleDevStaticConfig.GetValueOrDefault();
			num2 = valueOrDefault.OverflowExperience;
		}
		int num3 = num2;
		return num * num3;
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

	private List<IItemMaterial> CalcRoleExpMaterials(List<(int ItemId, int Count)> expItemList, int totalNeedExp)
	{
		List<IItemMaterial> list = new List<IItemMaterial>();
		int accumulatedExp = 0;
		accumulatedExp = UseExistingExpItems(expItemList, totalNeedExp, list, accumulatedExp);
		AddHighestQualityExpItemsIfNeeded(expItemList, totalNeedExp, list, accumulatedExp);
		return list;
	}

	private int UseExistingExpItems(List<(int ItemId, int Count)> expItemList, int totalNeedExp, List<IItemMaterial> totalMaterials, int accumulatedExp)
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

	private void AddHighestQualityExpItemsIfNeeded(List<(int ItemId, int Count)> expItemList, int totalNeedExp, List<IItemMaterial> totalMaterials, int accumulatedExp)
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

	private List<IRoleDevDetailItemData>? CreateRoleBreachItemDetailData(int roleId, int currentBreachLevel, int targetBreachLevel)
	{
		if (currentBreachLevel >= targetBreachLevel)
		{
			return null;
		}
		List<IItemMaterial> list = CalculateBreachMaterials(roleId, currentBreachLevel, targetBreachLevel);
		if (list.Count == 0)
		{
			return null;
		}
		return BuildBreachDetailItems(roleId, list);
	}

	private List<IItemMaterial> CalculateBreachMaterials(int roleId, int currentBreachLevel, int targetBreachLevel)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		List<IItemMaterial> list = new List<IItemMaterial>();
		for (int i = currentBreachLevel + 1; i <= targetBreachLevel; i++)
		{
			Nullable roleBreachConfig = RoleConfig.Instance.GetRoleBreachConfig(roleId, i);
			if (roleBreachConfig.HasValue)
			{
				AddBreachLevelMaterials(roleBreachConfig.Value, list);
			}
		}
		return list;
	}

	private void AddBreachLevelMaterials(RoleBreach breakConfig, List<IItemMaterial> totalMaterials)
	{
		Dictionary<int, int> dictionary = breakConfig.BreachConsume();
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			int key = item.Key;
			if (key != 2)
			{
				int value = item.Value;
				AddOrUpdateMaterial(totalMaterials, key, value);
			}
		}
	}

	private void AddOrUpdateMaterial(List<IItemMaterial> totalMaterials, int itemId, int count)
	{
		IItemMaterial itemMaterial = totalMaterials.Find((IItemMaterial m) => m.ItemId == itemId);
		if (itemMaterial != null)
		{
			itemMaterial.RequiredCount += count;
			return;
		}
		totalMaterials.Add(new ItemMaterial
		{
			ItemId = itemId,
			RequiredCount = count
		});
	}

	private List<IRoleDevDetailItemData> BuildBreachDetailItems(int roleId, List<IItemMaterial> totalMaterials)
	{
		List<IMaterialGroup> materialGroups = RoleDevUtils.GroupMaterialsByType(totalMaterials);
		List<IRoleDevDetailItemData> list = RoleDevUtils.BuildDetailItemData(roleId, materialGroups, ERoleDevMainPage.Role);
		if (list.Count <= 0)
		{
			return new List<IRoleDevDetailItemData>();
		}
		return list;
	}
}
