using Aki.Protocol;

namespace CSharpScript.Game.Module.RogueBattle;

public interface IRogueBattleRoleBondUpdateInfo
{
	RoleBondInfo OldRoleBondInfo { get; set; }

	RoleBondInfo NewRoleBondInfo { get; set; }

	int AddStar { get; set; }
}
