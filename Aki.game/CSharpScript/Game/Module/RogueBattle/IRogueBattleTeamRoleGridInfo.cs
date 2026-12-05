namespace CSharpScript.Game.Module.RogueBattle;

public interface IRogueBattleTeamRoleGridInfo
{
	RoleDataBase RoleData { get; set; }

	int RoleStarLv { get; set; }

	int FormationIndex { get; set; }

	bool IsLinkOn { get; set; }
}
