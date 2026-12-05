using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemReward;

public class BabelTowerSuccessData : IBabelTowerSuccessData
{
	public List<int> NewBabelBuffIds { get; set; }

	public List<int> NewBabelDeTermIds { get; set; }

	public TableTextArgNew StarTextParam { get; set; }

	public string TipTextId { get; set; }
}
