using CSharpScript.Game.Module.RoleDev;

public class RoleDevRoleViewItemDataFactory
{
	public static RoleDevRoleViewItemDataBase Create(int roleId)
	{
		ERoleDevDataType roleDevDataTypeByRoleId = RoleDevUtils.GetRoleDevDataTypeByRoleId(roleId);
		RoleDevRoleViewItemDataBase roleDevRoleViewItemDataBase = null;
		switch (roleDevDataTypeByRoleId)
		{
		case ERoleDevDataType.Obtained:
			roleDevRoleViewItemDataBase = new ObtainedRoleDevRoleData();
			roleDevRoleViewItemDataBase.InitByRoleId(roleId, ERoleDevDataType.Obtained);
			break;
		case ERoleDevDataType.Forecast:
			roleDevRoleViewItemDataBase = new ForecastRoleDevRoleData();
			roleDevRoleViewItemDataBase.InitByRoleId(roleId, ERoleDevDataType.Forecast);
			break;
		default:
			roleDevRoleViewItemDataBase = new NotObtainedRoleDevRoleData();
			roleDevRoleViewItemDataBase.InitByRoleId(roleId, ERoleDevDataType.NotObtained);
			break;
		}
		return roleDevRoleViewItemDataBase;
	}
}
