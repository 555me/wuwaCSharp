using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleDev;

public class NotObtainedRoleDevWeaponDetailItemData
{
	private List<IRoleDevDetailItemData> DetailItemsInternal = new List<IRoleDevDetailItemData>();

	public List<IRoleDevDetailItemData> DetailItems => DetailItemsInternal;

	public void InitByWeaponType(int roleId, int weaponType)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		int currentBreachLevel = 0;
		Nullable cultivateProject = RoleDevUtils.GetCultivateProject(roleId);
		if (cultivateProject.HasValue)
		{
			RoleDevCultivateProject value = cultivateProject.Value;
			int targetBreachLevel = value.WeaponBreachLevel - 1;
			int totalNeedExp = GetTotalNeedExp(weaponType);
			DetailItemsInternal.Clear();
			Nullable weaponItemConfig = GetWeaponItemConfig(weaponType);
			if (weaponItemConfig.HasValue)
			{
				CollectForecastUpgradeItemsWithExp(roleId, totalNeedExp);
				CollectForecastBreachItems(roleId, weaponItemConfig.Value, currentBreachLevel, targetBreachLevel);
			}
		}
	}

	private int GetTotalNeedExp(int weaponType)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Nullable weaponItemConfig = GetWeaponItemConfig(weaponType);
		if (!weaponItemConfig.HasValue)
		{
			return 0;
		}
		int? num = RoleDevUtils.GetCurrentProjectNum();
		if (!num.HasValue)
		{
			return 0;
		}
		RoleDevWeaponItem value = weaponItemConfig.Value;
		int[] weaponTypeExperienceArray = value.GetWeaponTypeExperienceArray();
		if (weaponTypeExperienceArray == null || num.Value >= weaponTypeExperienceArray.Length)
		{
			return 0;
		}
		return weaponTypeExperienceArray[num.Value];
	}

	private Nullable GetWeaponItemConfig(int weaponType)
	{
		return RoleDevConfig.Instance.GetRoleDevWeaponItemConfig(weaponType);
	}

	private void CollectForecastUpgradeItemsWithExp(int roleId, int totalNeedExp)
	{
		IRoleDevDetailItemData roleDevDetailItemData = CreateForecastWeaponExpItemDetailDataWithExp(roleId, totalNeedExp);
		if (roleDevDetailItemData != null)
		{
			DetailItemsInternal.Add(roleDevDetailItemData);
		}
	}

	private IRoleDevDetailItemData? CreateForecastWeaponExpItemDetailDataWithExp(int roleId, int totalNeedExp)
	{
		if (totalNeedExp <= 0)
		{
			return null;
		}
		List<ItemDataBase> sortedExpItemList = GetSortedExpItemList();
		List<IItemMaterial> list = CalcRequiredExpMaterials(sortedExpItemList, totalNeedExp);
		if (list.Count == 0)
		{
			return null;
		}
		return BuildExpItemDetailData(roleId, list);
	}

	private List<ItemDataBase> GetSortedExpItemList()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		List<ItemInfo> weaponExpItemConfigList = WeaponModel.Instance.GetWeaponExpItemConfigList();
		List<ItemDataBase> list = new List<ItemDataBase>();
		foreach (ItemInfo item in weaponExpItemConfigList)
		{
			ItemInfo current = item;
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(current.Id);
			list.Add(new CommonItemData(current.Id, -1, itemCountByConfigId, InventoryDefine.EItemDataType.CommonItem));
		}
		return SortExpItemsByQuality(list);
	}

	private List<ItemDataBase> SortExpItemsByQuality(List<ItemDataBase> expItemList)
	{
		expItemList.Sort((ItemDataBase a, ItemDataBase b) =>
		{
			ItemConfig? itemConfigData = InventoryConfig.Instance.GetItemConfigData(a.GetConfigId());
			ItemConfig itemConfigData2 = InventoryConfig.Instance.GetItemConfigData(b.GetConfigId());
			return (itemConfigData?.QualityId ?? 0) - (itemConfigData2?.QualityId ?? 0);
		});
		return expItemList;
	}

	private IRoleDevDetailItemData BuildExpItemDetailData(int roleId, List<IItemMaterial> totalMaterials)
	{
		List<IMaterialGroup> materialGroups = RoleDevUtils.GroupMaterialsByType(totalMaterials);
		return RoleDevUtils.BuildDetailItemData(roleId, materialGroups, ERoleDevMainPage.Weapon)[0];
	}

	private List<IItemMaterial> CalcRequiredExpMaterials(List<ItemDataBase> expItemList, int totalNeedExp)
	{
		List<IItemMaterial> list = new List<IItemMaterial>();
		int accumulatedExp = 0;
		accumulatedExp = UseExistingExpItems(expItemList, totalNeedExp, list, accumulatedExp);
		AddHighestQualityExpItemsIfNeeded(expItemList, totalNeedExp, list, accumulatedExp);
		return list;
	}

	private int UseExistingExpItems(List<ItemDataBase> expItemList, int totalNeedExp, List<IItemMaterial> totalMaterials, int accumulatedExp)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		int num = accumulatedExp;
		foreach (ItemDataBase expItem in expItemList)
		{
			if (num >= totalNeedExp)
			{
				break;
			}
			Nullable weaponExpItemConfig = WeaponConfig.Instance.GetWeaponExpItemConfig(expItem.GetConfigId());
			if (weaponExpItemConfig.HasValue)
			{
				WeaponExpItem value = weaponExpItemConfig.Value;
				int basicExp = value.BasicExp;
				int num2 = Math.Min((int)Math.Ceiling((double)(totalNeedExp - num) / (double)basicExp), expItem.GetCount());
				if (num2 > 0)
				{
					totalMaterials.Add(new ItemMaterial
					{
						ItemId = expItem.GetConfigId(),
						RequiredCount = num2
					});
					num += num2 * basicExp;
				}
			}
		}
		return num;
	}

	private void AddHighestQualityExpItemsIfNeeded(List<ItemDataBase> expItemList, int totalNeedExp, List<IItemMaterial> totalMaterials, int accumulatedExp)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (accumulatedExp < totalNeedExp && expItemList.Count != 0)
		{
			ItemDataBase itemDataBase = expItemList[expItemList.Count - 1];
			Nullable weaponExpItemConfig = WeaponConfig.Instance.GetWeaponExpItemConfig(itemDataBase.GetConfigId());
			if (weaponExpItemConfig.HasValue)
			{
				WeaponExpItem value = weaponExpItemConfig.Value;
				int basicExp = value.BasicExp;
				int requiredCount = (int)Math.Ceiling((double)(totalNeedExp - accumulatedExp) / (double)basicExp);
				totalMaterials.Add(new ItemMaterial
				{
					ItemId = itemDataBase.GetConfigId(),
					RequiredCount = requiredCount
				});
			}
		}
	}

	private void CollectForecastBreachItems(int roleId, RoleDevWeaponItem weaponItemConfig, int currentBreachLevel, int targetBreachLevel)
	{
		int weaponItemGroup = weaponItemConfig.WeaponItemGroup;
		if (weaponItemGroup == 0)
		{
			return;
		}
		List<IRoleDevDetailItemData> list = CreateForecastWeaponBreachItemDetailData(roleId, weaponItemGroup, currentBreachLevel, targetBreachLevel);
		if (list == null)
		{
			return;
		}
		foreach (IRoleDevDetailItemData item in list)
		{
			DetailItemsInternal.Add(item);
		}
	}

	private List<IRoleDevDetailItemData>? CreateForecastWeaponBreachItemDetailData(int roleId, int breakGroupId, int currentBreachLevel, int targetBreachLevel)
	{
		if (currentBreachLevel > targetBreachLevel)
		{
			return null;
		}
		List<IItemMaterial> list = CalculateBreachMaterials(breakGroupId, currentBreachLevel, targetBreachLevel);
		if (list.Count == 0)
		{
			return null;
		}
		return BuildBreachDetailItems(roleId, list);
	}

	private List<IItemMaterial> CalculateBreachMaterials(int breakGroupId, int currentBreachLevel, int targetBreachLevel)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		List<IItemMaterial> list = new List<IItemMaterial>();
		for (int i = currentBreachLevel; i <= targetBreachLevel; i++)
		{
			Nullable weaponBreach = WeaponConfig.Instance.GetWeaponBreach(breakGroupId, i);
			if (weaponBreach.HasValue)
			{
				AddBreachLevelMaterials(weaponBreach.Value, list);
			}
		}
		return list;
	}

	private void AddBreachLevelMaterials(WeaponBreach breachConfig, List<IItemMaterial> materials)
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
				AddOrUpdateMaterial(materials, key, value);
			}
		}
	}

	private void AddOrUpdateMaterial(List<IItemMaterial> materials, int itemId, int count)
	{
		IItemMaterial itemMaterial = null;
		foreach (IItemMaterial material in materials)
		{
			if (material.ItemId == itemId)
			{
				itemMaterial = material;
				break;
			}
		}
		if (itemMaterial != null)
		{
			itemMaterial.RequiredCount += count;
			return;
		}
		materials.Add(new ItemMaterial
		{
			ItemId = itemId,
			RequiredCount = count
		});
	}

	private List<IRoleDevDetailItemData> BuildBreachDetailItems(int roleId, List<IItemMaterial> materials)
	{
		List<IMaterialGroup> materialGroups = RoleDevUtils.GroupMaterialsByType(materials);
		List<IRoleDevDetailItemData> list = RoleDevUtils.BuildDetailItemData(roleId, materialGroups, ERoleDevMainPage.Weapon);
		if (list.Count <= 0)
		{
			return new List<IRoleDevDetailItemData>();
		}
		return list;
	}
}
