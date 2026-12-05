using System.Collections.Generic;
using CSharpScript.Game.Module.RoleDev;

public abstract class RoleDevWeaponDevItemDataBase
{
	protected int RoleIdInternal;

	protected ERoleDevDataType RoleTypeInternal;

	public int RoleId => RoleIdInternal;

	public ERoleDevDataType RoleType => RoleTypeInternal;

	public int WeaponLevel => GetWeaponLevel();

	public int WeaponBreachLevel => GetWeaponBreachLevel();

	public int WeaponGoalUpgradeLevel => GetWeaponGoalUpgradeLevel();

	public int WeaponGoalBreakLevel => GetWeaponGoalBreakLevel();

	public List<IRoleDevDetailItemData> DetailItems => GetDetailItems();

	public string WeaponName => GetWeaponName();

	public bool IsCanUpgrade => GetIsCanUpgrade();

	public bool IsCanBreach => GetIsCanBreach();

	public bool IsCall => GetIsCall();

	public int GachaId => GetGachaId();

	public int WeaponConfigId => GetWeaponConfigId();

	public bool IsHighQuality => GetIsHighQuality();

	public bool IsCanShowUpgradeItem => WeaponLevel < WeaponGoalUpgradeLevel;

	public bool IsCanShowBreachItem => WeaponBreachLevel < WeaponGoalBreakLevel;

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

	public bool WeaponIsMaxLevel => WeaponLevel >= GetMaxLevel();

	public void InitByRoleId(int roleId, ERoleDevDataType roleType)
	{
		RoleIdInternal = roleId;
		RoleTypeInternal = roleType;
		InitByRoleType(roleId);
	}

	protected abstract void InitByRoleType(int roleId);

	protected abstract int GetWeaponLevel();

	protected abstract int GetWeaponBreachLevel();

	protected abstract int GetWeaponGoalUpgradeLevel();

	protected abstract int GetWeaponGoalBreakLevel();

	protected abstract List<IRoleDevDetailItemData> GetDetailItems();

	protected abstract string GetWeaponName();

	protected abstract bool GetIsCanUpgrade();

	protected abstract bool GetIsCanBreach();

	protected abstract bool GetIsCall();

	protected abstract int GetGachaId();

	protected abstract int GetWeaponConfigId();

	protected abstract bool GetIsHighQuality();

	protected abstract int GetMaxLevel();
}
