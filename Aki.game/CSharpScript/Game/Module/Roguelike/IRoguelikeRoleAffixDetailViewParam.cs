using System.Collections.Generic;

namespace CSharpScript.Game.Module.Roguelike;

public interface IRoguelikeRoleAffixDetailViewParam
{
	int Index { get; set; }

	List<int> AffixIds { get; set; }
}
