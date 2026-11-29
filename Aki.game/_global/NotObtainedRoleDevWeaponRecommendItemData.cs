using System;
using Aki.Config;

public class NotObtainedRoleDevWeaponRecommendItemData : RoleDevWeaponRecommendItemDataBase
{
	protected override void InitByRoleType(int roleId)
	{
		InitSubRecommendItems(roleId);
	}

	protected override int GetWeaponConfigId()
	{
		return 0;
	}

	protected override string GetWeaponName()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleDevProjectConfig = RoleDevConfig.Instance.GetRoleDevProjectConfig(RoleId);
		if (!roleDevProjectConfig.HasValue)
		{
			return "";
		}
		RoleDevConfig instance = RoleDevConfig.Instance;
		RoleDevProject value = roleDevProjectConfig.Value;
		Nullable roleDevWeaponItemConfig = instance.GetRoleDevWeaponItemConfig(value.WeaponType);
		if (!roleDevWeaponItemConfig.HasValue)
		{
			return "";
		}
		RoleDevWeaponItem value2 = roleDevWeaponItemConfig.Value;
		return value2.WeaponTypeDescribe;
	}

	protected override int GetWeaponLevel()
	{
		return 1;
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
		return false;
	}

	protected override int GetGachaId()
	{
		return 0;
	}

	protected override bool GetIsWeaponHighQuality()
	{
		return true;
	}

	protected override bool GetIsObtained()
	{
		return false;
	}

	protected override bool GetIsForecast()
	{
		return false;
	}
}
