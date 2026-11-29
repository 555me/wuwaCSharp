using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.RoleUi;

public class RoleLevelData : RoleModuleDataBase
{
	protected int Level;

	protected int BreachLevel;

	protected int Exp;

	public RoleLevelData(int roleId)
		: base(roleId)
	{
	}

	public void SetLevel(int level)
	{
		Level = level;
	}

	public int GetLevel()
	{
		return Level;
	}

	public void SetExp(int exp)
	{
		Exp = exp;
	}

	public int GetExp()
	{
		return Exp;
	}

	public void SetBreachLevel(int level)
	{
		BreachLevel = level;
	}

	public int GetBreachLevel()
	{
		return BreachLevel;
	}

	public int GetRoleMaxLevel()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo roleConfig = GetRoleConfig();
		return roleConfig.MaxLevel;
	}

	public bool GetRoleIsMaxLevel()
	{
		return Level >= GetRoleMaxLevel();
	}

	public int GetCurrentMaxExp()
	{
		return GetLevelUpExp(Level + 1);
	}

	public int GetLevelUpNeedExp()
	{
		int levelUpExp = GetLevelUpExp(Level + 1);
		return Math.Max(0, levelUpExp - Exp);
	}

	private int GetLevelUpExp(int level)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		RoleConfig instance = RoleConfig.Instance;
		RoleInfo roleConfig = GetRoleConfig();
		Nullable roleLevelConsume = instance.GetRoleLevelConsume(roleConfig.LevelConsumeId, level);
		if (roleLevelConsume.HasValue)
		{
			RoleLevelConsume value = roleLevelConsume.Value;
			return value.ExpCount;
		}
		return 1;
	}

	public int GetMaxBreachLevel()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		RoleConfig instance = RoleConfig.Instance;
		RoleInfo roleConfig = GetRoleConfig();
		IReadOnlyList<RoleBreach> roleBreachList = instance.GetRoleBreachList(roleConfig.BreachId);
		int count = roleBreachList.Count;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			RoleBreach val = roleBreachList[i];
			if (val.BreachLevel > num)
			{
				num = val.BreachLevel;
			}
		}
		return num;
	}

	public int GetCurrentMaxLevel()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable breachConfig = GetBreachConfig(BreachLevel);
		if (!breachConfig.HasValue)
		{
			return 0;
		}
		RoleBreach value = breachConfig.Value;
		return value.MaxLevel;
	}

	public Nullable GetBreachConfig(int level)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		RoleConfig instance = RoleConfig.Instance;
		RoleInfo roleConfig = GetRoleConfig();
		return instance.GetRoleBreachConfig(roleConfig.BreachId, level);
	}

	public bool GetRoleNeedBreakUp()
	{
		if (Level >= GetCurrentMaxLevel())
		{
			return Level < GetRoleMaxLevel();
		}
		return false;
	}

	public double GetExpPercentage()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (GetRoleIsMaxLevel())
		{
			return 1.0;
		}
		RoleConfig instance = RoleConfig.Instance;
		RoleInfo roleConfig = GetRoleConfig();
		Nullable roleLevelConsume = instance.GetRoleLevelConsume(roleConfig.LevelConsumeId, Level + 1);
		if (roleLevelConsume.HasValue)
		{
			double num = Exp;
			RoleLevelConsume value = roleLevelConsume.Value;
			return num / (double)value.ExpCount;
		}
		return 0.0;
	}

	public bool IsEnoughBreachConsume()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		RoleConfig instance = RoleConfig.Instance;
		RoleInfo roleConfig = GetRoleConfig();
		Nullable roleBreachConfig = instance.GetRoleBreachConfig(roleConfig.BreachId, BreachLevel + 1);
		if (roleBreachConfig.HasValue)
		{
			LevelGeneralController instance2 = LevelGeneralController.Instance;
			RoleBreach value = roleBreachConfig.Value;
			if (!instance2.CheckCondition(value.ConditionId.ToString(), null, false))
			{
				return false;
			}
			value = roleBreachConfig.Value;
			foreach (DicIntInt item in value.BreachConsumeIter())
			{
				DicIntInt current = item;
				if (InventoryModel.Instance.GetItemCountByConfigId(current.Key) < current.Value)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}
}
