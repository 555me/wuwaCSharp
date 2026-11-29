using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;

public class NotObtainedRoleDevRoleData : RoleDevRoleViewItemDataBase
{
	private readonly NotObtainedRoleDevRoleDetailItemData DetailItemDataInternal = new NotObtainedRoleDevRoleDetailItemData();

	public NotObtainedRoleDevRoleDetailItemData DetailItemData => DetailItemDataInternal;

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
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable cultivateProject = RoleDevUtils.GetCultivateProject(RoleId);
		if (!cultivateProject.HasValue)
		{
			return 0;
		}
		RoleDevCultivateProject value = cultivateProject.Value;
		return value.RoleLevel;
	}

	protected override int GetRoleGoalBreakLevel()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable cultivateProject = RoleDevUtils.GetCultivateProject(RoleId);
		if (!cultivateProject.HasValue)
		{
			return 0;
		}
		RoleDevCultivateProject value = cultivateProject.Value;
		return value.RoleBreachLevel;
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
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(RoleId);
		if (!roleConfig.HasValue)
		{
			return "";
		}
		RoleInfo value = roleConfig.Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null) ?? "";
	}

	protected override bool GetIsCanUpgrade()
	{
		return true;
	}

	protected override bool GetIsCanBreach()
	{
		return true;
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
		return false;
	}
}
