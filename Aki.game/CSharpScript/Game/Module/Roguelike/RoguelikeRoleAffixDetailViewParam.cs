using System.Collections.Generic;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeRoleAffixDetailViewParam : IRoguelikeRoleAffixDetailViewParam
{
	public int Index { get; set; }

	public List<int> AffixIds { get; set; }
}
