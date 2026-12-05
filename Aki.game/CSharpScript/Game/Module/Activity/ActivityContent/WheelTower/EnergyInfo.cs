using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public class EnergyInfo
{
	public Dictionary<int, int> RoleEnergyMap { get; } = new Dictionary<int, int>();

	public Dictionary<int, int> WeaponEnergyMap { get; } = new Dictionary<int, int>();

	public Dictionary<int, int> PhantomEnergyMap { get; } = new Dictionary<int, int>();

	public Dictionary<int, int> SkillBranchMap { get; } = new Dictionary<int, int>();

	public int GetRoleEnergy(int roleId)
	{
		int key = WheelTowerModel.Instance.TryGetRealRoleId(roleId);
		if (!RoleEnergyMap.TryGetValue(key, out var value))
		{
			return -1;
		}
		return value;
	}

	public bool IsRoleEnergyEnough(int roleId)
	{
		return GetRoleEnergy(roleId) > 0;
	}

	public bool GetWeaponCanUse(int weaponIncId, int roleId)
	{
		if (WeaponEnergyMap.TryGetValue(weaponIncId, out var value))
		{
			return roleId == value;
		}
		return true;
	}

	public int GetWeaponOccupyRoleId(int weaponIncId, int roleId)
	{
		if (!WeaponEnergyMap.TryGetValue(weaponIncId, out var value) || roleId == value)
		{
			return -1;
		}
		return value;
	}

	public bool GetPhantomCanUse(int phantomIncId, int roleId)
	{
		if (PhantomEnergyMap.TryGetValue(phantomIncId, out var value))
		{
			return roleId == value;
		}
		return true;
	}

	public int GetPhantomOccupyRoleId(int phantomIncId, int roleId)
	{
		if (!PhantomEnergyMap.TryGetValue(phantomIncId, out var value) || roleId == value)
		{
			return -1;
		}
		return value;
	}
}
