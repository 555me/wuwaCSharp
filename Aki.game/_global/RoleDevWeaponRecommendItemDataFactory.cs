using CSharpScript.Game.Module.RoleDev;

public class RoleDevWeaponRecommendItemDataFactory
{
	public static RoleDevWeaponRecommendItemDataBase Create(int roleId)
	{
		ERoleDevDataType roleDevDataTypeByRoleId = RoleDevUtils.GetRoleDevDataTypeByRoleId(roleId);
		RoleDevWeaponRecommendItemDataBase roleDevWeaponRecommendItemDataBase = null;
		switch (roleDevDataTypeByRoleId)
		{
		case ERoleDevDataType.Obtained:
			roleDevWeaponRecommendItemDataBase = new ObtainedRoleDevWeaponRecommendItemData();
			roleDevWeaponRecommendItemDataBase.InitByRoleId(roleId);
			break;
		case ERoleDevDataType.Forecast:
			roleDevWeaponRecommendItemDataBase = new ForecastRoleDevWeaponRecommendItemData();
			roleDevWeaponRecommendItemDataBase.InitByRoleId(roleId);
			break;
		default:
			roleDevWeaponRecommendItemDataBase = new NotObtainedRoleDevWeaponRecommendItemData();
			roleDevWeaponRecommendItemDataBase.InitByRoleId(roleId);
			break;
		}
		return roleDevWeaponRecommendItemDataBase;
	}
}
