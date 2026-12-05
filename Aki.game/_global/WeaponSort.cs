using CSharpScript.Game.Module.Inventory;

public class WeaponSort : CommonSort<EWeaponSortWayType>
{
	private int SortLevel(object a, object b, bool isAscending, object[]? param = null)
	{
		ItemDataBase itemDataBase = a as ItemDataBase;
		ItemDataBase itemDataBase2 = b as ItemDataBase;
		WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(itemDataBase.GetUniqueId());
		WeaponInstance weaponDataByIncId2 = WeaponModel.Instance.GetWeaponDataByIncId(itemDataBase2.GetUniqueId());
		int num = weaponDataByIncId?.GetLevel() ?? 0;
		int num2 = weaponDataByIncId2?.GetLevel() ?? 0;
		if (num != num2)
		{
			return (num2 - num) * ((!isAscending) ? 1 : (-1));
		}
		int num3 = weaponDataByIncId?.GetResonanceLevel() ?? 0;
		int num4 = weaponDataByIncId2?.GetResonanceLevel() ?? 0;
		if (num3 != num4)
		{
			return (num4 - num3) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortBreachLevel(object a, object b, bool isAscending, object[]? param = null)
	{
		ItemDataBase itemDataBase = a as ItemDataBase;
		ItemDataBase itemDataBase2 = b as ItemDataBase;
		WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(itemDataBase.GetUniqueId());
		WeaponInstance weaponDataByIncId2 = WeaponModel.Instance.GetWeaponDataByIncId(itemDataBase2.GetUniqueId());
		int num = weaponDataByIncId?.GetBreachLevel() ?? 0;
		int num2 = weaponDataByIncId2?.GetBreachLevel() ?? 0;
		if (num != num2)
		{
			return (num2 - num) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortResonanceLevel(object a, object b, bool isAscending, object[]? param = null)
	{
		ItemDataBase itemDataBase = a as ItemDataBase;
		ItemDataBase itemDataBase2 = b as ItemDataBase;
		WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(itemDataBase.GetUniqueId());
		WeaponInstance weaponDataByIncId2 = WeaponModel.Instance.GetWeaponDataByIncId(itemDataBase2.GetUniqueId());
		int num = weaponDataByIncId?.GetResonanceLevel() ?? 0;
		int num2 = weaponDataByIncId2?.GetResonanceLevel() ?? 0;
		if (num != num2)
		{
			return (num2 - num) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortQuality(object a, object b, bool isAscending, object[]? param = null)
	{
		ItemDataBase itemDataBase = a as ItemDataBase;
		ItemDataBase itemDataBase2 = b as ItemDataBase;
		if (itemDataBase.GetQuality() != itemDataBase2.GetQuality())
		{
			return (itemDataBase2.GetQuality() - itemDataBase.GetQuality()) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortLock(object a, object b, bool isAscending, object[]? param = null)
	{
		ItemDataBase itemDataBase = a as ItemDataBase;
		ItemDataBase itemDataBase2 = b as ItemDataBase;
		if (itemDataBase.GetIsLock() != itemDataBase2.GetIsLock())
		{
			int isLock = (itemDataBase.GetIsLock() ? 1 : 0);
			int isLock2 = (itemDataBase2.GetIsLock() ? 1 : 0);
			return -1 * (isLock - isLock2);
		}
		return 0;
	}

	private int SortExp(object a, object b, bool isAscending, object[]? param = null)
	{
		ItemDataBase itemData = a as ItemDataBase;
		ItemDataBase itemData2 = b as ItemDataBase;
		int weaponItemBaseExp = WeaponModel.Instance.GetWeaponItemBaseExp(itemData);
		int weaponItemBaseExp2 = WeaponModel.Instance.GetWeaponItemBaseExp(itemData2);
		if (weaponItemBaseExp != weaponItemBaseExp2)
		{
			return (weaponItemBaseExp2 - weaponItemBaseExp) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortUniqueId(object a, object b, bool isAscending, object[]? param = null)
	{
		ItemDataBase itemDataBase = a as ItemDataBase;
		return ((b as ItemDataBase).GetUniqueId() - itemDataBase.GetUniqueId()) * ((!isAscending) ? 1 : (-1));
	}

	private int SortConfigId(object a, object b, bool isAscending, object[]? param = null)
	{
		ItemDataBase itemDataBase = a as ItemDataBase;
		return ((b as ItemDataBase).GetConfigId() - itemDataBase.GetConfigId()) * ((!isAscending) ? 1 : (-1));
	}

	private int SortExpFirst(object a, object b, bool isAscending, object[]? param = null)
	{
		ItemDataBase obj = a as ItemDataBase;
		ItemDataBase itemDataBase = b as ItemDataBase;
		bool flag = obj.GetType() == InventoryDefine.EItemType.WeaponMaterial;
		bool flag2 = itemDataBase.GetType() == InventoryDefine.EItemType.WeaponMaterial;
		if (flag != flag2)
		{
			int num = (flag ? 1 : 0);
			return (flag2 ? 1 : 0) - num;
		}
		return 0;
	}

	private int SortWeaponExpItemType(object a, object b, bool isAscending, object[]? param = null)
	{
		ItemDataBase itemData = a as ItemDataBase;
		ItemDataBase itemData2 = b as ItemDataBase;
		EWeaponExpItemType? weaponExpItemType = GetWeaponExpItemType(itemData);
		EWeaponExpItemType? weaponExpItemType2 = GetWeaponExpItemType(itemData2);
		if (!weaponExpItemType.HasValue || !weaponExpItemType2.HasValue)
		{
			return 0;
		}
		if (weaponExpItemType != weaponExpItemType2)
		{
			return weaponExpItemType.Value - weaponExpItemType2.Value;
		}
		return 0;
	}

	private int SortWeaponFirst(object a, object b, bool isAscending, object[]? param = null)
	{
		ItemDataBase obj = a as ItemDataBase;
		ItemDataBase itemDataBase = b as ItemDataBase;
		bool flag = obj.GetType() == InventoryDefine.EItemType.Weapon;
		bool flag2 = itemDataBase.GetType() == InventoryDefine.EItemType.Weapon;
		if (flag != flag2)
		{
			int num = (flag ? 1 : 0);
			return (flag2 ? 1 : 0) - num;
		}
		return 0;
	}

	protected override void OnInitSortMap()
	{
		SortMap.Add(EWeaponSortWayType.Level, SortLevel);
		SortMap.Add(EWeaponSortWayType.Quality, SortQuality);
		SortMap.Add(EWeaponSortWayType.Lock, SortLock);
		SortMap.Add(EWeaponSortWayType.Exp, SortExp);
		SortMap.Add(EWeaponSortWayType.UniqueId, SortUniqueId);
		SortMap.Add(EWeaponSortWayType.BreachLevel, SortBreachLevel);
		SortMap.Add(EWeaponSortWayType.ResonanceLevel, SortResonanceLevel);
		SortMap.Add(EWeaponSortWayType.ConfigId, SortConfigId);
		SortMap.Add(EWeaponSortWayType.ExpFirst, SortExpFirst);
		SortMap.Add(EWeaponSortWayType.WeaponExpItemType, SortWeaponExpItemType);
		SortMap.Add(EWeaponSortWayType.WeaponFirst, SortWeaponFirst);
	}

	private EWeaponExpItemType? GetWeaponExpItemType(ItemDataBase itemData)
	{
		if (itemData == null)
		{
			return null;
		}
		InventoryDefine.EItemType? type = itemData.GetType();
		if (type == InventoryDefine.EItemType.WeaponMaterial)
		{
			return EWeaponExpItemType.ExpItem;
		}
		if (type == InventoryDefine.EItemType.Weapon)
		{
			WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(itemData.GetUniqueId());
			if (weaponDataByIncId != null && weaponDataByIncId.HasWeaponCultivated())
			{
				return EWeaponExpItemType.CultivatedWeapon;
			}
			return EWeaponExpItemType.OriginalWeapon;
		}
		return null;
	}
}
