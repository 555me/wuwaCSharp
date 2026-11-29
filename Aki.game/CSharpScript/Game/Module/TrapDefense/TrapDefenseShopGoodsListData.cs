using System.Collections.Generic;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseShopGoodsListData : ITrapDefenseShopGoodsListData
{
	public ETrapDefenseShopGoodsType Type { get; set; }

	public List<ITrapDefenseShopGoods> GoodsList { get; set; } = new List<ITrapDefenseShopGoods>();
}
