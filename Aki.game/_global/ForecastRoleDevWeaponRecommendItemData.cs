using System;
using Aki.Config;

public class ForecastRoleDevWeaponRecommendItemData : RoleDevWeaponRecommendItemDataBase
{
	protected override void InitByRoleType(int roleId)
	{
		SubRecommendItemsInternal.Clear();
	}

	protected override int GetWeaponConfigId()
	{
		return 0;
	}

	protected override string GetWeaponName()
	{
		return "";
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
		return false;
	}

	protected override bool GetIsObtained()
	{
		return false;
	}

	protected override bool GetIsForecast()
	{
		return true;
	}
}
