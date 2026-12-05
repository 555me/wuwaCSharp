using System.Collections.Generic;

namespace CSharpScript.Game.Module.Kurotato;

public class KurotatoPopupItemDetailOpenParam : IKurotatoPopupItemDetailOpenParam
{
	public int Index { get; set; }

	public List<KurotatoCardTip> CardData { get; set; }

	public bool? IsOutSide { get; set; }

	public List<int>? Price { get; set; }
}
