using System.Collections.Generic;
using CSharpScript.Game.Module.RoleDev;

public abstract class RoleDevRoleViewItemDataBase
{
	protected int RoleIdInternal;

	protected ERoleDevDataType RoleTypeInternal;

	public int RoleId => RoleIdInternal;

	public ERoleDevDataType RoleType => RoleTypeInternal;

	public int RoleLevel => GetRoleLevel();

	public int RoleBreachLevel => GetRoleBreachLevel();

	public int RoleGoalUpgradeLevel => GetRoleGoalUpgradeLevel();

	public int RoleGoalBreakLevel => GetRoleGoalBreakLevel();

	public List<IRoleDevDetailItemData> DetailItems => GetDetailItems();

	public string RoleName => GetRoleName();

	public bool IsCanUpgrade => GetIsCanUpgrade();

	public bool IsCanBreach => GetIsCanBreach();

	public bool IsCall => GetIsCall();

	public int GachaId => GetGachaId();

	public bool IsForecast => GetIsForecast();

	public bool IsCanShowUpgradeItem => RoleLevel < RoleGoalUpgradeLevel;

	public bool IsCanShowBreachItem => RoleBreachLevel < RoleGoalBreakLevel;

	public bool IsFinish
	{
		get
		{
			if (!IsCanShowUpgradeItem)
			{
				return !IsCanShowBreachItem;
			}
			return false;
		}
	}

	public bool IsAllMaterialEnough => RoleDevUtils.CheckAllItemsUp(DetailItems);

	public bool IsRoleObtained => RoleType == ERoleDevDataType.Obtained;

	public bool RoleLevelIsMax => RoleLevel >= GetMaxLevel();

	public void InitByRoleId(int roleId, ERoleDevDataType roleType)
	{
		RoleIdInternal = roleId;
		RoleTypeInternal = roleType;
		InitByRoleType(roleId);
	}

	protected abstract void InitByRoleType(int roleId);

	protected abstract int GetRoleLevel();

	protected abstract int GetRoleBreachLevel();

	protected abstract int GetRoleGoalUpgradeLevel();

	protected abstract int GetRoleGoalBreakLevel();

	protected abstract List<IRoleDevDetailItemData> GetDetailItems();

	protected abstract string GetRoleName();

	protected abstract bool GetIsCanUpgrade();

	protected abstract bool GetIsCanBreach();

	protected abstract bool GetIsCall();

	protected abstract int GetGachaId();

	protected abstract bool GetIsForecast();

	protected abstract int GetMaxLevel();
}
