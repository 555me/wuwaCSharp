using CSharpScript.Game.Module.RoleDev;

public class RoleDevWeaponViewItemDataFactory
{
	public static RoleDevWeaponViewItemDataBase Create(int roleId, RoleDevViewModel roleDevViewModel)
	{
		ERoleDevDataType roleDevDataTypeByRoleId = RoleDevUtils.GetRoleDevDataTypeByRoleId(roleId);
		RoleDevWeaponViewItemDataBase roleDevWeaponViewItemDataBase = null;
		roleDevWeaponViewItemDataBase = roleDevDataTypeByRoleId switch
		{
			ERoleDevDataType.Obtained => (RoleDevWeaponViewItemDataBase)new ObtainedRoleDevWeaponViewItemData(), 
			ERoleDevDataType.NotObtained => new NotObtainedRoleDevWeaponViewItemData(), 
			ERoleDevDataType.Forecast => new ForecastRoleDevWeaponViewItemData(), 
			_ => new NotObtainedRoleDevWeaponViewItemData(), 
		};
		roleDevWeaponViewItemDataBase.InitByRoleId(roleId, roleDevDataTypeByRoleId, roleDevViewModel);
		return roleDevWeaponViewItemDataBase;
	}
}
