using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemReward;

public interface IBabelTowerSuccessData
{
	List<int> NewBabelBuffIds { get; set; }

	List<int> NewBabelDeTermIds { get; set; }

	TableTextArgNew StarTextParam { get; set; }

	string TipTextId { get; set; }
}
