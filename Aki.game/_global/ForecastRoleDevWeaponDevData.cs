using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;

public class ForecastRoleDevWeaponDevData : RoleDevWeaponDevItemDataBase
{
	private int WeaponTypeInternal;

	private readonly ForecastRoleDevWeaponDetailItemData DetailItemDataInternal = new ForecastRoleDevWeaponDetailItemData();

	protected override void InitByRoleType(int roleId)
	{
		IRoleDevProsProjectConfig roleDevProsProjectConfig = RoleDevConfig.Instance.GetRoleDevProsProjectConfig(roleId);
		if (roleDevProsProjectConfig != null)
		{
			WeaponTypeInternal = roleDevProsProjectConfig.WeaponType;
			InitDetailItemData();
		}
	}

	private void InitDetailItemData()
	{
		DetailItemDataInternal.InitByWeaponType(RoleId, WeaponTypeInternal);
	}

	protected override int GetWeaponLevel()
	{
		return 1;
	}

	protected override int GetWeaponBreachLevel()
	{
		return 0;
	}

	protected override int GetWeaponGoalUpgradeLevel()
	{
		return RoleDevConfig.Instance.GetRoleDevProsProjectConfig(RoleId)?.WeaponGoalLevel ?? 0;
	}

	protected override int GetWeaponGoalBreakLevel()
	{
		return 0;
	}

	protected override int GetMaxLevel()
	{
		return 0;
	}

	protected override List<IRoleDevDetailItemData> GetDetailItems()
	{
		return DetailItemDataInternal.DetailItems;
	}

	protected override string GetWeaponName()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleDevWeaponItemConfig = RoleDevConfig.Instance.GetRoleDevWeaponItemConfig(WeaponTypeInternal);
		if (!roleDevWeaponItemConfig.HasValue)
		{
			return "";
		}
		RoleDevWeaponItem value = roleDevWeaponItemConfig.Value;
		return value.WeaponTypeDescribe;
	}

	protected override bool GetIsCanUpgrade()
	{
		return IsCanShowUpgradeItem;
	}

	protected override bool GetIsCanBreach()
	{
		return false;
	}

	protected override bool GetIsCall()
	{
		return false;
	}

	protected override int GetGachaId()
	{
		return 0;
	}

	protected override int GetWeaponConfigId()
	{
		return 0;
	}

	protected override bool GetIsHighQuality()
	{
		return false;
	}
}
