using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleDev;

public class ObtainedRoleDevWeaponDetailItemData
{
	private List<IRoleDevDetailItemData> DetailItemsInternal = new List<IRoleDevDetailItemData>();

	public List<IRoleDevDetailItemData> DetailItems => DetailItemsInternal;

	public void InitByWeaponInstance(int roleId, WeaponInstance weaponInstance)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		DetailItemsInternal.Clear();
		int level = weaponInstance.GetLevel();
		Nullable cultivateProject = RoleDevUtils.GetCultivateProject(roleId);
		if (cultivateProject.HasValue)
		{
			RoleDevCultivateProject value = cultivateProject.Value;
			int weaponLevel = value.WeaponLevel;
			int breachLevel = weaponInstance.GetBreachLevel();
			value = cultivateProject.Value;
			int targetBreachLevel = value.WeaponBreachLevel - 1;
			CollectUpgradeItems(roleId, weaponInstance, level, weaponLevel);
			CollectBreachItems(roleId, weaponInstance, breachLevel, targetBreachLevel);
		}
	}

	private void CollectUpgradeItems(int roleId, WeaponInstance weaponInstance, int currentLevel, int targetLevel)
	{
		IRoleDevDetailItemData roleDevDetailItemData = CreateWeaponExpItemDetailData(roleId, weaponInstance, currentLevel, targetLevel);
		if (roleDevDetailItemData != null)
		{
			DetailItemsInternal.Add(roleDevDetailItemData);
		}
	}

	private void CollectBreachItems(int roleId, WeaponInstance weaponInstance, int currentBreachLevel, int targetBreachLevel)
	{
		List<IRoleDevDetailItemData> list = CreateWeaponBreachItemDetailData(roleId, weaponInstance, currentBreachLevel, targetBreachLevel);
		if (list == null)
		{
			return;
		}
		foreach (IRoleDevDetailItemData item in list)
		{
			DetailItemsInternal.Add(item);
		}
	}

	private IRoleDevDetailItemData? CreateWeaponExpItemDetailData(int roleId, WeaponInstance weaponInstance, int currentLevel, int targetLevel)
	{
		if (currentLevel >= targetLevel)
		{
			return null;
		}
		int totalNeedExp = CalculateTotalNeedExp(weaponInstance, currentLevel, targetLevel);
		List<ItemInfo> sortedExpItemList = GetSortedExpItemList();
		List<IItemMaterial> list = CalcRequiredExpMaterials(sortedExpItemList, totalNeedExp);
		if (list.Count == 0)
		{
			return null;
		}
		return BuildExpItemDetailData(roleId, list);
	}

	private int CalculateTotalNeedExp(WeaponInstance weaponInstance, int currentLevel, int targetLevel)
	{
		int num = -weaponInstance.GetExp();
		for (int i = currentLevel; i < targetLevel; i++)
		{
			num += weaponInstance.GetLevelExp(i);
		}
		int num2 = CalculateBreachOverflowExp(weaponInstance);
		return num + num2;
	}

	private int CalculateBreachOverflowExp(WeaponInstance weaponInstance)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		int breachLevel = weaponInstance.GetBreachLevel();
		Nullable cultivateProject = RoleDevUtils.GetCultivateProject(weaponInstance.GetRoleId());
		if (!cultivateProject.HasValue)
		{
			return 0;
		}
		RoleDevCultivateProject value = cultivateProject.Value;
		int num = value.WeaponBreachLevel - breachLevel;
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

	private List<ItemInfo> GetSortedExpItemList()
	{
		List<ItemInfo> weaponExpItemConfigList = WeaponModel.Instance.GetWeaponExpItemConfigList();
		weaponExpItemConfigList.Sort((ItemInfo a, ItemInfo b) => a.QualityId - b.QualityId);
		return weaponExpItemConfigList;
	}

	private IRoleDevDetailItemData BuildExpItemDetailData(int roleId, List<IItemMaterial> totalMaterials)
	{
		List<IMaterialGroup> materialGroups = RoleDevUtils.GroupMaterialsByType(totalMaterials);
		return RoleDevUtils.BuildDetailItemData(roleId, materialGroups, ERoleDevMainPage.Weapon)[0];
	}

	private List<IItemMaterial> CalcRequiredExpMaterials(List<ItemInfo> expItemList, int totalNeedExp)
	{
		List<IItemMaterial> list = new List<IItemMaterial>();
		int accumulatedExp = 0;
		accumulatedExp = UseExistingExpItems(expItemList, totalNeedExp, list, accumulatedExp);
		AddHighestQualityExpItemsIfNeeded(expItemList, totalNeedExp, list, accumulatedExp);
		return list;
	}

	private int UseExistingExpItems(List<ItemInfo> expItemList, int totalNeedExp, List<IItemMaterial> totalMaterials, int accumulatedExp)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		int num = accumulatedExp;
		foreach (ItemInfo expItem in expItemList)
		{
			ItemInfo current = expItem;
			if (num >= totalNeedExp)
			{
				break;
			}
			int id = current.Id;
			int commonItemCount = InventoryModel.Instance.GetCommonItemCount(id);
			Nullable weaponExpItemConfig = WeaponConfig.Instance.GetWeaponExpItemConfig(id);
			if (weaponExpItemConfig.HasValue)
			{
				WeaponExpItem value = weaponExpItemConfig.Value;
				int basicExp = value.BasicExp;
				int num2 = Math.Min((int)Math.Ceiling((double)(totalNeedExp - num) / (double)basicExp), commonItemCount);
				if (num2 > 0)
				{
					totalMaterials.Add(new ItemMaterial
					{
						ItemId = id,
						RequiredCount = num2
					});
					num += num2 * basicExp;
				}
			}
		}
		return num;
	}

	private void AddHighestQualityExpItemsIfNeeded(List<ItemInfo> expItemList, int totalNeedExp, List<IItemMaterial> totalMaterials, int accumulatedExp)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (accumulatedExp < totalNeedExp && expItemList.Count != 0)
		{
			ItemInfo val = expItemList[expItemList.Count - 1];
			Nullable weaponExpItemConfig = WeaponConfig.Instance.GetWeaponExpItemConfig(val.Id);
			if (weaponExpItemConfig.HasValue)
			{
				WeaponExpItem value = weaponExpItemConfig.Value;
				int basicExp = value.BasicExp;
				int requiredCount = (int)Math.Ceiling((double)(totalNeedExp - accumulatedExp) / (double)basicExp);
				totalMaterials.Add(new ItemMaterial
				{
					ItemId = val.Id,
					RequiredCount = requiredCount
				});
			}
		}
	}

	private List<IRoleDevDetailItemData>? CreateWeaponBreachItemDetailData(int roleId, WeaponInstance weaponInstance, int currentBreachLevel, int targetBreachLevel)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (currentBreachLevel > targetBreachLevel)
		{
			return null;
		}
		Nullable weaponConfig = weaponInstance.GetWeaponConfig();
		if (!weaponConfig.HasValue)
		{
			return null;
		}
		List<IItemMaterial> list = CalculateBreachMaterials(weaponConfig.Value, currentBreachLevel, targetBreachLevel);
		if (list.Count == 0)
		{
			return null;
		}
		return BuildBreachDetailItems(roleId, list);
	}

	private List<IItemMaterial> CalculateBreachMaterials(WeaponConf weaponConfig, int currentBreachLevel, int targetBreachLevel)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		List<IItemMaterial> list = new List<IItemMaterial>();
		int num = Math.Min(WeaponModel.Instance.GetWeaponBreachMaxLevel(weaponConfig.BreachId), targetBreachLevel);
		for (int i = currentBreachLevel; i <= num; i++)
		{
			Nullable weaponBreach = WeaponConfig.Instance.GetWeaponBreach(weaponConfig.BreachId, i);
			if (weaponBreach.HasValue)
			{
				AddBreachLevelMaterials(weaponBreach.Value, list);
			}
		}
		return list;
	}

	private void AddBreachLevelMaterials(WeaponBreach breachConfig, List<IItemMaterial> totalMaterials)
	{
		Dictionary<int, int> dictionary = breachConfig.Consume();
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
		IItemMaterial itemMaterial = null;
		foreach (IItemMaterial totalMaterial in totalMaterials)
		{
			if (totalMaterial.ItemId == itemId)
			{
				itemMaterial = totalMaterial;
				break;
			}
		}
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
		List<IRoleDevDetailItemData> list = RoleDevUtils.BuildDetailItemData(roleId, materialGroups, ERoleDevMainPage.Weapon);
		if (list.Count <= 0)
		{
			return new List<IRoleDevDetailItemData>();
		}
		return list;
	}
}
