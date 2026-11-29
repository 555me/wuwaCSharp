using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleDev;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;

public class ForecastRoleDevWeaponDetailItemData
{
	private List<IRoleDevDetailItemData> DetailItemsInternal = new List<IRoleDevDetailItemData>();

	public List<IRoleDevDetailItemData> DetailItems => DetailItemsInternal;

	public void InitByWeaponType(int roleId, int weaponType)
	{
		DetailItemsInternal.Clear();
		IRoleDevProsProjectConfig roleDevProsProjectConfig = RoleDevConfig.Instance.GetRoleDevProsProjectConfig(roleId);
		if (roleDevProsProjectConfig != null)
		{
			int weaponExperience = roleDevProsProjectConfig.WeaponExperience;
			if (GetWeaponItemConfig(weaponType).HasValue)
			{
				CollectForecastUpgradeItemsWithExp(roleId, weaponExperience);
				CollectForecastBreachItems(roleId);
			}
		}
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

	private void CollectForecastBreachItems(int roleId)
	{
		List<IRoleDevDetailItemData> list = CreateForecastWeaponBreachItemDetailData(roleId);
		if (list != null)
		{
			DetailItemsInternal.AddRange(list);
		}
	}

	private IRoleDevProsProjectConfig? GetRoleDevProsProjectConfig(int roleId)
	{
		return RoleDevConfig.Instance.GetRoleDevProsProjectConfig(roleId);
	}

	private List<IRoleDevDetailItemData>? CreateForecastWeaponBreachItemDetailData(int roleId)
	{
		IRoleDevProsProjectConfig roleDevProsProjectConfig = GetRoleDevProsProjectConfig(roleId);
		if (roleDevProsProjectConfig == null)
		{
			return null;
		}
		List<RoleDevProsRoleItem> weaponItemGroups = GetWeaponItemGroups(roleDevProsProjectConfig);
		if (weaponItemGroups.Count == 0)
		{
			return null;
		}
		return BuildBreachDetailItems(roleId, weaponItemGroups);
	}

	private List<RoleDevProsRoleItem> GetWeaponItemGroups(IRoleDevProsProjectConfig roleDevProsProject)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		List<RoleDevProsRoleItem> list = new List<RoleDevProsRoleItem>();
		foreach (int item in roleDevProsProject.WeaponBreachItemGroup)
		{
			Nullable roleDevProsRoleItemConfig = RoleDevConfig.Instance.GetRoleDevProsRoleItemConfig(item);
			if (roleDevProsRoleItemConfig.HasValue)
			{
				list.Add(roleDevProsRoleItemConfig.Value);
			}
		}
		return list;
	}

	private List<IRoleDevDetailItemData>? BuildBreachDetailItems(int roleId, List<RoleDevProsRoleItem> weaponItemGroups)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		List<IRoleDevDetailItemData> list = new List<IRoleDevDetailItemData>();
		foreach (RoleDevProsRoleItem weaponItemGroup in weaponItemGroups)
		{
			List<IItemMaterial> list2 = ConvertGroupToMaterials(weaponItemGroup);
			if (list2.Count > 0)
			{
				List<IRoleDevDetailItemData> collection = BuildGroupDetailItems(roleId, weaponItemGroup, list2);
				list.AddRange(collection);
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
		return RoleDevUtils.BuildDetailItemData(roleId, list, ERoleDevMainPage.Weapon);
	}
}
