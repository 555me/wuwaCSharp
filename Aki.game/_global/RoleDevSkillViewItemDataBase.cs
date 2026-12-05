using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.RoleDev;

public abstract class RoleDevSkillViewItemDataBase
{
	protected int RoleIdInternal;

	protected ERoleDevDataType RoleTypeInternal;

	public int RoleId => RoleIdInternal;

	public ERoleDevDataType RoleType => RoleTypeInternal;

	public bool IsRoleOwned => GetIsRoleOwned();

	public bool IsPerfectPlan => GetIsPerfectPlan();

	public bool IsNormalPlanFinished => GetIsNormalPlanFinished();

	public bool IsPerfectPlanFinished => GetIsPerfectPlanFinished();

	public List<ISkillSlotExtendData> SkillSlots => GetSkillSlots();

	public List<int> SkillGoalUpgradeLevel => GetSkillGoalUpgradeLevel();

	public List<IRoleDevDetailItemData> NormalDetailItems => GetNormalDetailItems();

	public bool IsNormalAllMaterialEnough => GetIsNormalAllMaterialEnough();

	public bool IsCurrentPlanAllMaterialEnough => GetIsCurrentPlanAllMaterialEnough();

	public bool IsUnlockedPerfect => GetIsUnlockedPerfect();

	public List<int> PerfectGoalUpgradeLevel => GetPerfectGoalUpgradeLevel();

	public List<IRoleDevDetailItemData> PerfectDetailItems => GetPerfectDetailItems();

	public bool IsPerfectMaterialEnough => GetIsPerfectMaterialEnough();

	public bool IsBreakthroughLevelLow => GetIsBreakthroughLevelLow();

	public bool IsHideMaterialList => GetIsHideMaterialList();

	public bool IsForecast => GetIsForecast();

	public bool ShouldForcePerfectPlan => GetShouldForcePerfectPlan();

	public bool CurrentPlanMaterialEnough
	{
		get
		{
			if (!IsPerfectPlan)
			{
				return IsNormalAllMaterialEnough;
			}
			return IsPerfectMaterialEnough;
		}
	}

	public bool CurrentPlanFinished
	{
		get
		{
			if (!IsPerfectPlan)
			{
				return IsNormalPlanFinished;
			}
			return IsPerfectPlanFinished;
		}
	}

	public bool IsRoleObtained => RoleType == ERoleDevDataType.Obtained;

	public void InitByRoleId(int roleId, ERoleDevDataType roleType, RoleDevViewModel roleDevViewModel)
	{
		RoleIdInternal = roleId;
		RoleTypeInternal = roleType;
		InitByRoleType(roleId, roleDevViewModel);
	}

	protected abstract void InitByRoleType(int roleId, RoleDevViewModel roleDevViewModel);

	protected abstract bool GetIsRoleOwned();

	protected abstract bool GetIsPerfectPlan();

	protected abstract bool GetIsNormalPlanFinished();

	protected abstract bool GetIsPerfectPlanFinished();

	protected abstract List<ISkillSlotExtendData> GetSkillSlots();

	protected abstract List<int> GetSkillGoalUpgradeLevel();

	protected abstract List<IRoleDevDetailItemData> GetNormalDetailItems();

	protected abstract bool GetIsNormalAllMaterialEnough();

	protected abstract bool GetIsUnlockedPerfect();

	protected abstract List<int> GetPerfectGoalUpgradeLevel();

	protected abstract List<IRoleDevDetailItemData> GetPerfectDetailItems();

	protected abstract bool GetIsPerfectMaterialEnough();

	protected abstract bool GetIsBreakthroughLevelLow();

	protected abstract bool GetIsHideMaterialList();

	protected abstract bool GetIsForecast();

	protected abstract bool GetShouldForcePerfectPlan();

	public EJumpTarget GetJumpTarget()
	{
		if (!IsRoleOwned)
		{
			return EJumpTarget.IllustrationPage;
		}
		return EJumpTarget.SkillPage;
	}

	public IButtonState GetButtonState()
	{
		return new ButtonState
		{
			Text = (IsRoleOwned ? "RoleProject_Button01" : "RoleProject_Button02"),
			IsHighlight = (IsRoleOwned && (IsPerfectPlan ? IsPerfectMaterialEnough : IsNormalAllMaterialEnough))
		};
	}

	public IPlanSwitchButtonState GetPlanSwitchButtonState()
	{
		return new PlanSwitchButtonState
		{
			IsShow = (PerfectGoalUpgradeLevel.Count > 0),
			Text = (IsPerfectPlan ? "RoleProject_Button_SkillUpgradeBasic" : "RoleProject_Button_SkillUpgradePrefect"),
			IsHighlight = (!IsPerfectPlan && IsNormalPlanFinished && !IsPerfectPlanFinished)
		};
	}

	public virtual void SwitchPlan()
	{
		throw new Exception("SwitchPlan must be implemented by subclass");
	}

	protected bool GetIsCurrentPlanAllMaterialEnough()
	{
		if (!IsPerfectPlan)
		{
			return IsNormalAllMaterialEnough;
		}
		return IsPerfectMaterialEnough;
	}
}
