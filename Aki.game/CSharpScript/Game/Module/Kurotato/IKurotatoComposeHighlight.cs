using System.Collections.Generic;

namespace CSharpScript.Game.Module.Kurotato;

public interface IKurotatoComposeHighlight
{
	HashSet<int> UpgradeSelectionIds { get; set; }

	HashSet<int> ArrowIncIds { get; set; }

	HashSet<int> BagPairArrowIncIds { get; set; }
}
