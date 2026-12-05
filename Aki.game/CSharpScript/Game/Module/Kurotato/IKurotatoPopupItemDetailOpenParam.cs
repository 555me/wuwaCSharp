using System.Collections.Generic;

namespace CSharpScript.Game.Module.Kurotato;

public interface IKurotatoPopupItemDetailOpenParam
{
	int Index { get; set; }

	List<KurotatoCardTip> CardData { get; set; }

	bool? IsOutSide { get; set; }

	List<int>? Price { get; set; }
}
