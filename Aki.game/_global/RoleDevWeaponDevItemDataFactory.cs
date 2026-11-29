using CSharpScript.Game.Module.RoleDev;

public class RoleDevWeaponDevItemDataFactory
{
	public static RoleDevWeaponDevItemDataBase Create(int roleId)
	{
		ERoleDevDataType roleDevDataTypeByRoleId = RoleDevUtils.GetRoleDevDataTypeByRoleId(roleId);
		RoleDevWeaponDevItemDataBase roleDevWeaponDevItemDataBase = null;
		switch (roleDevDataTypeByRoleId)
		{
		case ERoleDevDataType.Obtained:
			roleDevWeaponDevItemDataBase = new ObtainedRoleDevWeaponDevData();
			roleDevWeaponDevItemDataBase.InitByRoleId(roleId, ERoleDevDataType.Obtained);
			break;
		case ERoleDevDataType.Forecast:
			roleDevWeaponDevItemDataBase = new ForecastRoleDevWeaponDevData();
			roleDevWeaponDevItemDataBase.InitByRoleId(roleId, ERoleDevDataType.Forecast);
			break;
		default:
			roleDevWeaponDevItemDataBase = new NotObtainedRoleDevWeaponDevData();
			roleDevWeaponDevItemDataBase.InitByRoleId(roleId, ERoleDevDataType.NotObtained);
			break;
		}
		return roleDevWeaponDevItemDataBase;
	}
}
