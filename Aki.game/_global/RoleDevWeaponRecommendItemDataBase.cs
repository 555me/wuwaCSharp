using System.Collections.Generic;

public abstract class RoleDevWeaponRecommendItemDataBase
{
	protected int RoleIdInternal;

	protected readonly List<RoleDevWeaponSubRecommendItemDataBase> SubRecommendItemsInternal = new List<RoleDevWeaponSubRecommendItemDataBase>();

	public int RoleId => RoleIdInternal;

	public bool IsRoleObtained => RoleModel.Instance.GetRoleInstanceById(RoleId) != null;

	public List<RoleDevWeaponSubRecommendItemDataBase> SubRecommendItems => SubRecommendItemsInternal;

	public int WeaponConfigId => GetWeaponConfigId();

	public string WeaponName => GetWeaponName();

	public int WeaponLevel => GetWeaponLevel();

	public int WeaponGoalUpgradeLevel => GetWeaponGoalUpgradeLevel();

	public bool IsCall => GetIsCall();

	public int GachaId => GetGachaId();

	public bool IsWeaponHighQuality => GetIsWeaponHighQuality();

	public bool IsObtained => GetIsObtained();

	public bool IsForecast => GetIsForecast();

	public void InitByRoleId(int roleId)
	{
		RoleIdInternal = roleId;
		InitByRoleType(roleId);
	}

	protected abstract void InitByRoleType(int roleId);

	protected abstract int GetWeaponConfigId();

	protected abstract string GetWeaponName();

	protected abstract int GetWeaponLevel();

	protected abstract int GetWeaponGoalUpgradeLevel();

	protected abstract bool GetIsCall();

	protected abstract int GetGachaId();

	protected abstract bool GetIsWeaponHighQuality();

	protected abstract bool GetIsObtained();

	protected abstract bool GetIsForecast();

	protected void InitSubRecommendItems(int roleId)
	{
		SubRecommendItemsInternal.Clear();
		int[] weaponRecommendListConfig = RoleDevConfig.Instance.GetWeaponRecommendListConfig(roleId);
		if (weaponRecommendListConfig != null && weaponRecommendListConfig.Length != 0)
		{
			int[] array = weaponRecommendListConfig;
			foreach (int weaponId in array)
			{
				RoleDevWeaponSubRecommendItemDataBase roleDevWeaponSubRecommendItemDataBase = new RoleDevWeaponSubRecommendItemDataBase();
				roleDevWeaponSubRecommendItemDataBase.InitByWeaponId(weaponId, roleId);
				SubRecommendItemsInternal.Add(roleDevWeaponSubRecommendItemDataBase);
			}
		}
	}

	public bool IsEquipRecommendWeapon()
	{
		int weaponConfigId = GetWeaponConfigId();
		if (weaponConfigId <= 0)
		{
			return false;
		}
		foreach (RoleDevWeaponSubRecommendItemDataBase item in SubRecommendItemsInternal)
		{
			if (item.WeaponId == weaponConfigId)
			{
				return true;
			}
		}
		return false;
	}
}
