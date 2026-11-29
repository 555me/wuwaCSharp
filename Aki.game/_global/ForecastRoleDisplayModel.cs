using CSharpScript.Game.Module.RoleUi.RoleDevelop;

public class ForecastRoleDisplayModel : RoleDisplayModelBase
{
	private int RoleIdInternal;

	public int RoleId => RoleIdInternal;

	public override ERoleDisplaySourceType SourceType => ERoleDisplaySourceType.ForecastConfig;

	public override RoleDataBase? OriginRoleData => null;

	public void InitByRoleId(int roleId)
	{
		RoleIdInternal = roleId;
		ERoleTypeTag roleTypeTagByRoleId = RoleDevUtils.GetRoleTypeTagByRoleId(roleId);
		IRoleDevProsProjectConfig roleDevProsProjectConfig = RoleDevConfig.Instance.GetRoleDevProsProjectConfig(roleId);
		InitBase(new RoleDisplayModelBaseInitParams
		{
			Id = roleId,
			Name = roleDevProsProjectConfig.RoleName,
			SkinId = 0,
			ElementId = roleDevProsProjectConfig.ElementId,
			Level = 1,
			IsInTeam = false,
			IsTrial = false,
			IsNew = false,
			TypeTag = roleTypeTagByRoleId
		});
	}
}
