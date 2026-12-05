using Aki.Protocol;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleRoleBondUpdateInfo : IRogueBattleRoleBondUpdateInfo
{
	public RoleBondInfo OldRoleBondInfo { get; set; }

	public RoleBondInfo NewRoleBondInfo { get; set; }

	public int AddStar { get; set; }
}
