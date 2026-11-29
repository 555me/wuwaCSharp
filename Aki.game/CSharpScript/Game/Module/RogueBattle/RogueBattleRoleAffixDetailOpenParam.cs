using System.Collections.Generic;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleRoleAffixDetailOpenParam : IRogueBattleRoleAffixDetailOpenParam
{
	public int Index { get; set; }

	public List<int> AffixIds { get; set; } = new List<int>();

	public int RoleId { get; set; }
}
