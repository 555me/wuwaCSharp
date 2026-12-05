using System.Collections.Generic;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;

public abstract class RoleDevelopRoleBaseData
{
	protected readonly int Id;

	public RoleDevelopRoleBaseData(int id)
	{
		Id = id;
	}

	public int GetId()
	{
		return Id;
	}

	public abstract ERoleDevelopRoleType GetRoleType();

	public abstract string GetName();

	public abstract int GetElementId();

	public abstract string GetRoleIllustrationPath();

	public abstract string GetRoleIconPath();

	public abstract string GetRoleCircleIconPath();

	public abstract string GetRoleSmallIconPath();

	public abstract int GetKeyProperty();

	public abstract int GetRoleLevel();

	public abstract int GetRoleBreachLevel();

	public abstract int GetRoleExp();

	public abstract bool IsRoleMaxLevel();

	public abstract bool IsRoleNeedBreakUp();

	public abstract int GetRoleTargetLevel();

	public abstract int GetRoleTargetBreachLevel();

	public abstract int GetWeaponType();

	public abstract WeaponInstance GetWeaponInstance();

	public abstract string GetWeaponName();

	public abstract int GetWeaponLevel();

	public abstract int GetWeaponBreachLevel();

	public abstract int GetWeaponExp();

	public abstract int GetWeaponTargetLevel();

	public abstract int GetWeaponTargetBreachLevel();

	public abstract bool IsWeaponMaxLevel();

	public abstract bool IsWeaponNeedBreakUp();

	public abstract bool CanDevelopPhantom();

	public abstract List<int> GetPhantomIdList();

	public abstract List<RoleDevelopPhantomSuitData> GetRecommendPhantomSuits(int? planId = null, int? firstVisionMonsterId = null);

	public abstract int GetRecommendPlanId();

	public abstract int GetRecommendFirstVisionMonsterId();
}
