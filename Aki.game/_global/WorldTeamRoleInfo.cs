public class WorldTeamRoleInfo
{
	private readonly int RoleIdInternal;

	private readonly int RoleSkinIdInternal;

	private readonly int RoleLevelInternal;

	public int RoleId => RoleIdInternal;

	public int RoleSkinId => RoleSkinIdInternal;

	public int RoleLevel => RoleLevelInternal;

	public WorldTeamRoleInfo(int roleId, int roleSkinId, int roleLevel)
	{
		RoleIdInternal = roleId;
		RoleSkinIdInternal = roleSkinId;
		RoleLevelInternal = roleLevel;
	}
}
