using CSharpScript.Game.Module.RoleDev;

public class RoleDevPhantomViewItemDataFactory
{
	public static RoleDevPhantomViewItemDataBase Create(int roleId, RoleDevViewModel roleDevViewModel)
	{
		ERoleDevDataType roleDevDataTypeByRoleId = RoleDevUtils.GetRoleDevDataTypeByRoleId(roleId);
		RoleDevPhantomViewItemDataBase roleDevPhantomViewItemDataBase = null;
		roleDevPhantomViewItemDataBase = roleDevDataTypeByRoleId switch
		{
			ERoleDevDataType.Obtained => (RoleDevPhantomViewItemDataBase)new ObtainedRoleDevPhantomData(), 
			ERoleDevDataType.NotObtained => new NotObtainedRoleDevPhantomData(), 
			ERoleDevDataType.Forecast => new ForecastRoleDevPhantomData(), 
			_ => new NotObtainedRoleDevPhantomData(), 
		};
		roleDevPhantomViewItemDataBase.InitByRoleId(roleId, roleDevDataTypeByRoleId, roleDevViewModel);
		return roleDevPhantomViewItemDataBase;
	}
}
