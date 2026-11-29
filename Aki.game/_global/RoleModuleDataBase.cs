using Aki.Config;
using CSharpScript.Game.Module.RoleUi;

public class RoleModuleDataBase
{
	protected int RoleId;

	public RoleModuleDataBase(int roleId)
	{
		RoleId = roleId;
	}

	protected RoleInfo GetRoleConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return RoleConfig.Instance.GetRoleConfig(RoleId).Value;
	}
}
