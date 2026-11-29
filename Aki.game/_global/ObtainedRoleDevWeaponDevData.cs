using System;
using System.Collections.Generic;
using Aki.Config;

public class ObtainedRoleDevWeaponDevData : RoleDevWeaponDevItemDataBase
{
	private WeaponInstance? WeaponInstanceInternal;

	private readonly ObtainedRoleDevWeaponDetailItemData DetailItemDataInternal = new ObtainedRoleDevWeaponDetailItemData();

	public ObtainedRoleDevWeaponDetailItemData DetailItemData => DetailItemDataInternal;

	protected override void InitByRoleType(int roleId)
	{
		WeaponInstanceInternal = WeaponModel.Instance.GetWeaponInstanceByRoleId(roleId);
		if (WeaponInstanceInternal != null)
		{
			InitDetailItemData();
		}
	}

	private void InitDetailItemData()
	{
		if (WeaponInstanceInternal != null)
		{
			DetailItemDataInternal.InitByWeaponInstance(RoleId, WeaponInstanceInternal);
		}
	}

	protected override int GetWeaponLevel()
	{
		return WeaponInstanceInternal?.GetLevel() ?? 1;
	}

	protected override int GetWeaponBreachLevel()
	{
		return WeaponInstanceInternal?.GetBreachLevel() ?? 0;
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
		return WeaponInstanceInternal?.GetMaxLevel() ?? 0;
	}

	protected override List<IRoleDevDetailItemData> GetDetailItems()
	{
		return DetailItemDataInternal.DetailItems;
	}

	protected override string GetWeaponName()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (WeaponInstanceInternal == null)
		{
			return "";
		}
		Nullable weaponConfigByItemId = WeaponConfig.Instance.GetWeaponConfigByItemId(WeaponInstanceInternal.GetItemId());
		if (!weaponConfigByItemId.HasValue)
		{
			return "";
		}
		WeaponConf value = weaponConfigByItemId.Value;
		return value.WeaponName;
	}

	protected override bool GetIsCanUpgrade()
	{
		if (WeaponInstanceInternal == null)
		{
			return false;
		}
		if (IsCanShowUpgradeItem)
		{
			return WeaponInstanceInternal.GetLevel() < WeaponInstanceInternal.GetCurrentMaxLevel();
		}
		return false;
	}

	protected override bool GetIsCanBreach()
	{
		if (WeaponInstanceInternal == null)
		{
			return false;
		}
		int? incId = WeaponInstanceInternal.GetIncId();
		if (!incId.HasValue)
		{
			return false;
		}
		EWeaponBreachState weaponBreachState = WeaponModel.Instance.GetWeaponBreachState(incId.Value);
		if (IsCanShowBreachItem)
		{
			return weaponBreachState == EWeaponBreachState.CanBreach;
		}
		return false;
	}

	protected override bool GetIsCall()
	{
		return RoleDevUtils.GetRoleGachaIds(WeaponModel.Instance.GetWeaponIdByRoleDataId(RoleId).GetValueOrDefault()).Length != 0;
	}

	protected override int GetGachaId()
	{
		int[] roleGachaIds = RoleDevUtils.GetRoleGachaIds(WeaponModel.Instance.GetWeaponIdByRoleDataId(RoleId).GetValueOrDefault());
		if (roleGachaIds.Length != 0)
		{
			return roleGachaIds[0];
		}
		return 0;
	}

	protected override int GetWeaponConfigId()
	{
		return WeaponModel.Instance.GetWeaponIdByRoleDataId(RoleId).GetValueOrDefault();
	}

	protected override bool GetIsHighQuality()
	{
		if (WeaponInstanceInternal == null)
		{
			return false;
		}
		return WeaponModel.Instance.IsWeaponHighQuality(WeaponInstanceInternal);
	}
}
