using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;

public class RoleDevelopRoleProspectData : RoleDevelopRoleBaseData
{
	public RoleDevelopRoleProspectData(int id)
		: base(id)
	{
	}

	public override ERoleDevelopRoleType GetRoleType()
	{
		return ERoleDevelopRoleType.Prospect;
	}

	private IRoleDevProsProjectConfig GetDevPropsProjectConfig()
	{
		return RoleDevConfig.Instance.GetRoleDevProsProjectConfig(Id);
	}

	public override string GetName()
	{
		return GetDevPropsProjectConfig().RoleName;
	}

	public override int GetElementId()
	{
		return GetDevPropsProjectConfig().ElementId;
	}

	public override string GetRoleIllustrationPath()
	{
		return GetDevPropsProjectConfig().FormationRoleCard;
	}

	public override string GetRoleIconPath()
	{
		return GetDevPropsProjectConfig().RoleHeadIcon;
	}

	public override string GetRoleSmallIconPath()
	{
		return GetDevPropsProjectConfig().RoleHeadIconSmall;
	}

	public override string GetRoleCircleIconPath()
	{
		return GetDevPropsProjectConfig().RoleHeadIconSmall;
	}

	public override int GetKeyProperty()
	{
		return 0;
	}

	public override int GetRoleLevel()
	{
		return 1;
	}

	public override int GetRoleBreachLevel()
	{
		return 0;
	}

	public override int GetRoleExp()
	{
		return 0;
	}

	public override bool IsRoleMaxLevel()
	{
		return false;
	}

	public override bool IsRoleNeedBreakUp()
	{
		return true;
	}

	public override int GetRoleTargetLevel()
	{
		return GetDevPropsProjectConfig().RoleGoalLevel;
	}

	public override int GetRoleTargetBreachLevel()
	{
		return 0;
	}

	public override int GetWeaponType()
	{
		return GetDevPropsProjectConfig().WeaponType;
	}

	public override WeaponInstance GetWeaponInstance()
	{
		return null;
	}

	public override string GetWeaponName()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		RoleDevWeaponItem value = RoleDevConfig.Instance.GetRoleDevWeaponItemConfig(GetWeaponType()).Value;
		return value.WeaponTypeDescribe;
	}

	public override int GetWeaponLevel()
	{
		return 1;
	}

	public override int GetWeaponBreachLevel()
	{
		return 0;
	}

	public override int GetWeaponExp()
	{
		return 0;
	}

	public override int GetWeaponTargetLevel()
	{
		return GetDevPropsProjectConfig().WeaponGoalLevel;
	}

	public override int GetWeaponTargetBreachLevel()
	{
		return 0;
	}

	public override bool IsWeaponMaxLevel()
	{
		return false;
	}

	public override bool IsWeaponNeedBreakUp()
	{
		return false;
	}

	public override List<int> GetPhantomIdList()
	{
		return new List<int>();
	}

	public override bool CanDevelopPhantom()
	{
		return false;
	}

	public override List<RoleDevelopPhantomSuitData> GetRecommendPhantomSuits(int? planId = null, int? firstVisionMonsterId = null)
	{
		return new List<RoleDevelopPhantomSuitData>();
	}

	public override int GetRecommendPlanId()
	{
		return 0;
	}

	public override int GetRecommendFirstVisionMonsterId()
	{
		return 0;
	}
}
