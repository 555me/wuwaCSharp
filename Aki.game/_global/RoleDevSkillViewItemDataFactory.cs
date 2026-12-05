using CSharpScript.Game.Module.RoleDev;

public class RoleDevSkillViewItemDataFactory
{
	public static RoleDevSkillViewItemDataBase Create(int roleId, RoleDevViewModel roleDevViewModel)
	{
		ERoleDevDataType roleDevDataTypeByRoleId = RoleDevUtils.GetRoleDevDataTypeByRoleId(roleId);
		RoleDevSkillViewItemDataBase roleDevSkillViewItemDataBase = null;
		roleDevSkillViewItemDataBase = roleDevDataTypeByRoleId switch
		{
			ERoleDevDataType.Obtained => (RoleDevSkillViewItemDataBase)new ObtainedRoleDevSkillData(), 
			ERoleDevDataType.NotObtained => new NotObtainedRoleDevSkillData(), 
			ERoleDevDataType.Forecast => new ForecastRoleDevSkillData(), 
			_ => new NotObtainedRoleDevSkillData(), 
		};
		roleDevSkillViewItemDataBase.InitByRoleId(roleId, roleDevDataTypeByRoleId, roleDevViewModel);
		return roleDevSkillViewItemDataBase;
	}
}
