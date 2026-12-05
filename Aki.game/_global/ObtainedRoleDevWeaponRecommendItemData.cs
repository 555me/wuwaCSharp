using System;
using Aki.Config;

public class ObtainedRoleDevWeaponRecommendItemData : RoleDevWeaponRecommendItemDataBase
{
	protected override void InitByRoleType(int roleId)
	{
		InitSubRecommendItems(roleId);
	}

	protected override int GetWeaponConfigId()
	{
		return WeaponModel.Instance.GetWeaponIdByRoleDataId(RoleId).GetValueOrDefault();
	}

	protected override string GetWeaponName()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		WeaponInstance weaponInstanceByRoleId = WeaponModel.Instance.GetWeaponInstanceByRoleId(RoleId);
		if (weaponInstanceByRoleId == null)
		{
			return "";
		}
		Nullable weaponConfig = weaponInstanceByRoleId.GetWeaponConfig();
		if (!weaponConfig.HasValue)
		{
			return "";
		}
		WeaponConf value = weaponConfig.Value;
		return value.WeaponName;
	}

	protected override int GetWeaponLevel()
	{
		return WeaponModel.Instance.GetWeaponInstanceByRoleId(RoleId)?.GetLevel() ?? 0;
	}

	protected override int GetWeaponGoalUpgradeLevel()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable cultivateProject = RoleDevUtils.GetCultivateProject(RoleId);
		if (!cultivateProject.HasValue)
		{
			return 0;
		}
		RoleDevCultivateProject value = cultivateProject.Value;
		return value.WeaponLevel;
	}

	protected override bool GetIsCall()
	{
		return RoleDevUtils.GetRoleGachaIds(WeaponConfigId).Length != 0;
	}

	protected override int GetGachaId()
	{
		int[] roleGachaIds = RoleDevUtils.GetRoleGachaIds(WeaponConfigId);
		if (roleGachaIds.Length != 0)
		{
			return roleGachaIds[0];
		}
		return 0;
	}

	protected override bool GetIsWeaponHighQuality()
	{
		WeaponInstance weaponInstanceByRoleId = WeaponModel.Instance.GetWeaponInstanceByRoleId(RoleId);
		if (weaponInstanceByRoleId == null)
		{
			return true;
		}
		return WeaponModel.Instance.IsWeaponHighQuality(weaponInstanceByRoleId);
	}

	protected override bool GetIsObtained()
	{
		return GetWeaponConfigId() > 0;
	}

	protected override bool GetIsForecast()
	{
		return false;
	}
}
