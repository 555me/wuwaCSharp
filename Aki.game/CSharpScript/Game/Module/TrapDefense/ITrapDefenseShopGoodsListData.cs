using System.Collections.Generic;

namespace CSharpScript.Game.Module.TrapDefense;

public interface ITrapDefenseShopGoodsListData
{
	ETrapDefenseShopGoodsType Type { get; set; }

	List<ITrapDefenseShopGoods> GoodsList { get; set; }
}
