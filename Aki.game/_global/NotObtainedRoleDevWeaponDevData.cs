using System;
using System.Collections.Generic;
using Aki.Config;

public class NotObtainedRoleDevWeaponDevData : RoleDevWeaponDevItemDataBase
{
	private int WeaponTypeInternal;

	private readonly NotObtainedRoleDevWeaponDetailItemData DetailItemDataInternal = new NotObtainedRoleDevWeaponDetailItemData();

	public NotObtainedRoleDevWeaponDetailItemData DetailItemData => DetailItemDataInternal;

	protected override void InitByRoleType(int roleId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleDevProjectConfig = RoleDevConfig.Instance.GetRoleDevProjectConfig(roleId);
		if (roleDevProjectConfig.HasValue)
		{
			RoleDevProject value = roleDevProjectConfig.Value;
			WeaponTypeInternal = value.WeaponType;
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

	protected override int GetWeaponGoalBreakLevel()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable cultivateProject = RoleDevUtils.GetCultivateProject(RoleId);
		if (!cultivateProject.HasValue)
		{
			return 0;
		}
		RoleDevCultivateProject value = cultivateProject.Value;
		return value.WeaponBreachLevel;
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
		return IsCanShowBreachItem;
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
