using System.Collections.Generic;

namespace CSharpScript.Game.Module.Kurotato;

public class KurotatoComposeHighlight : IKurotatoComposeHighlight
{
	public HashSet<int> UpgradeSelectionIds { get; set; }

	public HashSet<int> ArrowIncIds { get; set; }

	public HashSet<int> BagPairArrowIncIds { get; set; }
}
