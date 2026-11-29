namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleTeamRoleGridInfo : IRogueBattleTeamRoleGridInfo
{
	public RoleDataBase RoleData { get; set; }

	public int RoleStarLv { get; set; }

	public int FormationIndex { get; set; }

	public bool IsLinkOn { get; set; }
}
