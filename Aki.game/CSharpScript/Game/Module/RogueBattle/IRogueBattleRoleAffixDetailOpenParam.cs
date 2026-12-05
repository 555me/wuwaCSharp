using System.Collections.Generic;

namespace CSharpScript.Game.Module.RogueBattle;

public interface IRogueBattleRoleAffixDetailOpenParam
{
	int Index { get; set; }

	List<int> AffixIds { get; set; }

	int RoleId { get; set; }
}
