using System.Collections.Generic;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;

public class ForecastRoleDevRoleData : RoleDevRoleViewItemDataBase
{
	private readonly ForecastRoleDevRoleDetailItemData DetailItemDataInternal = new ForecastRoleDevRoleDetailItemData();

	public ForecastRoleDevRoleDetailItemData DetailItemData => DetailItemDataInternal;

	protected override void InitByRoleType(int roleId)
	{
		InitDetailItemData();
	}

	private void InitDetailItemData()
	{
		DetailItemDataInternal.InitByRoleId(RoleId);
	}

	protected override int GetRoleLevel()
	{
		return 1;
	}

	protected override int GetRoleBreachLevel()
	{
		return 0;
	}

	protected override int GetRoleGoalUpgradeLevel()
	{
		return RoleDevConfig.Instance.GetRoleDevProsProjectConfig(RoleId)?.RoleGoalLevel ?? 0;
	}

	protected override int GetRoleGoalBreakLevel()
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

	protected override string GetRoleName()
	{
		IRoleDevProsProjectConfig roleDevProsProjectConfig = RoleDevConfig.Instance.GetRoleDevProsProjectConfig(RoleId);
		if (roleDevProsProjectConfig == null)
		{
			return "";
		}
		return roleDevProsProjectConfig.RoleName;
	}

	protected override bool GetIsCanUpgrade()
	{
		return false;
	}

	protected override bool GetIsCanBreach()
	{
		return false;
	}

	protected override bool GetIsCall()
	{
		if (!RoleDevUtils.IsHotRole(RoleId))
		{
			return false;
		}
		return RoleDevUtils.GetRoleGachaIds(RoleId).Length != 0;
	}

	protected override int GetGachaId()
	{
		if (!RoleDevUtils.IsHotRole(RoleId))
		{
			return 0;
		}
		int[] roleGachaIds = RoleDevUtils.GetRoleGachaIds(RoleId);
		if (roleGachaIds.Length == 0)
		{
			return 0;
		}
		return roleGachaIds[0];
	}

	protected override bool GetIsForecast()
	{
		return true;
	}
}
